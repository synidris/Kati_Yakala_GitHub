using System.Windows.Forms;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public class MenuFormu : Form
    {
        string oyuncu;

        public MenuFormu(string ad)
        {
            oyuncu = ad;
            Panel p = Ekran(this);
            Metin(p, "Hoş geldin, " + ad, 47, 143, 350, 48, 22);
            Metin(p, "Otelin asansörü sana emanet.\nYolcunun istediği katı yakala!", 48, 200, 348, 74, 17);
            AcceptButton = Buton(p, "OYUNA BAŞLA", 60, 309, 324, 58, Oyna, true);
            Buton(p, "Skorlarım", 60, 383, 324, 49, Skorlar);
            Buton(p, "Nasıl oynanır?", 60, 447, 324, 49, Kurallar);
            Buton(p, "Oturumu kapat", 60, 511, 324, 49, Close);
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
    }
}
