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
        bool sesAcik = true, boslukBasili;
        SoundPlayer efekt = new SoundPlayer();

        void OlaylariBagla()
        {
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
