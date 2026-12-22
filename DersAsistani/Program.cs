// Program başlangıç dosyası
// Program çalışınca önce veritabanı tabloları hazırlanır, sonra giriş ekranı açılır.
using Microsoft.Data.Sqlite;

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
                Veritabani.TablolariOlustur();
            }
            catch (SqliteException hata)
            {
                MessageBox.Show("Veritabanı hatası: " + hata.Message);
                return;
            }

            Application.Run(new GirisEkrani());
        }
    }
}
