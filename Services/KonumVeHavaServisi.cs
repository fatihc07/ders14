using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace GunlukUygulamasi.Services;

public record KonumHavaBilgisi(string Sehir, double? Sicaklik);

public interface IKonumVeHavaServisi
{
    Task<KonumHavaBilgisi> GuncelBilgiGetirAsync();
}

/// <summary>
/// IP üzerinden dinamik konum (ipinfo.io + ipwho.is fallback) ve Open-Meteo üzerinden anlık sıcaklık çeken optimize servis.
/// </summary>
public sealed class KonumVeHavaServisi : IKonumVeHavaServisi
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public async Task<KonumHavaBilgisi> GuncelBilgiGetirAsync()
    {
        var konum = await IpInfoIleKonumAlAsync() ?? await IpWhoIsIleKonumAlAsync();
        if (konum is null)
            return new KonumHavaBilgisi("Konum alınamadı", null);

        var (sehir, lat, lon) = konum.Value;
        double? sicaklik = await SicaklikAlAsync(lat, lon);
        return new KonumHavaBilgisi(sehir, sicaklik);
    }

    private static async Task<(string Sehir, double Lat, double Lon)?> IpInfoIleKonumAlAsync()
    {
        try
        {
            using var yanit = await _httpClient.GetAsync("https://ipinfo.io/json");
            yanit.EnsureSuccessStatusCode();

            await using var stream = await yanit.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            var root = json.RootElement;

            string sehir = root.TryGetProperty("city", out var cityProp)
                ? cityProp.GetString() ?? string.Empty
                : string.Empty;

            if (string.IsNullOrWhiteSpace(sehir) ||
                !root.TryGetProperty("loc", out var locProp))
                return null;

            var parcalar = (locProp.GetString() ?? string.Empty).Split(',');
            if (parcalar.Length != 2 ||
                !double.TryParse(parcalar[0], CultureInfo.InvariantCulture, out double lat) ||
                !double.TryParse(parcalar[1], CultureInfo.InvariantCulture, out double lon))
                return null;

            return (sehir, lat, lon);
        }
        catch
        {
            return null;
        }
    }

    private static async Task<(string Sehir, double Lat, double Lon)?> IpWhoIsIleKonumAlAsync()
    {
        try
        {
            using var yanit = await _httpClient.GetAsync("https://ipwho.is/");
            yanit.EnsureSuccessStatusCode();

            await using var stream = await yanit.Content.ReadAsStreamAsync();
            using var json = await JsonDocument.ParseAsync(stream);
            var root = json.RootElement;

            if (root.TryGetProperty("success", out var ok) && !ok.GetBoolean())
                return null;

            string sehir = root.TryGetProperty("city", out var cityProp)
                ? cityProp.GetString() ?? "Bilinmiyor"
                : "Bilinmiyor";

            double lat = root.GetProperty("latitude").GetDouble();
            double lon = root.GetProperty("longitude").GetDouble();
            return (sehir, lat, lon);
        }
        catch
        {
            return null;
        }
    }

    private static async Task<double?> SicaklikAlAsync(double lat, double lon)
    {
        try
        {
            string havaUrl = string.Create(
                CultureInfo.InvariantCulture,
                $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true");

            using var havaYaniti = await _httpClient.GetAsync(havaUrl);
            havaYaniti.EnsureSuccessStatusCode();

            await using var havaStream = await havaYaniti.Content.ReadAsStreamAsync();
            using var havaJson = await JsonDocument.ParseAsync(havaStream);

            if (havaJson.RootElement.TryGetProperty("current_weather", out var cw) &&
                cw.TryGetProperty("temperature", out var tempProp))
            {
                return tempProp.GetDouble();
            }
        }
        catch
        {
            // Sıcaklık alınamazsa null döner
        }

        return null;
    }
}
