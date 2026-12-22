// Giriş Ekranı
// Kullanıcı adı ve şifre veritabanındaki Kullanicilar tablosundan kontrol edilir.
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public partial class GirisEkrani : Form
    {
        public GirisEkrani()
        {
            InitializeComponent();
        }

        // Giriş Yap butonuna basılınca çalışır
        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (!GirisKontrol()) return;

            try
            {
                using var conn = Veritabani.BaglantiGetir();
                conn.Open();
                var cmd = conn.CreateCommand();

                // Parametreli sorgu ($ad, $sifre) kullanıyoruz, SQL Injection'a karşı güvenli
                cmd.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = $ad AND Sifre = $sifre";
                cmd.Parameters.AddWithValue("$ad", txtKullaniciAdi.Text);
                cmd.Parameters.AddWithValue("$sifre", txtSifre.Text);

                // ExecuteScalar tek bir değer döndürür (burada eşleşen kullanıcı sayısı)
                long sayi = (long)cmd.ExecuteScalar();

                if (sayi > 0)
                {
                    // Giriş başarılı, ana ekranı aç
                    AnaEkran anaEkran = new AnaEkran(txtKullaniciAdi.Text);
                    this.Hide();
                    anaEkran.ShowDialog();
                    this.Close();
                }
                else
                {
                    lblDurum.Text = "Durum: kullanıcı adı veya şifre yanlış";
                    txtSifre.Clear();
                    txtSifre.Focus();
                }
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
            }
        }

        // Çıkış butonu programı kapatır
        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Kutular boş mu diye kontrol eder. Sorun yoksa true döner.
        private bool GirisKontrol()
        {
            if (string.IsNullOrWhiteSpace(txtKullaniciAdi.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adını girin.");
                txtKullaniciAdi.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen şifreyi girin.");
                txtSifre.Focus();
                return false;
            }

            return true;
        }
    }
}
