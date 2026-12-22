// Dersler Ekranı
// Ders ekleme, güncelleme, silme ve listeleme (CRUD) işlemleri yapılır.
// Veriler "Dersler" tablosunda tutulur.
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public partial class DerslerEkrani : Form
    {
        // Tablodan seçilen dersin Id'si. Seçim yoksa -1.
        private int secilenId = -1;

        public DerslerEkrani()
        {
            InitializeComponent();
        }

        // Form açılınca dersleri listeler
        private void DerslerEkrani_Load(object sender, EventArgs e)
        {
            ListeyiYenile();
        }

        // Dersleri veritabanından okuyup tabloya doldurur (READ)
        private void ListeyiYenile()
        {
            try
            {
                dgvDersler.DataSource = Veritabani.TabloGetir("SELECT Id, DersAdi, Kredi FROM Dersler");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Dersler listelenemedi: " + hata.Message);
            }
        }

        // Yeni ders ekler (CREATE)
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!DersKontrol()) return;

            try
            {
                Veritabani.KomutCalistir("INSERT INTO Dersler (DersAdi, Kredi) VALUES (@ad, @kredi)",
                    new SqliteParameter("@ad", txtDersAdi.Text),
                    new SqliteParameter("@kredi", txtKredi.Text));

                lblDurum.Text = "Durum: " + txtDersAdi.Text + " eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ders eklenemedi: " + hata.Message);
            }
        }

        // Seçilen dersi günceller (UPDATE)
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir ders seçin.");
                return;
            }

            if (!DersKontrol()) return;

            try
            {
                Veritabani.KomutCalistir("UPDATE Dersler SET DersAdi = @ad, Kredi = @kredi WHERE Id = @id",
                    new SqliteParameter("@ad", txtDersAdi.Text),
                    new SqliteParameter("@kredi", txtKredi.Text),
                    new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: ders güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ders güncellenemedi: " + hata.Message);
            }
        }

        // Seçilen dersi siler (DELETE). Derse ait konu ve sınavlar da silinir (ON DELETE CASCADE).
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir ders seçin.");
                return;
            }

            DialogResult cevap = MessageBox.Show("Ders ve derse ait konu/sınavlar silinsin mi?", "Onay", MessageBoxButtons.YesNo);
            if (cevap != DialogResult.Yes) return;

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Dersler WHERE Id = @id", new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: ders silindi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Ders silinemedi: " + hata.Message);
            }
        }

        // Temizle butonu
        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        // Kapat butonu
        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Tabloda bir satıra tıklanınca bilgileri kutulara yazar
        private void dgvDersler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // başlığa tıklandıysa bir şey yapma

            DataGridViewRow satir = dgvDersler.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["Id"].Value);
            txtDersAdi.Text = satir.Cells["DersAdi"].Value.ToString();
            txtKredi.Text = satir.Cells["Kredi"].Value.ToString();
        }

        // Girilen bilgileri kontrol eder. Hata varsa false döner.
        private bool DersKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtDersAdi.Text))
            {
                MessageBox.Show("Lütfen ders adını girin.");
                txtDersAdi.Focus();
                return false;
            }

            if (!int.TryParse(txtKredi.Text, out int kredi))
            {
                MessageBox.Show("Kredi sayı olmalı. Örnek: 3");
                txtKredi.Focus();
                return false;
            }

            if (kredi < 1 || kredi > 10)
            {
                MessageBox.Show("Kredi 1 ile 10 arasında olmalı.");
                txtKredi.Focus();
                return false;
            }

            return true;
        }

        // Kutuları temizler
        private void FormuTemizle()
        {
            secilenId = -1;
            txtDersAdi.Clear();
            txtKredi.Clear();
            txtDersAdi.Focus();
        }
    }
}
