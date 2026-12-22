// Sınavlar ekranının tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class SinavlarEkrani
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
            lblTarih = new Label();
            dtpTarih = new DateTimePicker();
            lblHedefNot = new Label();
            txtHedefNot = new TextBox();
            grpSinavTuru = new GroupBox();
            rdbVize = new RadioButton();
            rdbFinal = new RadioButton();
            grpIslemler = new GroupBox();
            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();
            btnTemizle = new Button();
            btnKapat = new Button();
            dgvSinavlar = new DataGridView();
            lblDurum = new Label();
            grpBilgi.SuspendLayout();
            grpSinavTuru.SuspendLayout();
            grpIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinavlar).BeginInit();
            SuspendLayout();
            // 
            // grpBilgi
            // 
            grpBilgi.Controls.Add(lblDers);
            grpBilgi.Controls.Add(cmbDers);
            grpBilgi.Controls.Add(lblTarih);
            grpBilgi.Controls.Add(dtpTarih);
            grpBilgi.Controls.Add(lblHedefNot);
            grpBilgi.Controls.Add(txtHedefNot);
            grpBilgi.Location = new Point(12, 12);
            grpBilgi.Name = "grpBilgi";
            grpBilgi.Size = new Size(330, 140);
            grpBilgi.TabIndex = 0;
            grpBilgi.TabStop = false;
            grpBilgi.Text = "Sınav Bilgileri";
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
            // lblTarih
            // 
            lblTarih.AutoSize = true;
            lblTarih.Location = new Point(15, 68);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(91, 15);
            lblTarih.TabIndex = 2;
            lblTarih.Text = "Sınav Tarihi:";
            // 
            // dtpTarih
            // 
            dtpTarih.Location = new Point(115, 65);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Size = new Size(200, 23);
            dtpTarih.TabIndex = 3;
            // 
            // lblHedefNot
            // 
            lblHedefNot.AutoSize = true;
            lblHedefNot.Location = new Point(15, 103);
            lblHedefNot.Name = "lblHedefNot";
            lblHedefNot.Size = new Size(70, 15);
            lblHedefNot.TabIndex = 4;
            lblHedefNot.Text = "Hedef Not:";
            // 
            // txtHedefNot
            // 
            txtHedefNot.Location = new Point(115, 100);
            txtHedefNot.Name = "txtHedefNot";
            txtHedefNot.Size = new Size(200, 23);
            txtHedefNot.TabIndex = 5;
            // 
            // grpSinavTuru
            // 
            grpSinavTuru.Controls.Add(rdbVize);
            grpSinavTuru.Controls.Add(rdbFinal);
            grpSinavTuru.Location = new Point(12, 157);
            grpSinavTuru.Name = "grpSinavTuru";
            grpSinavTuru.Size = new Size(330, 55);
            grpSinavTuru.TabIndex = 1;
            grpSinavTuru.TabStop = false;
            grpSinavTuru.Text = "Sınav Türü";
            // 
            // rdbVize
            // 
            rdbVize.AutoSize = true;
            rdbVize.Location = new Point(15, 23);
            rdbVize.Name = "rdbVize";
            rdbVize.Size = new Size(46, 19);
            rdbVize.TabIndex = 0;
            rdbVize.Text = "Vize";
            rdbVize.UseVisualStyleBackColor = true;
            // 
            // rdbFinal
            // 
            rdbFinal.AutoSize = true;
            rdbFinal.Location = new Point(115, 23);
            rdbFinal.Name = "rdbFinal";
            rdbFinal.Size = new Size(50, 19);
            rdbFinal.TabIndex = 1;
            rdbFinal.Text = "Final";
            rdbFinal.UseVisualStyleBackColor = true;
            // 
            // grpIslemler
            // 
            grpIslemler.Controls.Add(btnEkle);
            grpIslemler.Controls.Add(btnGuncelle);
            grpIslemler.Controls.Add(btnSil);
            grpIslemler.Controls.Add(btnTemizle);
            grpIslemler.Location = new Point(12, 217);
            grpIslemler.Name = "grpIslemler";
            grpIslemler.Size = new Size(330, 110);
            grpIslemler.TabIndex = 2;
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
            btnKapat.Location = new Point(12, 337);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(330, 32);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // dgvSinavlar
            // 
            dgvSinavlar.AllowUserToAddRows = false;
            dgvSinavlar.AllowUserToDeleteRows = false;
            dgvSinavlar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSinavlar.BackgroundColor = SystemColors.Window;
            dgvSinavlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinavlar.Location = new Point(355, 12);
            dgvSinavlar.MultiSelect = false;
            dgvSinavlar.Name = "dgvSinavlar";
            dgvSinavlar.ReadOnly = true;
            dgvSinavlar.RowHeadersVisible = false;
            dgvSinavlar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinavlar.Size = new Size(393, 360);
            dgvSinavlar.TabIndex = 4;
            dgvSinavlar.CellClick += dgvSinavlar_CellClick;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Location = new Point(12, 385);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(84, 15);
            lblDurum.TabIndex = 5;
            lblDurum.Text = "Durum: hazır";
            // 
            // SinavlarEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 415);
            Controls.Add(lblDurum);
            Controls.Add(dgvSinavlar);
            Controls.Add(btnKapat);
            Controls.Add(grpIslemler);
            Controls.Add(grpSinavTuru);
            Controls.Add(grpBilgi);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "SinavlarEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sınavlar";
            Load += SinavlarEkrani_Load;
            grpBilgi.ResumeLayout(false);
            grpBilgi.PerformLayout();
            grpSinavTuru.ResumeLayout(false);
            grpSinavTuru.PerformLayout();
            grpIslemler.ResumeLayout(false);
            grpIslemler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSinavlar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpBilgi;
        private Label lblDers;
        private ComboBox cmbDers;
        private Label lblTarih;
        private DateTimePicker dtpTarih;
        private Label lblHedefNot;
        private TextBox txtHedefNot;
        private GroupBox grpSinavTuru;
        private RadioButton rdbVize;
        private RadioButton rdbFinal;
        private GroupBox grpIslemler;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;
        private Button btnTemizle;
        private Button btnKapat;
        private DataGridView dgvSinavlar;
        private Label lblDurum;
    }
}
