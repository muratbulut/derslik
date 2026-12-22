// Dersler Ekranı
// Ders ekleme, güncelleme, silme ve listeleme (CRUD) işlemleri yapılır.
// Veriler "Dersler" tablosunda tutulur.
using System.Data;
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

        // READ: dersleri veritabanından okuyup tabloya doldurur
        private void ListeyiYenile()
        {
            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, DersAdi, Kredi FROM Dersler";

                var tablo = new DataTable();
                using var reader = cmd.ExecuteReader();
                tablo.Load(reader);   // satırlar DataTable'a kopyalanır

                dgvDersler.DataSource = tablo;
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // CREATE: yeni ders ekler
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!DersKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Dersler (DersAdi, Kredi) VALUES ($ad, $kredi)";
                cmd.Parameters.AddWithValue("$ad", txtDersAdi.Text.Trim());
                cmd.Parameters.AddWithValue("$kredi", int.Parse(txtKredi.Text));
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: ders eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // UPDATE: seçilen dersi günceller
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
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Dersler SET DersAdi = $ad, Kredi = $kredi WHERE Id = $id";
                cmd.Parameters.AddWithValue("$ad", txtDersAdi.Text.Trim());
                cmd.Parameters.AddWithValue("$kredi", int.Parse(txtKredi.Text));
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: ders güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // DELETE: seçilen dersi siler. Derse ait konu ve sınavlar da silinir (ON DELETE CASCADE).
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir ders seçin.");
                return;
            }

            // Silmeden önce soruyoruz
            if (MessageBox.Show("Ders ve derse ait konu/sınavlar silinsin mi?",
                "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Dersler WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: ders silindi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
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

            DataGridViewRow satir = dgvDersler.CurrentRow;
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
