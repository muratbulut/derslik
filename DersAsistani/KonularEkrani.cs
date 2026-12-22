// Konular Ekranı
// Derslere konu eklenir, konu bitince "tamamlandı" işaretlenir.
// Veriler "Konular" tablosunda tutulur. Konular tablosu DersId ile Dersler tablosuna bağlıdır.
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
            try
            {
                Veritabani.DersleriComboBoxaDoldur(cmbDers);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Dersler yüklenemedi: " + hata.Message);
            }

            ListeyiYenile();
        }

        // Konuları ders adıyla birlikte listeler (INNER JOIN ile iki tablo birleşiyor)
        private void ListeyiYenile()
        {
            try
            {
                dgvKonular.DataSource = Veritabani.TabloGetir(
                    @"SELECT Konular.Id, Konular.DersId, Dersler.DersAdi, Konular.KonuAdi, Konular.Tamamlandi
                      FROM Konular INNER JOIN Dersler ON Konular.DersId = Dersler.Id");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Konular listelenemedi: " + hata.Message);
            }
        }

        // Yeni konu ekler (CREATE)
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!KonuKontrol()) return;

            try
            {
                Veritabani.KomutCalistir("INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES (@dersId, @ad, @tamam)",
                    new SqliteParameter("@dersId", cmbDers.SelectedValue),
                    new SqliteParameter("@ad", txtKonuAdi.Text),
                    new SqliteParameter("@tamam", chkTamamlandi.Checked ? 1 : 0));

                lblDurum.Text = "Durum: konu eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Konu eklenemedi: " + hata.Message);
            }
        }

        // Seçilen konuyu günceller (UPDATE)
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
                Veritabani.KomutCalistir("UPDATE Konular SET DersId = @dersId, KonuAdi = @ad, Tamamlandi = @tamam WHERE Id = @id",
                    new SqliteParameter("@dersId", cmbDers.SelectedValue),
                    new SqliteParameter("@ad", txtKonuAdi.Text),
                    new SqliteParameter("@tamam", chkTamamlandi.Checked ? 1 : 0),
                    new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: konu güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Konu güncellenemedi: " + hata.Message);
            }
        }

        // Seçilen konuyu siler (DELETE)
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir konu seçin.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Konular WHERE Id = @id", new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: konu silindi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Konu silinemedi: " + hata.Message);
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

            DataGridViewRow satir = dgvKonular.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["Id"].Value);
            cmbDers.SelectedValue = satir.Cells["DersId"].Value;
            txtKonuAdi.Text = satir.Cells["KonuAdi"].Value.ToString();
            chkTamamlandi.Checked = satir.Cells["Tamamlandi"].Value.ToString() == "1";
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
