using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using GunlukUygulamasi.Models;

namespace GunlukUygulamasi.Services;

public interface IDepolamaServisi
{
    Task<List<GunlukKaydi>> KayitlariYukleAsync();
    Task KayitlariKaydetAsync(IEnumerable<GunlukKaydi> kayitlar);
}

/// <summary>
/// Günlük kayıtlarını yerel JSON dosyasında saklayan servis.
/// </summary>
public sealed class DosyaDepolamaServisi : IDepolamaServisi
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _dosyaYolu;

    public DosyaDepolamaServisi()
    {
        string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "GunlukUygulamasi");
        Directory.CreateDirectory(klasor);
        _dosyaYolu = Path.Combine(klasor, "gunluk_kayitlari.json");
    }

    public async Task<List<GunlukKaydi>> KayitlariYukleAsync()
    {
        if (!File.Exists(_dosyaYolu))
            return [];

        await using var stream = File.OpenRead(_dosyaYolu);
        var kayitlar = await JsonSerializer.DeserializeAsync<List<GunlukKaydi>>(stream, _jsonOptions);
        return kayitlar ?? [];
    }

    public async Task KayitlariKaydetAsync(IEnumerable<GunlukKaydi> kayitlar)
    {
        await using var stream = File.Create(_dosyaYolu);
        await JsonSerializer.SerializeAsync(stream, kayitlar, _jsonOptions);
    }
}
