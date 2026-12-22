// Giriş Ekranı
// Kullanıcı adı ve şifre veritabanındaki Kullanicilar tablosundan kontrol edilir.
using System.Data;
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
                // Parametreli sorgu (@ad, @sifre) kullanıyoruz, SQL Injection'a karşı güvenli
                DataTable sonuc = Veritabani.TabloGetir(
                    "SELECT Id FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre",
                    new SqliteParameter("@ad", txtKullaniciAdi.Text),
                    new SqliteParameter("@sifre", txtSifre.Text));

                if (sonuc.Rows.Count > 0)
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
            catch (Exception hata)
            {
                MessageBox.Show("Giriş sırasında hata oluştu: " + hata.Message);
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
