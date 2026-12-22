// Raporlar Ekranı
// Her ders için konu sayısı, biten konu sayısı ve sınav sayısı gösterilir.
// Tablo Excel'de açılabilen CSV dosyası olarak kaydedilebilir.
using System.Data;
using System.Text;
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public partial class RaporlarEkrani : Form
    {
        public RaporlarEkrani()
        {
            InitializeComponent();
        }

        // Form açılınca raporu yükler
        // Alt sorgular (subquery) ile diğer tablolardan sayıları alıyoruz (COUNT)
        private void RaporlarEkrani_Load(object sender, EventArgs e)
        {
            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText =
                    @"SELECT DersAdi,
                             (SELECT COUNT(*) FROM Konular WHERE Konular.DersId = Dersler.Id) AS KonuSayisi,
                             (SELECT COUNT(*) FROM Konular WHERE Konular.DersId = Dersler.Id AND Tamamlandi = 1) AS BitenKonu,
                             (SELECT COUNT(*) FROM Sinavlar WHERE Sinavlar.DersId = Dersler.Id) AS SinavSayisi
                      FROM Dersler";

                var tablo = new DataTable();
                using var reader = cmd.ExecuteReader();
                tablo.Load(reader);

                dgvRapor.DataSource = tablo;
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // Tabloyu CSV dosyasına kaydeder. CSV dosyası Excel ile açılabilir.
        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "CSV Dosyası (*.csv)|*.csv";
            kaydet.FileName = "rapor.csv";
            kaydet.OverwritePrompt = true;   // dosya varsa "değiştirilsin mi?" diye sorar

            if (kaydet.ShowDialog() != DialogResult.OK) return;

            try
            {
                StringBuilder metin = new StringBuilder();
                metin.AppendLine("Ders;Konu Sayısı;Biten Konu;Sınav Sayısı");

                // Her satırı aralarına ; koyarak yazıyoruz
                foreach (DataGridViewRow satir in dgvRapor.Rows)
                {
                    metin.AppendLine(satir.Cells[0].Value + ";" + satir.Cells[1].Value + ";" + satir.Cells[2].Value + ";" + satir.Cells[3].Value);
                }

                // UTF8 ile kaydediyoruz ki Türkçe karakterler bozulmasın
                File.WriteAllText(kaydet.FileName, metin.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor kaydedildi.");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Dosya kaydedilemedi: " + hata.Message);
            }
        }

        // Kapat butonu
        private void btnKapat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
