// Dersler ekranının tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class DerslerEkrani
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
            grpBilgi = new GroupBox();
            lblDersAdi = new Label();
            txtDersAdi = new TextBox();
            lblKredi = new Label();
            txtKredi = new TextBox();
            grpIslemler = new GroupBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnKapat = new Button();
            dgvDersler = new DataGridView();
            lblDurum = new Label();
            grpBilgi.SuspendLayout();
            grpIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDersler).BeginInit();
            SuspendLayout();
            // 
            // grpBilgi
            // 
            grpBilgi.Controls.Add(lblDersAdi);
            grpBilgi.Controls.Add(txtDersAdi);
            grpBilgi.Controls.Add(lblKredi);
            grpBilgi.Controls.Add(txtKredi);
            grpBilgi.Location = new Point(12, 12);
            grpBilgi.Name = "grpBilgi";
            grpBilgi.Size = new Size(330, 120);
            grpBilgi.TabIndex = 0;
            grpBilgi.TabStop = false;
            grpBilgi.Text = "Ders Bilgileri";
            // 
            // lblDersAdi
            // 
            lblDersAdi.AutoSize = true;
            lblDersAdi.Location = new Point(15, 33);
            lblDersAdi.Name = "lblDersAdi";
            lblDersAdi.Size = new Size(63, 15);
            lblDersAdi.TabIndex = 0;
            lblDersAdi.Text = "Ders Adı:";
            // 
            // txtDersAdi
            // 
            txtDersAdi.Location = new Point(115, 30);
            txtDersAdi.Name = "txtDersAdi";
            txtDersAdi.Size = new Size(200, 23);
            txtDersAdi.TabIndex = 1;
            // 
            // lblKredi
            // 
            lblKredi.AutoSize = true;
            lblKredi.Location = new Point(15, 73);
            lblKredi.Name = "lblKredi";
            lblKredi.Size = new Size(42, 15);
            lblKredi.TabIndex = 2;
            lblKredi.Text = "Kredi:";
            // 
            // txtKredi
            // 
            txtKredi.Location = new Point(115, 70);
            txtKredi.Name = "txtKredi";
            txtKredi.Size = new Size(200, 23);
            txtKredi.TabIndex = 3;
            // 
            // grpIslemler
            // 
            grpIslemler.Controls.Add(btnEkle);
            grpIslemler.Controls.Add(btnGuncelle);
            grpIslemler.Controls.Add(btnSil);
            grpIslemler.Controls.Add(btnTemizle);
            grpIslemler.Location = new Point(12, 140);
            grpIslemler.Name = "grpIslemler";
            grpIslemler.Size = new Size(330, 110);
            grpIslemler.TabIndex = 1;
            grpIslemler.TabStop = false;
            grpIslemler.Text = "İşlemler";
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(15, 25);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(145, 30);
            btnEkle.TabIndex = 0;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(170, 25);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(145, 30);
            btnGuncelle.TabIndex = 1;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnSil
            // 
            btnSil.Location = new Point(15, 65);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(145, 30);
            btnSil.TabIndex = 2;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(170, 65);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(145, 30);
            btnTemizle.TabIndex = 3;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(12, 260);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(330, 32);
            btnKapat.TabIndex = 2;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // dgvDersler
            // 
            dgvDersler.AllowUserToAddRows = false;
            dgvDersler.AllowUserToDeleteRows = false;
            dgvDersler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDersler.BackgroundColor = SystemColors.Window;
            dgvDersler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDersler.Location = new Point(355, 12);
            dgvDersler.MultiSelect = false;
            dgvDersler.Name = "dgvDersler";
            dgvDersler.ReadOnly = true;
            dgvDersler.RowHeadersVisible = false;
            dgvDersler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDersler.Size = new Size(393, 360);
            dgvDersler.TabIndex = 3;
            dgvDersler.CellClick += dgvDersler_CellClick;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 385);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(84, 15);
            lblDurum.TabIndex = 4;
            lblDurum.Text = "Durum: hazır";
            // 
            // DerslerEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 415);
            Controls.Add(lblDurum);
            Controls.Add(dgvDersler);
            Controls.Add(btnKapat);
            Controls.Add(grpIslemler);
            Controls.Add(grpBilgi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "DerslerEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dersler";
            Load += DerslerEkrani_Load;
            grpBilgi.ResumeLayout(false);
            grpBilgi.PerformLayout();
            grpIslemler.ResumeLayout(false);
            grpIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDersler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpBilgi;
        private Label lblDersAdi;
        private TextBox txtDersAdi;
        private Label lblKredi;
        private TextBox txtKredi;
        private GroupBox grpIslemler;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnKapat;
        private DataGridView dgvDersler;
        private Label lblDurum;
    }
}
