// Raporlar Ekranı
// Her ders için konu sayısı, biten konu sayısı ve sınav sayısı gösterilir.
// Tablo Excel'de açılabilen CSV dosyası olarak kaydedilebilir.
using System.Text;

namespace DersAsistani
{
    public partial class RaporlarEkrani : Form
    {
        public RaporlarEkrani()
        {
            InitializeComponent();
        }

        // Form açılınca raporu yükler
        // Alt sorgular (subquery) ile diğer tablolardan sayıları alıyoruz
        private void RaporlarEkrani_Load(object sender, EventArgs e)
        {
            try
            {
                dgvRapor.DataSource = Veritabani.TabloGetir(
                    @"SELECT DersAdi,
                             (SELECT COUNT(*) FROM Konular WHERE Konular.DersId = Dersler.Id) AS KonuSayisi,
                             (SELECT COUNT(*) FROM Konular WHERE Konular.DersId = Dersler.Id AND Tamamlandi = 1) AS BitenKonu,
                             (SELECT COUNT(*) FROM Sinavlar WHERE Sinavlar.DersId = Dersler.Id) AS SinavSayisi
                      FROM Dersler");
            }
            catch (Exception hata)
            {
                MessageBox.Show("Rapor yüklenemedi: " + hata.Message);
            }
        }

        // Tabloyu CSV dosyasına kaydeder. CSV dosyası Excel ile açılabilir.
        private void btnExcelAktar_Click(object sender, EventArgs e)
        {
            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = "CSV Dosyası (*.csv)|*.csv";
            kaydet.FileName = "rapor.csv";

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
