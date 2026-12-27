# Katı Yakala

C# ve Windows Forms ile geliştirilmiş bir asansör oyunu. Yolcunun istediği kat göründüğünde **Durdur** düğmesine veya boşluk tuşuna basılır. Doğru kat 100 puan kazandırır. Erken durunca veya hedef katı geçince bir can gider.

Her seviyede beş yolcu ve üç can var. Asansör katları sırasıyla 0,7, 0,4 ve 0,3 saniyede geçer.

## Çalıştırma

1. Visual Studio'da **.NET masaüstü geliştirme** ve **.NET Framework 4.8 hedefleme paketi** yüklüyken `KatiYakala.sln` dosyasını açın.
2. NuGet'in `System.Data.SQLite.Core` paketini geri yüklemesini bekleyin. Paket bilgisayarda yoksa ilk derlemede internet gerekir.
3. **F5** ile oyunu başlatın. İlk kullanımda **Kayıt Ol** ile bir oyuncu oluşturun.

Hesaplar ve skorlar yerel SQLite veritabanında tutulur. **Skorlarım** ekranında son 10 oyunun puan grafiği görüntülenebilir ve skor geçmişi TXT olarak kaydedilebilir.

Yolcu görselleri [Microsoft Rocketbox](https://github.com/microsoft/Microsoft-Rocketbox) modellerinden hazırlanmıştır. [MIT lisansı](KatiYakala/Gorseller/Rocketbox.txt)

## Form tasarımı

Çözüm Gezgini’nde GirisFormu.cs, MenuFormu.cs, OyunFormu.cs veya SkorFormu.cs dosyasını seçip Shift+F7 tuşlarına basın. Görsel düzeni tasarım ekranında değiştirin. OyunEkrani.cs çalışma sırasındaki güncellemeleri ve klavye ile ses işlemlerini içerir. Skor grafiği oyun tamamlandığında veri alır.
