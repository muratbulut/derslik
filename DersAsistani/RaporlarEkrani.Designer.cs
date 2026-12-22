// Raporlar ekranının tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class RaporlarEkrani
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
            dgvRapor = new DataGridView();
            btnExcelAktar = new Button();
            btnKapat = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRapor).BeginInit();
            SuspendLayout();
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslik.Location = new Point(12, 12);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(119, 15);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Ders bazında özet";
            // 
            // dgvRapor
            // 
            dgvRapor.AllowUserToAddRows = false;
            dgvRapor.AllowUserToDeleteRows = false;
            dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRapor.BackgroundColor = SystemColors.Window;
            dgvRapor.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRapor.Location = new Point(12, 40);
            dgvRapor.MultiSelect = false;
            dgvRapor.Name = "dgvRapor";
            dgvRapor.ReadOnly = true;
            dgvRapor.RowHeadersVisible = false;
            dgvRapor.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRapor.Size = new Size(576, 230);
            dgvRapor.TabIndex = 1;
            // 
            // btnExcelAktar
            // 
            btnExcelAktar.Location = new Point(12, 282);
            btnExcelAktar.Name = "btnExcelAktar";
            btnExcelAktar.Size = new Size(180, 35);
            btnExcelAktar.TabIndex = 2;
            btnExcelAktar.Text = "Excel'e Aktar";
            btnExcelAktar.UseVisualStyleBackColor = true;
            btnExcelAktar.Click += btnExcelAktar_Click;
            // 
            // btnKapat
            // 
            btnKapat.Location = new Point(468, 282);
            btnKapat.Name = "btnKapat";
            btnKapat.Size = new Size(120, 35);
            btnKapat.TabIndex = 3;
            btnKapat.Text = "Kapat";
            btnKapat.UseVisualStyleBackColor = true;
            btnKapat.Click += btnKapat_Click;
            // 
            // RaporlarEkrani
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 330);
            Controls.Add(btnKapat);
            Controls.Add(btnExcelAktar);
            Controls.Add(dgvRapor);
            Controls.Add(lblBaslik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "RaporlarEkrani";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Raporlar";
            Load += RaporlarEkrani_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRapor).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBaslik;
        private DataGridView dgvRapor;
        private Button btnExcelAktar;
        private Button btnKapat;
    }
}
