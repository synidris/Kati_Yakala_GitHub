using System.Drawing;
using System.Windows.Forms;

namespace KatiYakala
{
    partial class MenuFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuFormu));
            this.panelSag = new Panel();
            this.kapak = new PictureBox();
            this.karsilama = new Label();
            this.aciklama = new Label();
            this.basla = new Button();
            this.skorlarim = new Button();
            this.kurallar = new Button();
            this.cikis = new Button();
            this.SuspendLayout();
            this.panelSag.Name = "panelSag";
            this.panelSag.Location = new Point(640, 0);
            this.panelSag.Size = new Size(440, 640);
            this.panelSag.TabIndex = 1;
            this.panelSag.BackgroundImage = ((Image)(resources.GetObject("panelSag.BackgroundImage")));
            this.Controls.Add(this.panelSag);
            this.kapak.Name = "kapak";
            this.kapak.Location = new Point(0, 0);
            this.kapak.Size = new Size(640, 640);
            this.kapak.TabIndex = 2;
            this.kapak.BackColor = Color.Transparent;
            this.kapak.SizeMode = PictureBoxSizeMode.StretchImage;
            this.kapak.Image = ((Image)(resources.GetObject("kapak.Image")));
            this.Controls.Add(this.kapak);
            this.karsilama.Name = "karsilama";
            this.karsilama.Location = new Point(47, 143);
            this.karsilama.Size = new Size(350, 48);
            this.karsilama.TabIndex = 3;
            this.karsilama.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.karsilama.Text = "Hoş geldin, ";
            this.karsilama.BackColor = Color.Transparent;
            this.karsilama.ForeColor = Color.FromArgb(255, 241, 211);
            this.karsilama.TextAlign = ContentAlignment.MiddleCenter;
            this.karsilama.UseMnemonic = false;
            this.panelSag.Controls.Add(this.karsilama);
            this.aciklama.Name = "aciklama";
            this.aciklama.Location = new Point(48, 200);
            this.aciklama.Size = new Size(348, 74);
            this.aciklama.TabIndex = 4;
            this.aciklama.Font = new Font("Segoe UI", 17F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.aciklama.Text = "Otelin asansörü sana emanet.\nYolcunun istediği katı yakala!";
            this.aciklama.BackColor = Color.Transparent;
            this.aciklama.ForeColor = Color.FromArgb(255, 241, 211);
            this.aciklama.TextAlign = ContentAlignment.MiddleCenter;
            this.aciklama.UseMnemonic = false;
            this.panelSag.Controls.Add(this.aciklama);
            this.basla.Name = "basla";
            this.basla.Location = new Point(60, 309);
            this.basla.Size = new Size(324, 58);
            this.basla.TabIndex = 5;
            this.basla.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.basla.Text = "OYUNA BAŞLA";
            this.basla.FlatStyle = FlatStyle.Flat;
            this.basla.FlatAppearance.BorderSize = 0;
            this.basla.ForeColor = Color.FromArgb(9, 36, 33);
            this.basla.BackColor = Color.FromArgb(236, 202, 134);
            this.basla.UseVisualStyleBackColor = false;
            this.basla.Cursor = Cursors.Hand;
            this.basla.Click += new System.EventHandler(this.basla_Click);
            this.panelSag.Controls.Add(this.basla);
            this.skorlarim.Name = "skorlarim";
            this.skorlarim.Location = new Point(60, 383);
            this.skorlarim.Size = new Size(324, 49);
            this.skorlarim.TabIndex = 6;
            this.skorlarim.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.skorlarim.Text = "Skorlarım";
            this.skorlarim.FlatStyle = FlatStyle.Flat;
            this.skorlarim.FlatAppearance.BorderSize = 0;
            this.skorlarim.ForeColor = Color.FromArgb(255, 241, 211);
            this.skorlarim.BackColor = Color.FromArgb(30, 71, 61);
            this.skorlarim.UseVisualStyleBackColor = false;
            this.skorlarim.Cursor = Cursors.Hand;
            this.skorlarim.Click += new System.EventHandler(this.skorlarim_Click);
            this.panelSag.Controls.Add(this.skorlarim);
            this.kurallar.Name = "kurallar";
            this.kurallar.Location = new Point(60, 447);
            this.kurallar.Size = new Size(324, 49);
            this.kurallar.TabIndex = 7;
            this.kurallar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.kurallar.Text = "Nasıl oynanır?";
            this.kurallar.FlatStyle = FlatStyle.Flat;
            this.kurallar.FlatAppearance.BorderSize = 0;
            this.kurallar.ForeColor = Color.FromArgb(255, 241, 211);
            this.kurallar.BackColor = Color.FromArgb(30, 71, 61);
            this.kurallar.UseVisualStyleBackColor = false;
            this.kurallar.Cursor = Cursors.Hand;
            this.kurallar.Click += new System.EventHandler(this.kurallar_Click);
            this.panelSag.Controls.Add(this.kurallar);
            this.cikis.Name = "cikis";
            this.cikis.Location = new Point(60, 511);
            this.cikis.Size = new Size(324, 49);
            this.cikis.TabIndex = 8;
            this.cikis.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.cikis.Text = "Oturumu kapat";
            this.cikis.FlatStyle = FlatStyle.Flat;
            this.cikis.FlatAppearance.BorderSize = 0;
            this.cikis.ForeColor = Color.FromArgb(255, 241, 211);
            this.cikis.BackColor = Color.FromArgb(30, 71, 61);
            this.cikis.UseVisualStyleBackColor = false;
            this.cikis.Cursor = Cursors.Hand;
            this.cikis.Click += new System.EventHandler(this.cikis_Click);
            this.panelSag.Controls.Add(this.cikis);
            this.AcceptButton = this.basla;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(9, 36, 33);
            this.ClientSize = new Size(1080, 640);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MenuFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Katı Yakala";
            this.ResumeLayout(false);
        }

        private Panel panelSag;
        private PictureBox kapak;
        private Label karsilama;
        private Label aciklama;
        private Button basla;
        private Button skorlarim;
        private Button kurallar;
        private Button cikis;
    }
}
