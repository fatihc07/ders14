using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using GunlukUygulamasi.Models;
using GunlukUygulamasi.Services;

namespace GunlukUygulamasi;

public partial class MainWindow : Window
{
    private readonly IKonumVeHavaServisi _konumVeHavaServisi;
    private readonly IDepolamaServisi _depolamaServisi;
    private readonly ObservableCollection<GunlukKaydi> _kayitlar = [];

    private string _guncelSehir = "Bilinmiyor";
    private double? _guncelSicaklik;

    public MainWindow()
    {
        InitializeComponent();

        _konumVeHavaServisi = new KonumVeHavaServisi();
        _depolamaServisi = new DosyaDepolamaServisi();

        LstKayitlar.ItemsSource = _kayitlar;
        TxtTarih.Text = $"Tarih: {DateTime.Now:dd MMMM yyyy, dddd}";

        Opened += async (_, _) => await BaslangicVerileriniYukleAsync();
    }

    private async Task BaslangicVerileriniYukleAsync()
    {
        var kayitGorevi = _depolamaServisi.KayitlariYukleAsync();
        var havaGorevi = _konumVeHavaServisi.GuncelBilgiGetirAsync();

        await Task.WhenAll(kayitGorevi, havaGorevi);

        _kayitlar.Clear();
        foreach (var kayit in kayitGorevi.Result)
            _kayitlar.Add(kayit);

        var bilgi = havaGorevi.Result;
        _guncelSehir = bilgi.Sehir;
        _guncelSicaklik = bilgi.Sicaklik;

        string sicaklikMetni = _guncelSicaklik.HasValue ? $"{_guncelSicaklik.Value:0.0} °C" : "Ölçülemedi";
        TxtKonumHava.Text = $"Konum: {_guncelSehir} | Sıcaklık: {sicaklikMetni}";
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
                Sicaklik = _guncelSicaklik
            };

            _kayitlar.Insert(0, yeniKayit);
            await _depolamaServisi.KayitlariKaydetAsync(_kayitlar);

            TxtBaslik.Text = string.Empty;
            TxtIcerik.Text = string.Empty;
            TxtDurum.Text = "Günlük kaydedildi!";
            LstKayitlar.SelectedIndex = 0;
        }
        finally
        {
            BtnKaydet.IsEnabled = true;
        }
    }

    private void LstKayitlar_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (LstKayitlar.SelectedItem is BaseKayit seciliKayit)
        {
            // Polymorphism: BaseKayit üzerinden Formatla() çağrılır
            TxtDetay.Text = seciliKayit.Formatla();
        }
        else
        {
            TxtDetay.Text = string.Empty;
        }
    }
}
