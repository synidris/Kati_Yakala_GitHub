using System.Drawing;
using System.Windows.Forms;

namespace KatiYakala
{
    partial class GirisFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GirisFormu));
            this.panelSag = new Panel();
            this.kapak = new PictureBox();
            this.baslik = new Label();
            this.adEtiket = new Label();
            this.ad = new TextBox();
            this.parolaEtiket = new Label();
            this.sifre = new TextBox();
            this.bilgi = new Label();
            this.onay = new Button();
            this.degistir = new Button();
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
            this.baslik.Name = "baslik";
            this.baslik.Location = new Point(40, 121);
            this.baslik.Size = new Size(364, 47);
            this.baslik.TabIndex = 3;
            this.baslik.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.baslik.Text = "Oyuncu girişi";
            this.baslik.BackColor = Color.Transparent;
            this.baslik.ForeColor = Color.FromArgb(255, 241, 211);
            this.baslik.TextAlign = ContentAlignment.MiddleCenter;
            this.baslik.UseMnemonic = false;
            this.panelSag.Controls.Add(this.baslik);
            this.adEtiket.Name = "adEtiket";
            this.adEtiket.Location = new Point(58, 174);
            this.adEtiket.Size = new Size(320, 28);
            this.adEtiket.TabIndex = 4;
            this.adEtiket.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.adEtiket.Text = "Oyuncu adı";
            this.adEtiket.BackColor = Color.Transparent;
            this.adEtiket.ForeColor = Color.FromArgb(255, 241, 211);
            this.adEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.adEtiket.UseMnemonic = false;
            this.panelSag.Controls.Add(this.adEtiket);
            this.ad.Name = "ad";
            this.ad.Location = new Point(60, 205);
            this.ad.Size = new Size(324, 35);
            this.ad.TabIndex = 5;
            this.ad.Font = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.panelSag.Controls.Add(this.ad);
            this.ad.MaxLength = 18;
            this.parolaEtiket.Name = "parolaEtiket";
            this.parolaEtiket.Location = new Point(58, 248);
            this.parolaEtiket.Size = new Size(320, 28);
            this.parolaEtiket.TabIndex = 6;
            this.parolaEtiket.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.parolaEtiket.Text = "Parola";
            this.parolaEtiket.BackColor = Color.Transparent;
            this.parolaEtiket.ForeColor = Color.FromArgb(255, 241, 211);
            this.parolaEtiket.TextAlign = ContentAlignment.MiddleLeft;
            this.parolaEtiket.UseMnemonic = false;
            this.panelSag.Controls.Add(this.parolaEtiket);
            this.sifre.Name = "sifre";
            this.sifre.Location = new Point(60, 280);
            this.sifre.Size = new Size(324, 35);
            this.sifre.TabIndex = 7;
            this.sifre.Font = new Font("Segoe UI", 19F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.panelSag.Controls.Add(this.sifre);
            this.sifre.MaxLength = 100;
            this.sifre.UseSystemPasswordChar = true;
            this.bilgi.Name = "bilgi";
            this.bilgi.Location = new Point(46, 318);
            this.bilgi.Size = new Size(352, 87);
            this.bilgi.TabIndex = 8;
            this.bilgi.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.bilgi.Text = "Henüz hesabın yoksa KAYIT OL'u seç.";
            this.bilgi.BackColor = Color.Transparent;
            this.bilgi.ForeColor = Color.FromArgb(236, 202, 134);
            this.bilgi.TextAlign = ContentAlignment.MiddleCenter;
            this.bilgi.UseMnemonic = false;
            this.panelSag.Controls.Add(this.bilgi);
            this.onay.Name = "onay";
            this.onay.Location = new Point(60, 414);
            this.onay.Size = new Size(324, 53);
            this.onay.TabIndex = 9;
            this.onay.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.onay.Text = "GİRİŞ YAP";
            this.onay.FlatStyle = FlatStyle.Flat;
            this.onay.FlatAppearance.BorderSize = 0;
            this.onay.ForeColor = Color.FromArgb(9, 36, 33);
            this.onay.BackColor = Color.FromArgb(236, 202, 134);
            this.onay.UseVisualStyleBackColor = false;
            this.onay.Cursor = Cursors.Hand;
            this.onay.Click += new System.EventHandler(this.onay_Click);
            this.panelSag.Controls.Add(this.onay);
            this.degistir.Name = "degistir";
            this.degistir.Location = new Point(60, 480);
            this.degistir.Size = new Size(324, 48);
            this.degistir.TabIndex = 10;
            this.degistir.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
            this.degistir.Text = "KAYIT OL";
            this.degistir.FlatStyle = FlatStyle.Flat;
            this.degistir.FlatAppearance.BorderSize = 0;
            this.degistir.ForeColor = Color.FromArgb(255, 241, 211);
            this.degistir.BackColor = Color.FromArgb(30, 71, 61);
            this.degistir.UseVisualStyleBackColor = false;
            this.degistir.Cursor = Cursors.Hand;
            this.degistir.Click += new System.EventHandler(this.degistir_Click);
            this.panelSag.Controls.Add(this.degistir);
            this.AcceptButton = this.onay;
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(9, 36, 33);
            this.ClientSize = new Size(1080, 640);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "GirisFormu";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Katı Yakala";
            this.ResumeLayout(false);
        }

        private Panel panelSag;
        private PictureBox kapak;
        private Label baslik;
        private Label adEtiket;
        private TextBox ad;
        private Label parolaEtiket;
        private TextBox sifre;
        private Label bilgi;
        private Button onay;
        private Button degistir;
    }
}
