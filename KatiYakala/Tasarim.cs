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

        public static Font Yazi(int boy)
        {
            return new Font("Segoe UI", boy, FontStyle.Bold, GraphicsUnit.Pixel);
        }

        public static Label Metin(Control ust, string yazi, int x, int y, int w, int h, int boy)
        {
            var etiket = new Label { Text = yazi, Font = Yazi(boy), ForeColor = Krem,
                BackColor = Color.Transparent, TextAlign = ContentAlignment.MiddleCenter, UseMnemonic = false };
            etiket.SetBounds(x, y, w, h);
            ust.Controls.Add(etiket);
            return etiket;
        }

        public static Button Buton(Control ust, string yazi, int x, int y, int w, int h, Action islem, bool ana = false)
        {
            var tus = new Button { Text = yazi, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                Font = Yazi(h < 45 ? 14 : 18), ForeColor = ana ? Koyu : Krem,
                BackColor = ana ? Altin : Color.FromArgb(30, 71, 61) };
            tus.FlatAppearance.BorderSize = 0;
            tus.SetBounds(x, y, w, h);
            tus.Click += (s, e) => islem();
            ust.Controls.Add(tus);
            return tus;
        }

        public static PictureBox ResimKutusu(Control ust, string ad, int x, int y, int w, int h)
        {
            var kutu = new PictureBox { BackColor = Color.Transparent, SizeMode = PictureBoxSizeMode.StretchImage };
            kutu.SetBounds(x, y, w, h);
            if (ad != "") kutu.Image = Resim(ad);
            ust.Controls.Add(kutu);
            return kutu;
        }

        public static Panel Ekran(Form form, bool oyun = false)
        {
            form.Text = "Katı Yakala";
            form.StartPosition = FormStartPosition.CenterScreen;
            form.AutoScaleMode = AutoScaleMode.None;
            form.FormBorderStyle = FormBorderStyle.FixedSingle;
            form.MaximizeBox = false;
            form.BackColor = Koyu;
            form.ClientSize = new Size(1080, 640);
            if (!oyun) ResimKutusu(form, "Yolcu0.jpg", 0, 0, 640, 640);
            var panel = new Panel { BackgroundImage = Resim(oyun ? "Panel.png" : "Menu.png") };
            panel.SetBounds(640, 0, 440, 640);
            form.Controls.Add(panel);
            return panel;
        }
    }
}
