using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using System.IO;

namespace KatiYakala
{
    // Renkler ve ortak form elemanları. Oyun kuralları Oyun.cs içinde.
    static class Tasarim
    {
        public static Color Koyu = Color.FromArgb(9, 36, 33);
        public static Color Altin = Color.FromArgb(236, 202, 134);
        public static Color Krem = Color.FromArgb(255, 241, 211);
        public static string Dizin = Path.Combine(Application.StartupPath, "Gorseller");
        static Dictionary<string, Image> resimler = new Dictionary<string, Image>();

        public static Image Resim(string ad)
        {
            if (!resimler.ContainsKey(ad))
                resimler[ad] = Image.FromFile(Path.Combine(Dizin, ad));
            return resimler[ad];
        }

    }
}
