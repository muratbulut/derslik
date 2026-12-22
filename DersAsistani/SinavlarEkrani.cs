// Sınavlar Ekranı
// Derslerin sınav tarihleri ve hedef notları tutulur.
// Sınav türü RadioButton ile (Vize / Final), tarih DateTimePicker ile seçilir.
// Veriler "Sinavlar" tablosunda tutulur.
using System.Data;
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public partial class SinavlarEkrani : Form
    {
        // Tablodan seçilen sınavın Id'si. Seçim yoksa -1.
        private int secilenId = -1;

        public SinavlarEkrani()
        {
            InitializeComponent();
        }

        // Form açılınca dersleri doldurur ve sınavları listeler
        private void SinavlarEkrani_Load(object sender, EventArgs e)
        {
            rdbVize.Checked = true;
            DersleriDoldur();
            ListeyiYenile();
        }

        // Dersleri ComboBox'a doldurur
        private void DersleriDoldur()
        {
            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT Id, DersAdi FROM Dersler";

                var tablo = new DataTable();
                using var reader = cmd.ExecuteReader();
                tablo.Load(reader);

                cmbDers.DataSource = tablo;
                cmbDers.DisplayMember = "DersAdi";
                cmbDers.ValueMember = "Id";
                cmbDers.SelectedIndex = -1;
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // READ: sınavları ders adıyla birlikte, tarihe göre sıralı listeler
        private void ListeyiYenile()
        {
            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "SELECT Sinavlar.Id, Sinavlar.DersId, Dersler.DersAdi, Sinavlar.SinavTuru, Sinavlar.Tarih, Sinavlar.HedefNot " +
                    "FROM Sinavlar INNER JOIN Dersler ON Sinavlar.DersId = Dersler.Id " +
                    "ORDER BY Sinavlar.Tarih";

                var tablo = new DataTable();
                using var reader = cmd.ExecuteReader();
                tablo.Load(reader);

                dgvSinavlar.DataSource = tablo;
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // Seçili RadioButton'a göre sınav türünü döndürür
        private string SinavTuruGetir()
        {
            if (rdbFinal.Checked)
                return "Final";
            else
                return "Vize";
        }

        // CREATE: yeni sınav ekler
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!SinavKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ($dersId, $tur, $tarih, $hedef)";
                cmd.Parameters.AddWithValue("$dersId", cmbDers.SelectedValue);
                cmd.Parameters.AddWithValue("$tur", SinavTuruGetir());
                cmd.Parameters.AddWithValue("$tarih", dtpTarih.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$hedef", int.Parse(txtHedefNot.Text));
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: sınav eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // UPDATE: seçilen sınavı günceller
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir sınav seçin.");
                return;
            }

            if (!SinavKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Sinavlar SET DersId = $dersId, SinavTuru = $tur, Tarih = $tarih, HedefNot = $hedef WHERE Id = $id";
                cmd.Parameters.AddWithValue("$dersId", cmbDers.SelectedValue);
                cmd.Parameters.AddWithValue("$tur", SinavTuruGetir());
                cmd.Parameters.AddWithValue("$tarih", dtpTarih.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("$hedef", int.Parse(txtHedefNot.Text));
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: sınav güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // DELETE: seçilen sınavı siler
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir sınav seçin.");
                return;
            }

            if (MessageBox.Show("Sınav silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Sinavlar WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: sınav silindi";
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
        private void dgvSinavlar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvSinavlar.CurrentRow;
            secilenId = Convert.ToInt32(satir.Cells["Id"].Value);
            cmbDers.SelectedValue = satir.Cells["DersId"].Value;
            dtpTarih.Value = DateTime.Parse(satir.Cells["Tarih"].Value.ToString());
            txtHedefNot.Text = satir.Cells["HedefNot"].Value.ToString();

            if (satir.Cells["SinavTuru"].Value.ToString() == "Final")
                rdbFinal.Checked = true;
            else
                rdbVize.Checked = true;
        }

        // Girilen bilgileri kontrol eder
        private bool SinavKontrol()
        {
            if (cmbDers.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ders seçin.");
                cmbDers.Focus();
                return false;
            }

            if (!int.TryParse(txtHedefNot.Text, out int hedef))
            {
                MessageBox.Show("Hedef not sayı olmalı. Örnek: 80");
                txtHedefNot.Focus();
                return false;
            }

            if (hedef < 0 || hedef > 100)
            {
                MessageBox.Show("Hedef not 0 ile 100 arasında olmalı.");
                txtHedefNot.Focus();
                return false;
            }

            return true;
        }

        // Kutuları temizler
        private void FormuTemizle()
        {
            secilenId = -1;
            cmbDers.SelectedIndex = -1;
            dtpTarih.Value = DateTime.Today;
            txtHedefNot.Clear();
            rdbVize.Checked = true;
        }
    }
}
