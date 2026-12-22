// Giriş ekranının tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class GirisEkrani
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblBaslik = new Label();
            grpGiris = new GroupBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblSifre = new Label();
            txtSifre = new TextBox();
            btnGiris = new Button();
            btnCikis = new Button();
            lblDurum = new Label();
            grpGiris.SuspendLayout();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(91, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ders Asistanı";
            // 
            // grpGiris
            // 
            grpGiris.Controls.Add(lblKullaniciAdi);
            grpGiris.Controls.Add(txtKullaniciAdi);
            grpGiris.Controls.Add(lblSifre);
            grpGiris.Controls.Add(txtSifre);
            grpGiris.Location = new Point(20, 50);
            grpGiris.Name = "grpGiris";
            grpGiris.Size = new Size(320, 115);
            grpGiris.TabIndex = 1;
            grpGiris.TabStop = false;
            grpGiris.Text = "Kullanıcı Bilgileri";
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Location = new Point(15, 33);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(98, 15);
            lblKullaniciAdi.TabIndex = 0;
            lblKullaniciAdi.Text = "Kullanıcı Adı:";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.Location = new Point(110, 30);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(190, 23);
            txtKullaniciAdi.TabIndex = 1;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Location = new Point(15, 73);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(42, 15);
            lblSifre.TabIndex = 2;
            lblSifre.Text = "Şifre:";
            // 
            // txtSifre
            // 
            txtSifre.Location = new Point(110, 70);
            txtSifre.Name = "txtSifre";
            txtSifre.PasswordChar = '*';
            txtSifre.Size = new Size(190, 23);
            txtSifre.TabIndex = 3;
            // 
            // btnGiris
            // 
            btnGiris.Location = new Point(20, 175);
            btnGiris.Name = "btnGiris";
            btnGiris.Size = new Size(155, 32);
            btnGiris.TabIndex = 2;
            btnGiris.Text = "Giriş Yap";
            btnGiris.UseVisualStyleBackColor = true;
            btnGiris.Click += btnGiris_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(185, 175);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(155, 32);
            btnCikis.TabIndex = 3;
            btnCikis.Text = "Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(20, 222);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(84, 15);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum: hazır";
            // 
            // GirisEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(360, 255);
            Controls.Add(lblDurum);
            Controls.Add(btnCikis);
            Controls.Add(btnGiris);
            Controls.Add(grpGiris);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "GirisEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ders Asistanı - Giriş";
            AcceptButton = btnGiris;
            grpGiris.ResumeLayout(false);
            grpGiris.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private GroupBox grpGiris;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblSifre;
        private TextBox txtSifre;
        private Button btnGiris;
        private Button btnCikis;
        private Label lblDurum;
    }
}
