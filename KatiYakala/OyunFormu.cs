using System;
using System.Windows.Forms;

namespace KatiYakala
{
    public partial class OyunFormu : Form
    {
        string oyuncu;
        Oyun oyun = new Oyun();
        Timer saat = new Timer();
        bool bekliyor;
        int resimNo;

        public OyunFormu() { InitializeComponent(); }

        public OyunFormu(string ad) : this()
        {
            oyuncu = ad;
            OlaylariBagla();
            saat.Tick += KatDegistir;
            Shown += (s, e) => YolcuAl();
            FormClosed += (s, e) => saat.Dispose();
        }

        void YolcuAl()
        {
            oyun.YeniYolcu();
            bekliyor = false;
            yolcu.Image = Tasarim.Resim("Yolcu" + resimNo + ".jpg");
            resimNo = (resimNo + 1) % 5;
            balon.Text = oyun.HedefKat + ". kata lütfen.";
            EkraniGuncelle();
            SesCal("Kapi");
            saat.Interval = oyun.KatSuresi;
            saat.Start();
        }

        // Timer olayı. Her adımda asansör bir kat yükselir.
        void KatDegistir(object sender, EventArgs e)
        {
            if (bekliyor)                 // Sonucu gösterdik, şimdi yeni yolcu gelsin.
            {
                saat.Stop();
                YolcuAl();
                return;
            }

            oyun.Kat++;
            if (oyun.Kat > oyun.HedefKat) AsansoruDurdur();
            else EkraniGuncelle();
        }

        void AsansoruDurdur()
        {
            if (bekliyor || !saat.Enabled) return;
            saat.Stop();
            bool dogru = oyun.Durdur();   // Karşılaştırma ve puan hesabı Oyun.cs içinde
            if (dogru)
            {
                balon.Text = "Doğru kat!  +100";
                SesCal("Zil");
            }
            else if (oyun.Kat < oyun.HedefKat) balon.Text = "Erken durdun!  −1 can";
            else balon.Text = "Katı geçtin!  −1 can";
            EkraniGuncelle();

            if (oyun.Can == 0) { Bitir("Kaybettin"); return; }
            if (oyun.Teslim == 5)
            {
                if (oyun.SonSeviye) { Bitir("Kazandın"); return; }
                oyun.SonrakiSeviye();
                string hiz = oyun.Seviye == 2 ? "0,4" : "0,3";
                MessageBox.Show(this, "5 yolcu ulaştı! Canların yenilendi.\n10 kat var. Kat başına " +
                    hiz + " saniyen var.", oyun.Seviye + ". seviye");
                YolcuAl();
                return;
            }

            bekliyor = true;              // İkinci bir tıklama aynı yolcuyu tekrar saymaz.
            saat.Interval = 1200;
            saat.Start();
        }

        void Bitir(string sonuc)
        {
            try { Veritabani.SkorEkle(oyuncu, oyun, sonuc); }
            catch (Exception hata) { MessageBox.Show(this, "Skor kaydedilemedi. " + hata.Message); }
            MessageBox.Show(this, sonuc + "!   " + oyun.Puan + " puan", "Katı Yakala");
            Close();
        }

        private void dur_Click(object sender, System.EventArgs e)
        {
            AsansoruDurdur();
        }

        private void mola_Click(object sender, System.EventArgs e)
        {
            Duraklat();
        }

        private void ses_Click(object sender, System.EventArgs e)
        {
            SesiDegistir();
        }
    }
}
