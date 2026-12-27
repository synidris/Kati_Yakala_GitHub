using System.Drawing;
using System.Windows.Forms;

namespace KatiYakala
{
    partial class SkorFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.baslik = new Label();
            this.txtKaydet = new Button();
            this.geri = new Button();
            this.bos = new Label();
            this.grafikBaslik = new Label();
            this.tablo = new DataGridView();
            this.grafik = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.SuspendLayout();
            this.baslik.Name = "baslik";
            this.baslik.Location = new Point(16, 12);
            this.baslik.Size = new Size(449, 50);
            this.baslik.TabIndex = 1;
            this.baslik.Font = new Font("Segoe UI", 23F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.baslik.Text = "Oyun geçmişi   /   ";
            this.baslik.BackColor = Color.Transparent;
            this.baslik.ForeColor = Color.FromArgb(255, 241, 211);
            this.baslik.TextAlign = ContentAlignment.MiddleCenter;
            this.baslik.UseMnemonic = false;
            this.Controls.Add(this.baslik);
            this.txtKaydet.Name = "txtKaydet";
            this.txtKaydet.Location = new Point(482, 18);
            this.txtKaydet.Size = new Size(148, 41);
            this.txtKaydet.TabIndex = 2;
            this.txtKaydet.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.txtKaydet.Text = "TXT kaydet";
            this.txtKaydet.FlatStyle = FlatStyle.Flat;
            this.txtKaydet.FlatAppearance.BorderSize = 0;
            this.txtKaydet.ForeColor = Color.FromArgb(9, 36, 33);
            this.txtKaydet.BackColor = Color.FromArgb(236, 202, 134);
            this.txtKaydet.UseVisualStyleBackColor = false;
            this.txtKaydet.Cursor = Cursors.Hand;
            this.txtKaydet.Click += new System.EventHandler(this.txtKaydet_Click);
            this.Controls.Add(this.txtKaydet);
            this.geri.Name = "geri";
            this.geri.Location = new Point(641, 18);
            this.geri.Size = new Size(113, 41);
            this.geri.TabIndex = 3;
            this.geri.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.geri.Text = "Geri";
            this.geri.FlatStyle = FlatStyle.Flat;
            this.geri.FlatAppearance.BorderSize = 0;
            this.geri.ForeColor = Color.FromArgb(255, 241, 211);
            this.geri.BackColor = Color.FromArgb(30, 71, 61);
            this.geri.UseVisualStyleBackColor = false;
            this.geri.Cursor = Cursors.Hand;
            this.geri.Click += new System.EventHandler(this.geri_Click);
            this.Controls.Add(this.geri);
            this.bos.Name = "bos";
            this.bos.Location = new Point(40, 326);
            this.bos.Size = new Size(700, 60);
            this.bos.TabIndex = 4;
            this.bos.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.bos.Text = "İlk skorun için bir oyun tamamla.";
            this.bos.BackColor = Color.Transparent;
            this.bos.ForeColor = Color.FromArgb(255, 241, 211);
            this.bos.TextAlign = ContentAlignment.MiddleCenter;
            this.bos.UseMnemonic = false;
            this.Controls.Add(this.bos);
            this.grafikBaslik.Name = "grafikBaslik";
            this.grafikBaslik.Location = new Point(60, 271);
            this.grafikBaslik.Size = new Size(660, 37);
            this.grafikBaslik.TabIndex = 5;
            this.grafikBaslik.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.grafikBaslik.Text = "Son 10 oyuna kadar puanların  •  Eskiden yeniye";
            this.grafikBaslik.BackColor = Color.Transparent;
            this.grafikBaslik.ForeColor = Color.FromArgb(255, 241, 211);
            this.grafikBaslik.TextAlign = ContentAlignment.MiddleCenter;
            this.grafikBaslik.UseMnemonic = false;
            this.Controls.Add(this.grafikBaslik);
            this.tablo.Name = "tablo";
            this.tablo.Location = new Point(26, 80);
            this.tablo.Size = new Size(728, 185);
            this.tablo.TabIndex = 6;
            this.Controls.Add(this.tablo);
            this.tablo.ReadOnly = true;
            this.tablo.AllowUserToAddRows = false;
            this.tablo.RowHeadersVisible = false;
            this.tablo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.grafik.Name = "grafik";
            this.grafik.Location = new Point(26, 313);
            this.grafik.Size = new Size(728, 215);
            this.grafik.TabIndex = 7;
            this.Controls.Add(this.grafik);
            this.bos.Visible = false;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(9, 36, 33);
            this.ClientSize = new Size(780, 555);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "SkorFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Skorlarım";
            this.ResumeLayout(false);
        }

        private Label baslik;
        private Button txtKaydet;
        private Button geri;
        private Label bos;
        private Label grafikBaslik;
        private DataGridView tablo;
        private System.Windows.Forms.DataVisualization.Charting.Chart grafik;
    }
}