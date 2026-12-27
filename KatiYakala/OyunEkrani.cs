using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    // OyunFormu'nun ekrandaki elemanları. Koordinatlar yalnızca burada ayarlanır.
    public partial class OyunFormu
    {
        PictureBox yolcu, kat, can, adim;
        Label balon, seviye, puan, teslim;
        Button mola, ses;
        bool sesAcik = true, boslukBasili;
        SoundPlayer efekt = new SoundPlayer();

        void EkraniKur()
        {
            Panel p = Ekran(this, true);
            yolcu = ResimKutusu(this, "", 0, 0, 640, 640);
            var konusma = ResimKutusu(yolcu, "Balon.png", 176, 101, 297, 82);
            balon = Metin(konusma, "", 8, 7, 281, 52, 21);
            balon.ForeColor = Koyu;
            seviye = Metin(p, "", 51, 149, 98, 36, 25);
            puan = Metin(p, "", 162, 149, 116, 36, 25);
            can = ResimKutusu(p, "", 304, 149, 85, 25);
            kat = ResimKutusu(p, "", 107, 231, 211, 120);
            teslim = Metin(p, "", 302, 376, 90, 39, 22);
            teslim.TextAlign = ContentAlignment.MiddleRight;
            adim = ResimKutusu(p, "", 51, 413, 342, 11);
            var dur = ResimKutusu(p, "Durdur.png", 50, 450, 344, 84);
            dur.Cursor = Cursors.Hand;
            dur.Click += (s, e) => AsansoruDurdur();
            mola = Buton(p, "DURAKLAT", 51, 547, 165, 38, Duraklat);
            ses = Buton(p, "SES AÇIK", 228, 547, 165, 38, SesiDegistir);
            Metin(p, "Boşluk tuşuyla da durdurabilirsin.", 40, 589, 364, 26, 13).ForeColor = Altin;
            KeyPreview = true;
            KeyDown += TusBasildi;
            KeyUp += (s, e) => { if (e.KeyCode == Keys.Space) boslukBasili = false; };
            Deactivate += (s, e) => { boslukBasili = false; if (saat.Enabled) Duraklat(); };
            FormClosed += (s, e) => efekt.Dispose();
        }

        void EkraniGuncelle()
        {
            seviye.Text = oyun.Seviye.ToString();
            puan.Text = oyun.Puan.ToString();
            teslim.Text = oyun.Teslim + " / 5";
            can.Image = Resim("Can" + oyun.Can + ".png");
            adim.Image = Resim("Adim" + oyun.Teslim + ".png");
            kat.Image = oyun.Kat > oyun.HedefKat ? Resim("Gecti.png") : Resim("Kat" + oyun.Kat + ".png");
        }

        void TusBasildi(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Space) return;
            e.SuppressKeyPress = true;
            if (!boslukBasili) { boslukBasili = true; AsansoruDurdur(); }
        }

        void Duraklat()
        {
            saat.Enabled = !saat.Enabled;
            mola.Text = saat.Enabled ? "DURAKLAT" : "DEVAM ET";
        }

        void SesiDegistir()
        {
            sesAcik = !sesAcik;
            if (!sesAcik) efekt.Stop();
            ses.Text = sesAcik ? "SES AÇIK" : "SES KAPALI";
        }

        void SesCal(string ad)
        {
            if (!sesAcik) return;
            try { efekt.SoundLocation = Path.Combine(Dizin, ad + ".wav"); efekt.Play(); }
            catch { SesiDegistir(); }
        }
    }
}
