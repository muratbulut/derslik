// Veritabani sınıfı
// Bütün formlar veritabanı işlerini bu sınıf üzerinden yapar.
// SQLite kullanıyoruz. Veritabanı dosyası (dersasistani.db) programın exe'sinin yanında oluşur.
// Tablolar: Kullanicilar, Dersler, Konular, Sinavlar
using System.Data;
using Microsoft.Data.Sqlite;

namespace DersAsistani
{
    public static class Veritabani
    {
        // Bağlantı cümlesi (connection string). Dosya exe'nin yanında oluşur.
        private static string baglantiCumlesi = "Data Source=" + Path.Combine(Application.StartupPath, "dersasistani.db");

        // Yeni bir bağlantı açıp geri döndürür
        // PRAGMA foreign_keys = ON -> SQLite'ta yabancı anahtarları (FOREIGN KEY) aktif eder
        private static SqliteConnection BaglantiAc()
        {
            SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi);
            baglanti.Open();

            SqliteCommand pragmaKomut = new SqliteCommand("PRAGMA foreign_keys = ON;", baglanti);
            pragmaKomut.ExecuteNonQuery();

            return baglanti;
        }

        // INSERT, UPDATE, DELETE gibi sorguları çalıştırır
        public static void KomutCalistir(string sorgu, params SqliteParameter[] parametreler)
        {
            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = new SqliteCommand(sorgu, baglanti);
                komut.Parameters.AddRange(parametreler);
                komut.ExecuteNonQuery();
            }
        }

        // SELECT sorgusunu çalıştırır ve sonucu DataTable olarak döndürür
        // DataTable'ı direkt DataGridView'e verebiliyoruz (DataSource)
        public static DataTable TabloGetir(string sorgu, params SqliteParameter[] parametreler)
        {
            DataTable tablo = new DataTable();

            using (SqliteConnection baglanti = BaglantiAc())
            {
                SqliteCommand komut = new SqliteCommand(sorgu, baglanti);
                komut.Parameters.AddRange(parametreler);

                SqliteDataReader okuyucu = komut.ExecuteReader();

                // Önce sütunları oluşturuyoruz
                for (int i = 0; i < okuyucu.FieldCount; i++)
                {
                    tablo.Columns.Add(okuyucu.GetName(i));
                }

                // Sonra satırları tek tek ekliyoruz
                while (okuyucu.Read())
                {
                    DataRow satir = tablo.NewRow();
                    for (int i = 0; i < okuyucu.FieldCount; i++)
                    {
                        satir[i] = okuyucu.GetValue(i);
                    }
                    tablo.Rows.Add(satir);
                }

                okuyucu.Close();
            }

            return tablo;
        }

        // Program açılınca tablolar yoksa oluşturur
        // CREATE TABLE IF NOT EXISTS -> tablo zaten varsa bir şey yapmaz
        public static void TablolariOlustur()
        {
            KomutCalistir(@"CREATE TABLE IF NOT EXISTS Kullanicilar (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                KullaniciAdi TEXT NOT NULL,
                                Sifre TEXT NOT NULL)");

            KomutCalistir(@"CREATE TABLE IF NOT EXISTS Dersler (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                DersAdi TEXT NOT NULL,
                                Kredi INTEGER NOT NULL)");

            // Konular tablosu DersId ile Dersler tablosuna bağlı
            KomutCalistir(@"CREATE TABLE IF NOT EXISTS Konular (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                DersId INTEGER NOT NULL,
                                KonuAdi TEXT NOT NULL,
                                Tamamlandi INTEGER NOT NULL,
                                FOREIGN KEY (DersId) REFERENCES Dersler(Id) ON DELETE CASCADE)");

            // Sinavlar tablosu DersId ile Dersler tablosuna bağlı
            KomutCalistir(@"CREATE TABLE IF NOT EXISTS Sinavlar (
                                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                                DersId INTEGER NOT NULL,
                                SinavTuru TEXT NOT NULL,
                                Tarih TEXT NOT NULL,
                                HedefNot INTEGER NOT NULL,
                                FOREIGN KEY (DersId) REFERENCES Dersler(Id) ON DELETE CASCADE)");

            // Hiç kullanıcı yoksa varsayılan kullanıcıyı ekle (admin / 1234)
            DataTable kullanicilar = TabloGetir("SELECT Id FROM Kullanicilar");
            if (kullanicilar.Rows.Count == 0)
            {
                KomutCalistir("INSERT INTO Kullanicilar (KullaniciAdi, Sifre) VALUES ('admin', '1234')");
            }

            // Hiç ders yoksa örnek verileri ekle (program açılınca tablolar boş görünmesin)
            DataTable dersler = TabloGetir("SELECT Id FROM Dersler");
            if (dersler.Rows.Count == 0)
            {
                OrnekVerileriEkle();
            }
        }

        // Örnek dersler, konular ve sınavlar ekler
        private static void OrnekVerileriEkle()
        {
            // Dersler
            KomutCalistir("INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Görsel Programlama', 4)");
            KomutCalistir("INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Veri Yapıları', 3)");
            KomutCalistir("INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Veritabanı Sistemleri', 3)");
            KomutCalistir("INSERT INTO Dersler (DersAdi, Kredi) VALUES ('Matematik', 2)");

            // Konular ve sınavlarda DersId'yi ders adına göre buluyoruz (alt sorgu)
            // Konular (1 = tamamlandı, 0 = tamamlanmadı)
            KomutCalistir("INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'Form ve Butonlar', 1)");
            KomutCalistir("INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'DataGridView', 0)");
            KomutCalistir("INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veri Yapıları'), 'Bağlı Listeler', 1)");
            KomutCalistir("INSERT INTO Konular (DersId, KonuAdi, Tamamlandi) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veritabanı Sistemleri'), 'SQL Sorguları', 0)");

            // Sınavlar
            KomutCalistir("INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Görsel Programlama'), 'Final', '2027-01-05', 85)");
            KomutCalistir("INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veri Yapıları'), 'Final', '2027-01-08', 70)");
            KomutCalistir("INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Veritabanı Sistemleri'), 'Vize', '2026-11-20', 75)");
            KomutCalistir("INSERT INTO Sinavlar (DersId, SinavTuru, Tarih, HedefNot) VALUES ((SELECT Id FROM Dersler WHERE DersAdi = 'Matematik'), 'Final', '2027-01-12', 60)");
        }

        // Dersleri ComboBox'a doldurur (Konular ve Sınavlar ekranı kullanıyor)
        // DisplayMember -> ekranda görünen, ValueMember -> arka planda tutulan değer (Id)
        public static void DersleriComboBoxaDoldur(ComboBox cmb)
        {
            cmb.DataSource = TabloGetir("SELECT Id, DersAdi FROM Dersler ORDER BY DersAdi");
            cmb.DisplayMember = "DersAdi";
            cmb.ValueMember = "Id";
            cmb.SelectedIndex = -1;
        }
    }
}
