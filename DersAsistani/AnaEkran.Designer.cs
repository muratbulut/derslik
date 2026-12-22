// Ana ekranın tasarım dosyası
// Bu dosyayı Visual Studio tasarımcısı (Designer) kullanır. Ekrandaki kontroller burada tanımlanır.
namespace DersAsistani
{
    partial class AnaEkran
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
            msAnaMenu = new MenuStrip();
            lblHosgeldin = new Label();
            grpModuller = new GroupBox();
            btnDersler = new Button();
            btnKonular = new Button();
            btnSinavlar = new Button();
            btnRaporlar = new Button();
            mnuDosya = new ToolStripMenuItem();
            mnuCikis = new ToolStripMenuItem();
            msAnaMenu.SuspendLayout();
            grpModuller.SuspendLayout();
            SuspendLayout();
            // 
            // msAnaMenu
            // 
            msAnaMenu.Items.AddRange(new ToolStripItem[] { mnuDosya });
            msAnaMenu.Location = new Point(0, 0);
            msAnaMenu.Name = "msAnaMenu";
            msAnaMenu.Size = new Size(400, 24);
            // 
            // lblHosgeldin
            // 
            lblHosgeldin.AutoSize = true;
            lblHosgeldin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblHosgeldin.Location = new Point(20, 38);
            lblHosgeldin.Name = "lblHosgeldin";
            lblHosgeldin.Size = new Size(70, 15);
            lblHosgeldin.TabIndex = 0;
            lblHosgeldin.Text = "Hoş geldin";
            // 
            // grpModuller
            // 
            grpModuller.Controls.Add(btnDersler);
            grpModuller.Controls.Add(btnKonular);
            grpModuller.Controls.Add(btnSinavlar);
            grpModuller.Controls.Add(btnRaporlar);
            grpModuller.Location = new Point(20, 70);
            grpModuller.Name = "grpModuller";
            grpModuller.Size = new Size(360, 165);
            grpModuller.TabIndex = 1;
            grpModuller.TabStop = false;
            grpModuller.Text = "Modüller";
            // 
            // btnDersler
            // 
            btnDersler.Location = new Point(20, 30);
            btnDersler.Name = "btnDersler";
            btnDersler.Size = new Size(150, 50);
            btnDersler.TabIndex = 0;
            btnDersler.Text = "Dersler";
            btnDersler.UseVisualStyleBackColor = true;
            btnDersler.Click += btnDersler_Click;
            // 
            // btnKonular
            // 
            btnKonular.Location = new Point(190, 30);
            btnKonular.Name = "btnKonular";
            btnKonular.Size = new Size(150, 50);
            btnKonular.TabIndex = 1;
            btnKonular.Text = "Konular";
            btnKonular.UseVisualStyleBackColor = true;
            btnKonular.Click += btnKonular_Click;
            // 
            // btnSinavlar
            // 
            btnSinavlar.Location = new Point(20, 95);
            btnSinavlar.Name = "btnSinavlar";
            btnSinavlar.Size = new Size(150, 50);
            btnSinavlar.TabIndex = 2;
            btnSinavlar.Text = "Sınavlar";
            btnSinavlar.UseVisualStyleBackColor = true;
            btnSinavlar.Click += btnSinavlar_Click;
            // 
            // btnRaporlar
            // 
            btnRaporlar.Location = new Point(190, 95);
            btnRaporlar.Name = "btnRaporlar";
            btnRaporlar.Size = new Size(150, 50);
            btnRaporlar.TabIndex = 3;
            btnRaporlar.Text = "Raporlar";
            btnRaporlar.UseVisualStyleBackColor = true;
            btnRaporlar.Click += btnRaporlar_Click;
            // 
            // mnuDosya
            // 
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Size = new Size(180, 22);
            mnuDosya.Text = "Dosya";
            // 
            // mnuCikis
            // 
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Size = new Size(180, 22);
            mnuCikis.Text = "Çıkış";
            mnuCikis.Click += mnuCikis_Click;
            // 
            // AnaEkran
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 260);
            Controls.Add(grpModuller);
            Controls.Add(lblHosgeldin);
            Controls.Add(msAnaMenu);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = msAnaMenu;
            MaximizeBox = false;
            Name = "AnaEkran";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Ders Asistanı - Ana Ekran";
            msAnaMenu.ResumeLayout(false);
            msAnaMenu.PerformLayout();
            grpModuller.ResumeLayout(false);
            grpModuller.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip msAnaMenu;
        private Label lblHosgeldin;
        private GroupBox grpModuller;
        private Button btnDersler;
        private Button btnKonular;
        private Button btnSinavlar;
        private Button btnRaporlar;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuCikis;
    }
}
