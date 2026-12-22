// Konular ekranının tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class KonularEkrani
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
            lblDers = new Label();
            cmbDers = new ComboBox();
            lblKonuAdi = new Label();
            txtKonuAdi = new TextBox();
            chkTamamlandi = new CheckBox();
            grpIslemler = new GroupBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnKapat = new Button();
            dgvKonular = new DataGridView();
            lblDurum = new Label();
            grpBilgi.SuspendLayout();
            grpIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKonular).BeginInit();
            SuspendLayout();
            // 
            // grpBilgi
            // 
            grpBilgi.Controls.Add(lblDers);
            grpBilgi.Controls.Add(cmbDers);
            grpBilgi.Controls.Add(lblKonuAdi);
            grpBilgi.Controls.Add(txtKonuAdi);
            grpBilgi.Controls.Add(chkTamamlandi);
            grpBilgi.Location = new Point(12, 12);
            grpBilgi.Name = "grpBilgi";
            grpBilgi.Size = new Size(330, 150);
            grpBilgi.TabIndex = 0;
            grpBilgi.TabStop = false;
            grpBilgi.Text = "Konu Bilgileri";
            // 
            // lblDers
            // 
            lblDers.AutoSize = true;
            lblDers.Location = new Point(15, 33);
            lblDers.Name = "lblDers";
            lblDers.Size = new Size(35, 15);
            lblDers.TabIndex = 0;
            lblDers.Text = "Ders:";
            // 
            // cmbDers
            // 
            cmbDers.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDers.FormattingEnabled = true;
            cmbDers.Location = new Point(115, 30);
            cmbDers.Name = "cmbDers";
            cmbDers.Size = new Size(200, 23);
            cmbDers.TabIndex = 1;
            // 
            // lblKonuAdi
            // 
            lblKonuAdi.AutoSize = true;
            lblKonuAdi.Location = new Point(15, 73);
            lblKonuAdi.Name = "lblKonuAdi";
            lblKonuAdi.Size = new Size(63, 15);
            lblKonuAdi.TabIndex = 2;
            lblKonuAdi.Text = "Konu Adı:";
            // 
            // txtKonuAdi
            // 
            txtKonuAdi.Location = new Point(115, 70);
            txtKonuAdi.Name = "txtKonuAdi";
            txtKonuAdi.Size = new Size(200, 23);
            txtKonuAdi.TabIndex = 3;
            // 
            // chkTamamlandi
            // 
            chkTamamlandi.AutoSize = true;
            chkTamamlandi.Location = new Point(115, 110);
            chkTamamlandi.Name = "chkTamamlandi";
            chkTamamlandi.Size = new Size(140, 19);
            chkTamamlandi.TabIndex = 4;
            chkTamamlandi.Text = "Bu konu tamamlandı";
            chkTamamlandi.UseVisualStyleBackColor = true;
            // 
            // grpIslemler
            // 
            grpIslemler.Controls.Add(btnEkle);
            grpIslemler.Controls.Add(btnGuncelle);
            grpIslemler.Controls.Add(btnSil);
            grpIslemler.Controls.Add(btnTemizle);
            grpIslemler.Location = new Point(12, 170);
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
            btnKapat.Location = new Point(12, 290);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(330, 32);
            btnKapat.TabIndex = 2;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // dgvKonular
            // 
            dgvKonular.AllowUserToAddRows = false;
            dgvKonular.AllowUserToDeleteRows = false;
            dgvKonular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKonular.BackgroundColor = SystemColors.Window;
            dgvKonular.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKonular.Location = new Point(355, 12);
            dgvKonular.MultiSelect = false;
            dgvKonular.Name = "dgvKonular";
            dgvKonular.ReadOnly = true;
            dgvKonular.RowHeadersVisible = false;
            dgvKonular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKonular.Size = new Size(393, 360);
            dgvKonular.TabIndex = 3;
            dgvKonular.CellClick += dgvKonular_CellClick;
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
            // KonularEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 415);
            Controls.Add(lblDurum);
            Controls.Add(dgvKonular);
            Controls.Add(btnKapat);
            Controls.Add(grpIslemler);
            Controls.Add(grpBilgi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "KonularEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Konular";
            Load += KonularEkrani_Load;
            grpBilgi.ResumeLayout(false);
            grpBilgi.PerformLayout();
            grpIslemler.ResumeLayout(false);
            grpIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKonular).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpBilgi;
        private Label lblDers;
        private ComboBox cmbDers;
        private Label lblKonuAdi;
        private TextBox txtKonuAdi;
        private CheckBox chkTamamlandi;
        private GroupBox grpIslemler;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnKapat;
        private DataGridView dgvKonular;
        private Label lblDurum;
    }
}
