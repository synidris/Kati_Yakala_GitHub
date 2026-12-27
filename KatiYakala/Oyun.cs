using System;
namespace KatiYakala
{
    public class Oyun
    {
        Random rastgele = new Random();
        public int Kat, HedefKat, Puan, Teslim;
        public int Seviye = 1, Can = 3;
        // Timer aralıkları milisaniye cinsinden. Seviye numaraları 1'den başlar.
        readonly int[] sureler = { 700, 400, 300 };
        public int KatSuresi => sureler[Seviye - 1];
        public bool SonSeviye => Seviye == sureler.Length;

        public void YeniYolcu()
        {
            Kat = 0;
            int enUstKat = Seviye == 1 ? 5 : 10;
            HedefKat = rastgele.Next(1, enUstKat + 1);
        }

        // Düğmeye basınca veya hedef katı geçince bir kez çağrılır.
        public bool Durdur()
        {
            if (Kat == HedefKat)
            {
                Puan += 100;
                Teslim++;
                return true;
            }
            Can--;
            return false;
        }

        public void SonrakiSeviye()
        {
            if (SonSeviye) return;
            Seviye++;
            Teslim = 0;
            Can = 3;  // Puan korunur.
        }
    }
}
