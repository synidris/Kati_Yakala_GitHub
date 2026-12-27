using System.Windows.Forms;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public partial class MenuFormu : Form
    {
        string oyuncu;

        public MenuFormu() { InitializeComponent(); }

        public MenuFormu(string ad) : this()
        {
            oyuncu = ad;
            karsilama.Text = "Hoş geldin, " + ad;
        }

        void Oyna()
        {
            using (var oyun = new OyunFormu(oyuncu)) oyun.ShowDialog(this);
        }

        void Skorlar()
        {
            using (var skor = new SkorFormu(oyuncu)) skor.ShowDialog(this);
        }

        void Kurallar()
        {
            MessageBox.Show(this, "Gösterge 00'dan başlar. Yolcunun istediği kat göründüğünde DURDUR düğmesine veya boşluk tuşuna bas.\n\n" +
                "Doğru kat 100 puan kazandırır. Erken durursan veya hedefi geçersen 1 can kaybedersin.\n\n" +
                "1. seviye      5 kat, kat başına 0,7 saniye\n2. seviye    10 kat, kat başına 0,4 saniye\n3. seviye    10 kat, kat başına 0,3 saniye\n\n" +
                "Her seviyede 3 canla başlarsın. Üç seviyede beşer yolcu ulaştırırsan 1.500 puanla kazanırsın.", "Nasıl oynanır?");
        }

        private void basla_Click(object sender, System.EventArgs e)
        {
            Oyna();
        }

        private void skorlarim_Click(object sender, System.EventArgs e)
        {
            Skorlar();
        }

        private void kurallar_Click(object sender, System.EventArgs e)
        {
            Kurallar();
        }

        private void cikis_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
