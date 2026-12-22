// Konular Ekranı
// Derslere konu eklenir, konu bitince "tamamlandı" işaretlenir.
// Veriler "Konular" tablosunda tutulur. Konular tablosu DersId ile Dersler tablosuna bağlıdır.
using System.Data;
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public partial class KonularEkrani : Form
    {
        // Tablodan seçilen konunun Id'si. Seçim yoksa -1.
        private int secilenId = -1;

        public KonularEkrani()
        {
            InitializeComponent();
        }

        // Form açılınca dersleri ComboBox'a doldurur ve konuları listeler
        private void KonularEkrani_Load(object sender, EventArgs e)
        {
            DersleriDoldur();
            ListeyiYenile();
        }

        // Dersleri ComboBox'a doldurur
        // DisplayMember -> ekranda görünen (ders adı), ValueMember -> arkada tutulan (Id)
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

        // READ: konuları ders adıyla birlikte listeler (INNER JOIN ile iki tablo birleşiyor)
        private void ListeyiYenile()
        {
            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText =
                    "SELECT Konular.Id, Konular.DersId, Dersler.DersAdi, Konular.KonuAdi, Konular.Tamamlandi " +
                    "FROM Konular INNER JOIN Dersler ON Konular.DersId = Dersler.Id";

                var tablo = new DataTable();
                using var reader = cmd.ExecuteReader();
                tablo.Load(reader);

                dgvKonular.DataSource = tablo;
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // CREATE: yeni konu ekler
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!KonuKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ($dersId, $ad, $tamam)";
                cmd.Parameters.AddWithValue("$dersId", cmbDers.SelectedValue);
                cmd.Parameters.AddWithValue("$ad", txtKonuAdi.Text.Trim());
                cmd.Parameters.AddWithValue("$tamam", chkTamamlandi.Checked ? 1 : 0);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: konu eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // UPDATE: seçilen konuyu günceller
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir konu seçin.");
                return;
            }

            if (!KonuKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "UPDATE Konular SET DersId = $dersId, KonuAdi = $ad, Tamamlandi = $tamam WHERE Id = $id";
                cmd.Parameters.AddWithValue("$dersId", cmbDers.SelectedValue);
                cmd.Parameters.AddWithValue("$ad", txtKonuAdi.Text.Trim());
                cmd.Parameters.AddWithValue("$tamam", chkTamamlandi.Checked ? 1 : 0);
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: konu güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // DELETE: seçilen konuyu siler
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir konu seçin.");
                return;
            }

            if (MessageBox.Show("Konu silinsin mi?", "Onay", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = "DELETE FROM Konular WHERE Id = $id";
                cmd.Parameters.AddWithValue("$id", secilenId);
                cmd.ExecuteNonQuery();

                lblDurum.Text = "Durum: konu silindi";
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
        private void dgvKonular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow satir = dgvKonular.CurrentRow;
            secilenId = Convert.ToInt32(satir.Cells["Id"].Value);
            cmbDers.SelectedValue = satir.Cells["DersId"].Value;
            txtKonuAdi.Text = satir.Cells["KonuAdi"].Value.ToString();
            chkTamamlandi.Checked = Convert.ToInt32(satir.Cells["Tamamlandi"].Value) == 1;
        }

        // Girilen bilgileri kontrol eder
        private bool KonuKontrol()
        {
            if (cmbDers.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen ders seçin.");
                cmbDers.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtKonuAdi.Text))
            {
                MessageBox.Show("Lütfen konu adını girin.");
                txtKonuAdi.Focus();
                return false;
            }

            return true;
        }

        // Kutuları temizler
        private void FormuTemizle()
        {
            secilenId = -1;
            cmbDers.SelectedIndex = -1;
            txtKonuAdi.Clear();
            chkTamamlandi.Checked = false;
        }
    }
}
