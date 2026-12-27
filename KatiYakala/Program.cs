using System;
using System.Windows.Forms;

namespace KatiYakala
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                Veritabani.Hazirla();
                Application.Run(new GirisFormu());
            }
            catch (Exception hata)
            {
                MessageBox.Show(Veritabani.HataMesaji(hata), "Katı Yakala");
            }
        }
    }
}
