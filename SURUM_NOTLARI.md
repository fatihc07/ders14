# Sürüm Notları

## v1.2.0 (22.12.2026)
- **Fotoğraf Ekleme:** Günlük notlarına `📷 Fotoğraf Ekle` butonuyla görsel ekleme, küçük önizleme ve detay panelinde fotoğraf görüntüleme desteği eklendi.
- **Favori Günlükler:** Seçili günlükleri `★ Favoriye Ekle / Çıkar` özelliği ve `★ Favoriler` filtreleme seçeneği eklendi.
- **23:00 Hatırlatma Uyarısı:** Saat 23:00'e kadar o güne ait günlük kaydı girilmemişse macOS sistem bildirimi ve uygulama içi uyarı ("Hala günlüğünü doldurmadın!") eklendi.

## v1.1.1 (22.12.2026)
- **Dinamik Konum İyileştirmesi:** `KonumVeHavaServisi` güncellendi; birincil kaynak olarak `ipinfo.io`, yedek (fallback) kaynak olarak `ipwho.is` kullanılarak şehir ve koordinat tespiti daha doğru hale getirildi.

## v1.1.0 (22.12.2026)
- **Dark Cloud Teması:** Uygulama arayüzü tamamen siyah/koyu (`#0D1117` ve `#161B22`) renk paletine geçirildi.
- **Koyu Tema Bileşenleri:** Metin kutuları, geçmiş günlükler listesi, detay önizleme alanı ve kaydet butonu Dark Cloud temasına uyarlandı; üst kısma `☁ Dark Cloud` rozeti eklendi.

## v1.0.0 (22.12.2026)
- **Avalonia UI Masaüstü Formu:** Yeni günlük notu ekleme, geçmiş günlükleri listeleme ve seçili günlüğün detayını görüntüleme arayüzü eklendi (`MainWindow.axaml`).
- **OOP Mimarisi:** Nesne Yönelimli Programlamanın 3 temel kuralına (Kapsülleme, Kalıtım, Çok Biçimlilik) uygun `BaseKayit` ve `GunlukKaydi` modelleri oluşturuldu.
- **Otomatik Tarih, Konum ve Sıcaklık:** Uygulama açılışında tarih otomatik atanır; kullanıcının bulunduğu şehir ve anlık sıcaklık bilgisi `KonumVeHavaServisi` üzerinden otomatik çekilerek nota kaydedilir.
- **Yerel Depolama:** Günlük kayıtları `DosyaDepolamaServisi` ile JSON formatında yerel olarak saklanır.
