using System;

namespace GunlukUygulamasi.Models;

/// <summary>
/// Günlük notu, konum ve sıcaklık bilgilerini tutan sınıf (BaseKayit'tan kalıtım alır).
/// </summary>
public sealed class GunlukKaydi : BaseKayit
{
    private string _icerik = string.Empty;
    private string _sehir = "Bilinmiyor";

    public string Icerik
    {
        get => _icerik;
        set => _icerik = value?.Trim() ?? string.Empty;
    }

    public string Sehir
    {
        get => _sehir;
        set => _sehir = string.IsNullOrWhiteSpace(value) ? "Bilinmiyor" : value.Trim();
    }

    public double? Sicaklik { get; set; }
    public string? FotografYolu { get; set; }
    public bool FavoriMi { get; set; }

    public string FavoriIkonu => FavoriMi ? "★" : "☆";

    public string SicaklikMetni => Sicaklik.HasValue ? $"{Sicaklik.Value:0.0} °C" : "Ölçülemedi";

    public string OzetBilgi => $"{OlusturulmaTarihi:dd MMMM yyyy HH:mm} | {Sehir} | {SicaklikMetni}";

    /// <summary>
    /// Günlük kaydını tarih, konum ve sıcaklık bilgisiyle formatlar (Polymorphism).
    /// </summary>
    public override string Formatla()
    {
        string favoriMetni = FavoriMi ? "★ Favori\n" : string.Empty;
        string fotoMetni = string.IsNullOrWhiteSpace(FotografYolu) ? string.Empty : $"Fotoğraf: {System.IO.Path.GetFileName(FotografYolu)}\n";
        return $"[{OlusturulmaTarihi:dd.MM.yyyy HH:mm}] {Baslik}\n" +
               favoriMetni +
               $"Konum: {Sehir} | Sıcaklık: {SicaklikMetni}\n" +
               fotoMetni +
               $"Not:\n{Icerik}";
    }
}
