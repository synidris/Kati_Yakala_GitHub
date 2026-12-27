using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public partial class SkorFormu : Form
    {
        DataTable kayitlar;

        public SkorFormu() { InitializeComponent(); }

        public SkorFormu(string ad) : this()
        {
            baslik.Text = "Oyun geçmişi   /   " + ad;
            kayitlar = Veritabani.Skorlar(ad);
            tablo.DataSource = kayitlar;
            bool varMi = kayitlar.Rows.Count > 0;
            bos.Visible = !varMi;
            grafik.Visible = grafikBaslik.Visible = varMi;
            if (varMi) GrafikCiz();
        }

        void GrafikCiz()
        {
            grafik.ChartAreas.Add("Alan");
            Series seri = grafik.Series.Add("Puan");
            seri.ChartType = SeriesChartType.Column;
            seri.Color = Color.DarkGoldenrod;
            seri.IsValueShownAsLabel = true;

            int sayi = Math.Min(10, kayitlar.Rows.Count);
            for (int i = 0; i < sayi; i++)
            {
                var satir = kayitlar.Rows[sayi - 1 - i];
                seri.Points.AddXY(i + 1, Convert.ToInt32(satir["Puan"]));
            }
            grafik.ChartAreas[0].AxisY.Maximum = 1600;
            grafik.ChartAreas[0].AxisX.Interval = 1;

        }

        void Kaydet()
        {
            using (var sec = new SaveFileDialog { Filter = "Metin dosyası|*.txt", FileName = "Skorlarim.txt" })
            {
                if (sec.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using (var dosya = new StreamWriter(sec.FileName))
                    {
                        dosya.WriteLine("Tarih\tSeviye\tPuan\tSonuç");
                        foreach (DataRow satir in kayitlar.Rows)
                            dosya.WriteLine(string.Join("\t", satir.ItemArray));
                    }
                }
                catch (Exception hata) { MessageBox.Show(hata.Message); }
            }
        }

        private void txtKaydet_Click(object sender, System.EventArgs e)
        {
            Kaydet();
        }

        private void geri_Click(object sender, System.EventArgs e)
        {
            Close();
        }
    }
}
