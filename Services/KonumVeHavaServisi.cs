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
/// IP üzerinden konum ve Open-Meteo üzerinden anlık sıcaklık bilgisini çeken optimize servis.
/// </summary>
public sealed class KonumVeHavaServisi : IKonumVeHavaServisi
{
    private static readonly HttpClient _httpClient = new()
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public async Task<KonumHavaBilgisi> GuncelBilgiGetirAsync()
    {
        try
        {
            using var konumYaniti = await _httpClient.GetAsync("http://ip-api.com/json/?fields=status,city,lat,lon");
            konumYaniti.EnsureSuccessStatusCode();

            await using var konumStream = await konumYaniti.Content.ReadAsStreamAsync();
            using var konumJson = await JsonDocument.ParseAsync(konumStream);
            var root = konumJson.RootElement;

            if (root.TryGetProperty("status", out var statusProp) && statusProp.GetString() != "success")
                return new KonumHavaBilgisi("Konum alınamadı", null);

            string sehir = root.TryGetProperty("city", out var cityProp)
                ? cityProp.GetString() ?? "Bilinmiyor"
                : "Bilinmiyor";

            double lat = root.GetProperty("lat").GetDouble();
            double lon = root.GetProperty("lon").GetDouble();

            string havaUrl = string.Create(
                CultureInfo.InvariantCulture,
                $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true");

            using var havaYaniti = await _httpClient.GetAsync(havaUrl);
            havaYaniti.EnsureSuccessStatusCode();

            await using var havaStream = await havaYaniti.Content.ReadAsStreamAsync();
            using var havaJson = await JsonDocument.ParseAsync(havaStream);

            double? sicaklik = null;
            if (havaJson.RootElement.TryGetProperty("current_weather", out var cw) &&
                cw.TryGetProperty("temperature", out var tempProp))
            {
                sicaklik = tempProp.GetDouble();
            }

            return new KonumHavaBilgisi(sehir, sicaklik);
        }
        catch
        {
            return new KonumHavaBilgisi("Çevrimdışı", null);
        }
    }
}
