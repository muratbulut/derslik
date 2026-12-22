# Ders Asistanı

Visual Programming (C#) dersi final projesi.

Öğrencilerin derslerini, ders konularını ve sınavlarını takip etmesi için yapılmış bir Windows Forms uygulaması. Veriler SQLite veritabanında saklanır.

## Kullanılan Teknolojiler

- C# / .NET 10 (Windows Forms)
- SQLite (`Microsoft.Data.Sqlite` NuGet paketi)

## Çalıştırma

1. `DersAsistani.sln` dosyasını Visual Studio ile açın.
2. F5 ile çalıştırın.
3. Giriş: kullanıcı adı `admin`, şifre `1234`

Veritabanı dosyası (`dersasistani.db`) ilk çalıştırmada exe dosyasının yanında kendiliğinden oluşur.

## Ekranlar

| Ekran | Açıklama |
|---|---|
| GirisEkrani | Kullanıcı adı ve şifre ile giriş |
| AnaEkran | Diğer ekranlara geçiş |
| DerslerEkrani | Ders ekleme, güncelleme, silme, listeleme |
| KonularEkrani | Derslere konu ekleme, tamamlandı işaretleme |
| SinavlarEkrani | Sınav türü, tarihi ve hedef notu |
| RaporlarEkrani | Ders bazında özet ve Excel'e (CSV) aktarma |

## Veritabanı

```
Kullanicilar (Id, KullaniciAdi, Sifre)

Dersler (Id, DersAdi, Kredi)
   |
   +-- 1-N --> Konular  (Id, DersId, KonuAdi, Tamamlandi)
   |
   +-- 1-N --> Sinavlar (Id, DersId, SinavTuru, Tarih, HedefNot)
```

Bir ders silinince ona ait konular ve sınavlar da silinir (`ON DELETE CASCADE`).
