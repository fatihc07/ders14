using System;

namespace GunlukUygulamasi.Models;

/// <summary>
/// Tüm kayıt türleri için temel soyut sınıf (Kalıtım ve Kapsülleme).
/// </summary>
public abstract class BaseKayit
{
    private string _baslik = string.Empty;

    public Guid Id { get; init; } = Guid.NewGuid();
    public DateTime OlusturulmaTarihi { get; init; } = DateTime.Now;

    public string Baslik
    {
        get => _baslik;
        set => _baslik = string.IsNullOrWhiteSpace(value)
            ? $"{OlusturulmaTarihi:dd.MM.yyyy} Günlüğü"
            : value.Trim();
    }

    /// <summary>
    /// Kaydı metin olarak formatlar (Çok Biçimlilik - Polymorphism).
    /// </summary>
    public abstract string Formatla();
}
