using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using GunlukUygulamasi.Models;
using GunlukUygulamasi.Services;

namespace GunlukUygulamasi;

public partial class MainWindow : Window
{
    private readonly IKonumVeHavaServisi _konumVeHavaServisi;
    private readonly IDepolamaServisi _depolamaServisi;
    private readonly List<GunlukKaydi> _tumKayitlar = [];
    private readonly ObservableCollection<GunlukKaydi> _gorunenKayitlar = [];
    private readonly DispatcherTimer _hatirlatmaZamanlayici;

    private string _guncelSehir = "Bilinmiyor";
    private double? _guncelSicaklik;
    private string? _seciliFotografYolu;
    private DateTime? _sonUyariTarihi;

    public MainWindow()
    {
        InitializeComponent();

        _konumVeHavaServisi = new KonumVeHavaServisi();
        _depolamaServisi = new DosyaDepolamaServisi();

        LstKayitlar.ItemsSource = _gorunenKayitlar;
        TxtTarih.Text = $"Tarih: {DateTime.Now:dd MMMM yyyy, dddd}";

        _hatirlatmaZamanlayici = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(15)
        };
        _hatirlatmaZamanlayici.Tick += (_, _) => GunlukHatirlatmaKontrolEt();
        _hatirlatmaZamanlayici.Start();

        Opened += async (_, _) =>
        {
            await BaslangicVerileriniYukleAsync();
            GunlukHatirlatmaKontrolEt();
        };
    }

    private async Task BaslangicVerileriniYukleAsync()
    {
        var kayitGorevi = _depolamaServisi.KayitlariYukleAsync();
        var havaGorevi = _konumVeHavaServisi.GuncelBilgiGetirAsync();

        await Task.WhenAll(kayitGorevi, havaGorevi);

        _tumKayitlar.Clear();
        _tumKayitlar.AddRange(kayitGorevi.Result);
        ListeyiYenile();

        var bilgi = havaGorevi.Result;
        _guncelSehir = bilgi.Sehir;
        _guncelSicaklik = bilgi.Sicaklik;

        string sicaklikMetni = _guncelSicaklik.HasValue ? $"{_guncelSicaklik.Value:0.0} °C" : "Ölçülemedi";
        TxtKonumHava.Text = $"Konum: {_guncelSehir} | Sıcaklık: {sicaklikMetni}";
    }

    private void ListeyiYenile()
    {
        bool sadeceFavoriler = ChkSadeceFavoriler.IsChecked == true;
        var seciliId = (LstKayitlar.SelectedItem as GunlukKaydi)?.Id;

        _gorunenKayitlar.Clear();
        foreach (var kayit in _tumKayitlar.Where(k => !sadeceFavoriler || k.FavoriMi))
            _gorunenKayitlar.Add(kayit);

        if (seciliId.HasValue)
            LstKayitlar.SelectedItem = _gorunenKayitlar.FirstOrDefault(k => k.Id == seciliId.Value);
    }

    private async void BtnFotografSec_Click(object? sender, RoutedEventArgs e)
    {
        var dosyalar = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Günün Fotoğrafını Seç",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Resim Dosyaları")
                {
                    Patterns = ["*.png", "*.jpg", "*.jpeg", "*.webp"]
                }
            ]
        });

        if (dosyalar.Count == 0)
            return;

        _seciliFotografYolu = dosyalar[0].Path.LocalPath;
        TxtSeciliFoto.Text = Path.GetFileName(_seciliFotografYolu);

        if (File.Exists(_seciliFotografYolu))
        {
            ImgOnizleme.Source = new Bitmap(_seciliFotografYolu);
            ImgOnizleme.IsVisible = true;
        }
    }

    private async void BtnKaydet_Click(object? sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtIcerik.Text))
        {
            TxtDurum.Text = "Lütfen bir not yazın.";
            return;
        }

        BtnKaydet.IsEnabled = false;
        try
        {
            var yeniKayit = new GunlukKaydi
            {
                Baslik = TxtBaslik.Text ?? string.Empty,
                Icerik = TxtIcerik.Text,
                Sehir = _guncelSehir,
                Sicaklik = _guncelSicaklik,
                FotografYolu = _seciliFotografYolu
            };

            _tumKayitlar.Insert(0, yeniKayit);
            await _depolamaServisi.KayitlariKaydetAsync(_tumKayitlar);
            ListeyiYenile();

            TxtBaslik.Text = string.Empty;
            TxtIcerik.Text = string.Empty;
            _seciliFotografYolu = null;
            TxtSeciliFoto.Text = "Fotoğraf seçilmedi";
            ImgOnizleme.Source = null;
            ImgOnizleme.IsVisible = false;
            TxtDurum.Text = "Günlük kaydedildi!";
            LstKayitlar.SelectedItem = yeniKayit;
        }
        finally
        {
            BtnKaydet.IsEnabled = true;
        }
    }

    private async void BtnFavori_Click(object? sender, RoutedEventArgs e)
    {
        if (LstKayitlar.SelectedItem is not GunlukKaydi seciliKayit)
            return;

        seciliKayit.FavoriMi = !seciliKayit.FavoriMi;
        await _depolamaServisi.KayitlariKaydetAsync(_tumKayitlar);
        ListeyiYenile();
        DetayGuncelle(seciliKayit);
    }

    private async void BtnSil_Click(object? sender, RoutedEventArgs e)
    {
        if (LstKayitlar.SelectedItem is not GunlukKaydi seciliKayit)
            return;

        _tumKayitlar.Remove(seciliKayit);
        await _depolamaServisi.KayitlariKaydetAsync(_tumKayitlar);
        ListeyiYenile();
        DetayGuncelle(null);
        TxtDurum.Text = "Günlük silindi.";
    }

    private void ChkSadeceFavoriler_Changed(object? sender, RoutedEventArgs e)
    {
        ListeyiYenile();
    }

    private void FontAyari_Changed(object? sender, SelectionChangedEventArgs e)
    {
        if (TxtIcerik is null || TxtDetay is null)
            return;

        string? tur = (CmbFontTuru.SelectedItem as ComboBoxItem)?.Content?.ToString();
        var fontFamily = tur switch
        {
            "Monospace" => new Avalonia.Media.FontFamily("Menlo, Consolas, monospace"),
            "Serif" => new Avalonia.Media.FontFamily("Georgia, Times New Roman, serif"),
            "Sans-Serif" => new Avalonia.Media.FontFamily("Helvetica, Arial, sans-serif"),
            _ => Avalonia.Media.FontFamily.Default
        };

        string? boyutStr = (CmbFontBoyutu.SelectedItem as ComboBoxItem)?.Content?.ToString();
        double boyut = double.TryParse(boyutStr, out double b) ? b : 14;

        TxtIcerik.FontFamily = fontFamily;
        TxtIcerik.FontSize = boyut;
        TxtDetay.FontFamily = fontFamily;
        TxtDetay.FontSize = boyut;
    }

    private void ArkaPlan_Changed(object? sender, SelectionChangedEventArgs e)
    {
        string? secim = (CmbArkaPlan.SelectedItem as ComboBoxItem)?.Content?.ToString();
        string hex = secim switch
        {
            "Gece Mavisi" => "#0B192C",
            "Zümrüt Koyu" => "#0B1F17",
            "Bordo Koyu" => "#1F0D14",
            "Açık Tema" => "#F6F8FA",
            _ => "#0D1117"
        };

        Background = Avalonia.Media.Brush.Parse(hex);
    }

    private void LstKayitlar_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        DetayGuncelle(LstKayitlar.SelectedItem as GunlukKaydi);
    }

    private void DetayGuncelle(GunlukKaydi? seciliKayit)
    {
        if (seciliKayit is null)
        {
            TxtDetay.Text = string.Empty;
            ImgDetay.Source = null;
            ImgDetay.IsVisible = false;
            BtnFavori.IsEnabled = false;
            BtnFavori.Content = "☆ Favoriye Ekle";
            BtnSil.IsEnabled = false;
            return;
        }

        // Polymorphism: BaseKayit üzerinden Formatla() çağrılır
        BaseKayit temelKayit = seciliKayit;
        TxtDetay.Text = temelKayit.Formatla();
        BtnFavori.IsEnabled = true;
        BtnFavori.Content = seciliKayit.FavoriMi ? "★ Favoriden Çıkar" : "☆ Favoriye Ekle";
        BtnSil.IsEnabled = true;

        if (!string.IsNullOrWhiteSpace(seciliKayit.FotografYolu) && File.Exists(seciliKayit.FotografYolu))
        {
            ImgDetay.Source = new Bitmap(seciliKayit.FotografYolu);
            ImgDetay.IsVisible = true;
        }
        else
        {
            ImgDetay.Source = null;
            ImgDetay.IsVisible = false;
        }
    }

    private void GunlukHatirlatmaKontrolEt()
    {
        var simdi = DateTime.Now;
        if (simdi.TimeOfDay < new TimeSpan(12, 50, 0) || _sonUyariTarihi?.Date == simdi.Date)
            return;

        bool bugunKayitVarMi = _tumKayitlar.Any(k => k.OlusturulmaTarihi.Date == simdi.Date);
        if (bugunKayitVarMi)
            return;

        _sonUyariTarihi = simdi;
        TxtDurum.Text = "Uyarı: Hala günlüğünü doldurmadın!";

        try
        {
            if (OperatingSystem.IsMacOS())
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "osascript",
                    CreateNoWindow = true,
                    UseShellExecute = false
                };
                psi.ArgumentList.Add("-e");
                psi.ArgumentList.Add("display notification \"Hala günlüğünü doldurmadın!\" with title \"Akıllı Günlük\"");
                Process.Start(psi);
            }
        }
        catch
        {
            // Sistem bildirimi gönderilemezse uygulama içi uyarı yeterlidir
        }
    }
}
