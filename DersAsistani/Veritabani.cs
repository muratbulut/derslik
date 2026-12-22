// Veritabani sınıfı
// Bağlantı cümlesi tek bir yerde durur (hocanın Week 11'deki Db sınıfı gibi).
// Program açılınca tabloları oluşturur ve boşsa örnek veri ekler.
// SQLite kullanıyoruz. Veritabanı dosyası (dersasistani.db) programın exe'sinin yanında oluşur.
// Tablolar: Kullanicilar, Dersler, Konular, Sinavlar
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public static class Veritabani
    {
        // Bağlantı cümlesi
        // Data Source  -> veritabanı dosyasının adı
        // Mode=ReadWriteCreate -> dosya yoksa oluşturur
        // Foreign Keys=True -> yabancı anahtar kurallarını açar (ON DELETE CASCADE çalışsın diye)
        private const string BaglantiCumlesi =
            "Data Source=dersasistani.db;" +
            "Mode=ReadWriteCreate;" +
            "Foreign Keys=True";

        // Yeni bir bağlantı nesnesi döndürür. Formlar veritabanına bununla bağlanır.
        public static SqliteConnection BaglantiGetir()
        {
            return new SqliteConnection(BaglantiCumlesi);
        }

        // Tablolar yoksa oluşturur, boşsa örnek veri ekler
        public static void TablolariOlustur()
        {
            using var conn = BaglantiGetir();
            conn.Open();
            var cmd = conn.CreateCommand();

            // CREATE TABLE IF NOT EXISTS -> tablo zaten varsa bir şey yapmaz
            cmd.CommandText =
                @"CREATE TABLE IF NOT EXISTS Kullanicilar (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      KullaniciAdi TEXT NOT NULL,
                      Sifre TEXT NOT NULL);

                  CREATE TABLE IF NOT EXISTS Dersler (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      DersAdi TEXT NOT NULL,
                      Kredi INTEGER NOT NULL CHECK (Kredi BETWEEN 1 AND 10));

                  CREATE TABLE IF NOT EXISTS Konular (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      DersId INTEGER NOT NULL,
                      KonuAdi TEXT NOT NULL,
                      Tamamlandi INTEGER NOT NULL,
                      FOREIGN KEY (DersId) REFERENCES Dersler(Id) ON DELETE CASCADE);

                  CREATE TABLE IF NOT EXISTS Sinavlar (
                      Id INTEGER PRIMARY KEY AUTOINCREMENT,
                      DersId INTEGER NOT NULL,
                      SinavTuru TEXT NOT NULL,
                      Tarih TEXT NOT NULL,
                      HedefNot INTEGER NOT NULL CHECK (HedefNot BETWEEN 0 AND 100),
                      FOREIGN KEY (DersId) REFERENCES Dersler(Id) ON DELETE CASCADE);";
            cmd.ExecuteNonQuery();

            // Hiç kullanıcı yoksa admin kullanıcısını ekle (admin / 1234)
            cmd.CommandText = "SELECT COUNT(*) FROM Kullanicilar";
            long kullaniciSayisi = (long)cmd.ExecuteScalar();
            if (kullaniciSayisi == 0)
            {
                cmd.CommandText = "INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1234')";
                cmd.ExecuteNonQuery();
            }

            // Hiç ders yoksa örnek dersleri, konuları ve sınavları ekle
            cmd.CommandText = "SELECT COUNT(*) FROM Dersler";
            long dersSayisi = (long)cmd.ExecuteScalar();
            if (dersSayisi == 0)
            {
                // DersId'yi ders adına göre buluyoruz (alt sorgu)
                cmd.CommandText =
                    @"INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Görsel Programlama', 4);
                      INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Veri Yapıları', 3);
                      INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Veritabanı Sistemleri', 3);
                      INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Matematik', 2);

                      INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'Form ve Butonlar', 1);
                      INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'DataGridView', 0);
                      INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veri Yapıları'), 'Bağlı Listeler', 1);
                      INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veritabanı Sistemleri'), 'SQL Sorguları', 0);

                      INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'Final', '2027-01-05', 85);
                      INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veri Yapıları'), 'Final', '2027-01-08', 70);
                      INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veritabanı Sistemleri'), 'Vize', '2026-11-20', 75);
                      INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Matematik'), 'Final', '2027-01-12', 60);";
                cmd.ExecuteNonQuery();
            }
        }
    }
}
