using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public class GirisFormu : Form
    {
        readonly TextBox ad = new TextBox();
        readonly TextBox sifre = new TextBox();
        readonly Label baslik, bilgi;
        readonly Button onay, degistir;
        bool kayitEkrani, mesgul;

        public GirisFormu()
        {
            Panel p = Ekran(this);
            baslik = Metin(p, "", 40, 121, 364, 47, 26);
            Metin(p, "Oyuncu adı", 58, 174, 320, 28, 15).TextAlign = ContentAlignment.MiddleLeft;
            ad.SetBounds(60, 205, 324, 35);
            ad.Font = Yazi(19);
            ad.MaxLength = 18;
            p.Controls.Add(ad);
            Metin(p, "Parola", 58, 248, 320, 28, 15).TextAlign = ContentAlignment.MiddleLeft;
            sifre.SetBounds(60, 280, 324, 35);
            sifre.Font = Yazi(19);
            sifre.UseSystemPasswordChar = true;
            sifre.MaxLength = 100;
            p.Controls.Add(sifre);
            bilgi = Metin(p, "", 46, 318, 352, 87, 15);
            onay = Buton(p, "", 60, 414, 324, 53, Onayla, true);
            degistir = Buton(p, "", 60, 480, 324, 48, EkranDegistir);
            AcceptButton = onay;
            FormClosing += (s, e) => { if (mesgul && e.CloseReason == CloseReason.UserClosing) e.Cancel = true; };
            EkraniGoster(false);
        }

        // İki işlem aynı formda. KAYIT OL önce kayıt ekranını açar.
        void EkranDegistir()
        {
            if (mesgul) return;
            EkraniGoster(!kayitEkrani);
            ad.Focus();
        }

        void EkraniGoster(bool kayit)
        {
            kayitEkrani = kayit;
            baslik.Text = kayit ? "Yeni oyuncu kaydı" : "Oyuncu girişi";
            onay.Text = kayit ? "HESAP OLUŞTUR" : "GİRİŞ YAP";
            degistir.Text = kayit ? "Girişe dön" : "KAYIT OL";
            bilgi.ForeColor = Altin;
            bilgi.Text = kayit ? "Ad 3–18, parola 6–100 karakter olmalı.\nBu oyun için ayrı bir parola seç."
                               : "Henüz hesabın yoksa KAYIT OL'u seç.";
        }

        void Uyar(string neden)
        {
            bilgi.ForeColor = Color.FromArgb(255, 175, 147);
            bilgi.Text = neden;
        }

        async void Onayla()
        {
            if (mesgul) return;
            string oyuncu = ad.Text.Trim();
            string parola = sifre.Text;
            if (oyuncu.Length < 3) { Uyar("Oyuncu adı en az 3 karakter olmalı."); ad.Focus(); return; }
            if (parola.Length < 6 || string.IsNullOrWhiteSpace(parola))
            {
                Uyar("Parola en az 6 karakter olmalı ve yalnızca boşluklardan oluşmamalı.");
                sifre.Focus();
                return;
            }

            // Veritabanı çalışırken ikinci kez kaydetmeyi ve formun donmasını önle.
            mesgul = true;
            ad.Enabled = sifre.Enabled = onay.Enabled = degistir.Enabled = false;
            bilgi.ForeColor = Altin;
            bilgi.Text = kayitEkrani ? "Hesap oluşturuluyor…" : "Giriş kontrol ediliyor…";
            bool basarili;
            try
            {
                if (kayitEkrani) basarili = await Task.Run(() => Veritabani.Kayit(oyuncu, parola));
                else basarili = await Task.Run(() => Veritabani.Giris(oyuncu, parola));
            }
            catch (Exception hata)
            {
                Uyar("İşlem tamamlanamadı. Bilgilerin bu ekranda kaldı.");
                MessageBox.Show(this, Veritabani.HataMesaji(hata),
                    kayitEkrani ? "Kayıt sorunu" : "Giriş sorunu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            finally
            {
                mesgul = false;
                ad.Enabled = sifre.Enabled = onay.Enabled = degistir.Enabled = true;
            }

            if (!basarili)
            {
                Uyar(kayitEkrani ? "Bu oyuncu adı kayıtlı. Girişe dön veya başka bir ad seç."
                                : "Oyuncu adı veya parola hatalı. Büyük ve küçük harfleri kontrol et.");
                if (kayitEkrani) ad.Focus(); else sifre.Focus();
                return;
            }

            ad.Text = oyuncu;
            sifre.Clear();
            if (kayitEkrani)
            {
                EkraniGoster(false);
                bilgi.ForeColor = Color.PaleGreen;
                bilgi.Text = "Hesap oluşturuldu. Parolanı tekrar yazıp GİRİŞ YAP'a bas.";
                sifre.Focus();
                return;
            }

            Hide();
            try { using (var menu = new MenuFormu(oyuncu)) menu.ShowDialog(); }
            finally { EkraniGoster(false); Show(); sifre.Focus(); }
        }
    }
}
