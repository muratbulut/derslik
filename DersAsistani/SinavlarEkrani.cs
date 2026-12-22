// Sınavlar Ekranı
// Derslerin sınav tarihleri ve hedef notları tutulur.
// Sınav türü RadioButton ile (Vize / Final), tarih DateTimePicker ile seçilir.
// Veriler "Sinavlar" tablosunda tutulur.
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
            try
            {
                Veritabani.DersleriComboBoxaDoldur(cmbDers);
            }
            catch (Exception hata)
            {
                MessageBox.Show("Dersler yüklenemedi: " + hata.Message);
            }

            rdbVize.Checked = true;
            ListeyiYenile();
        }

        // Sınavları ders adıyla birlikte, tarihe göre sıralı listeler
        private void ListeyiYenile()
        {
            try
            {
                dgvSinavlar.DataSource = Veritabani.TabloGetir(
                    @"SELECT Sinavlar.Id, Sinavlar.DersId, Dersler.DersAdi, Sinavlar.SinavTuru, Sinavlar.Tarih, Sinavlar.HedefNot
                      FROM Sinavlar INNER JOIN Dersler ON Sinavlar.DersId = Dersler.Id
                      ORDER BY Sinavlar.Tarih");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sınavlar listelenemedi: " + hata.Message);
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

        // Yeni sınav ekler (CREATE)
        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!SinavKontrol()) return;

            try
            {
                Veritabani.KomutCalistir("INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES (@dersId, @tur, @tarih, @hedef)",
                    new SqliteParameter("@dersId", cmbDers.SelectedValue),
                    new SqliteParameter("@tur", SinavTuruGetir()),
                    new SqliteParameter("@tarih", dtpTarih.Value.ToString("yyyy-MM-dd")),
                    new SqliteParameter("@hedef", txtHedefNot.Text));

                lblDurum.Text = "Durum: sınav eklendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sınav eklenemedi: " + hata.Message);
            }
        }

        // Seçilen sınavı günceller (UPDATE)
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
                Veritabani.KomutCalistir("UPDATE Sinavlar SET DersId = @dersId, SinavTuru = @tur, Tarih = @tarih, HedefNot = @hedef WHERE Id = @id",
                    new SqliteParameter("@dersId", cmbDers.SelectedValue),
                    new SqliteParameter("@tur", SinavTuruGetir()),
                    new SqliteParameter("@tarih", dtpTarih.Value.ToString("yyyy-MM-dd")),
                    new SqliteParameter("@hedef", txtHedefNot.Text),
                    new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: sınav güncellendi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sınav güncellenemedi: " + hata.Message);
            }
        }

        // Seçilen sınavı siler (DELETE)
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == -1)
            {
                MessageBox.Show("Lütfen tablodan bir sınav seçin.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM Sinavlar WHERE Id = @id", new SqliteParameter("@id", secilenId));

                lblDurum.Text = "Durum: sınav silindi";
                FormuTemizle();
                ListeyiYenile();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Sınav silinemedi: " + hata.Message);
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

            DataGridViewRow satir = dgvSinavlar.Rows[e.RowIndex];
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
