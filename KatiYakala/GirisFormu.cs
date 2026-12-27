using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public partial class GirisFormu : Form
    {
        bool kayitEkrani, mesgul;

        public GirisFormu()
        {
            InitializeComponent();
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

        private void onay_Click(object sender, System.EventArgs e)
        {
            Onayla();
        }

        private void degistir_Click(object sender, System.EventArgs e)
        {
            EkranDegistir();
        }
    }
}
