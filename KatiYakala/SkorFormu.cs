using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static KatiYakala.Tasarim;

namespace KatiYakala
{
    public class SkorFormu : Form
    {
        DataTable kayitlar;

        public SkorFormu(string ad)
        {
            Text = "Skorlarım";
            ClientSize = new Size(780, 555);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Koyu;
            Metin(this, "Oyun geçmişi   /   " + ad, 16, 12, 449, 50, 23);
            Buton(this, "TXT kaydet", 482, 18, 148, 41, Kaydet, true);
            Buton(this, "Geri", 641, 18, 113, 41, Close);

            kayitlar = Veritabani.Skorlar(ad);
            var tablo = new DataGridView { ReadOnly = true, AllowUserToAddRows = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
            tablo.SetBounds(26, 80, 728, 185);
            tablo.DataSource = kayitlar;
            Controls.Add(tablo);

            if (kayitlar.Rows.Count == 0)
                Metin(this, "İlk skorun için bir oyun tamamla.", 40, 326, 700, 60, 20);
            else GrafikCiz();
        }

        void GrafikCiz()
        {
            Metin(this, "Son 10 oyuna kadar puanların  •  Eskiden yeniye", 60, 271, 660, 37, 16);
            Chart grafik = new Chart();
            grafik.SetBounds(26, 313, 728, 215);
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
            Controls.Add(grafik);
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
    }
}
