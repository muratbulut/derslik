// Program başlangıç dosyası
// Program çalışınca önce veritabanı tabloları hazırlanır, sonra giriş ekranı açılır.
namespace DersAsistani
{
    internal static class Program
    {
        // Programın başladığı yer (Main metodu)
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                // Tablolar yoksa oluşturulur, ilk açılışta örnek veriler eklenir
                Veritabani.TablolariOlustur();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Veritabanı hazırlanırken hata oluştu: " + hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new GirisEkrani());
        }
    }
}
