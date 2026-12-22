// Ana Ekran
// Giriş yapıldıktan sonra açılır. Diğer ekranlara buradaki butonlarla gidilir.
namespace DersAsistani
{
    public partial class AnaEkran : Form
    {
        // Giriş ekranından gelen kullanıcı adını alıyoruz
        public AnaEkran(string kullaniciAdi)
        {
            InitializeComponent();
            lblHosgeldin.Text = "Hoş geldin, " + kullaniciAdi;
        }

        // Dersler ekranını açar
        private void btnDersler_Click(object sender, EventArgs e)
        {
            DerslerEkrani ekran = new DerslerEkrani();
            ekran.ShowDialog();
        }

        // Konular ekranını açar
        private void btnKonular_Click(object sender, EventArgs e)
        {
            KonularEkrani ekran = new KonularEkrani();
            ekran.ShowDialog();
        }

        // Sınavlar ekranını açar
        private void btnSinavlar_Click(object sender, EventArgs e)
        {
            SinavlarEkrani ekran = new SinavlarEkrani();
            ekran.ShowDialog();
        }

        // Raporlar ekranını açar
        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            RaporlarEkrani ekran = new RaporlarEkrani();
            ekran.ShowDialog();
        }

        // Menüdeki Çıkış programı kapatır
        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
