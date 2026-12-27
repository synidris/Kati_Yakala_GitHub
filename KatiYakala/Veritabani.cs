using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;

namespace KatiYakala
{
    // Aynı SQLite dosyası, program kapatılıp tekrar açıldığında da kullanılır.
    static class Veritabani
    {
        static string klasor = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "KatiYakala");
        static string adres = new SQLiteConnectionStringBuilder
        {
            DataSource = Path.Combine(klasor, "otel.db"),
            DefaultTimeout = 5,
            Version = 3
        }.ConnectionString;

        public static void Hazirla()
        {
            Directory.CreateDirectory(klasor);
            using (var db = new SQLiteConnection(adres))
            {
                db.Open();
                new SQLiteCommand("CREATE TABLE IF NOT EXISTS Oyuncular " +
                    "(Ad TEXT PRIMARY KEY, Tuz TEXT, Parola TEXT)", db).ExecuteNonQuery();
                new SQLiteCommand("CREATE TABLE IF NOT EXISTS Skorlar " +
                    "(Ad TEXT, Puan INTEGER, Seviye INTEGER, Sonuc TEXT, Tarih TEXT)", db).ExecuteNonQuery();
            }
        }

        // Parolanın kendisi yerine rastgele bir tuzla üretilen özet saklanır.
        static string Ozet(string sifre, byte[] tuz)
        {
            using (var anahtar = new Rfc2898DeriveBytes(sifre, tuz, 120000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(anahtar.GetBytes(32));
        }

        public static bool Kayit(string ad, string sifre)
        {
            byte[] tuz = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(tuz);
            string ozet = Ozet(sifre, tuz);
            const string sql = "INSERT INTO Oyuncular (Ad,Tuz,Parola) VALUES (@ad,@tuz,@parola)";
            using (var db = new SQLiteConnection(adres))
            using (var komut = new SQLiteCommand(sql, db))
            {
                db.Open();
                komut.Parameters.AddWithValue("@ad", ad.Trim());
                komut.Parameters.AddWithValue("@tuz", Convert.ToBase64String(tuz));
                komut.Parameters.AddWithValue("@parola", ozet);
                try { return komut.ExecuteNonQuery() == 1; }
                catch (SQLiteException hata) when (hata.ResultCode == SQLiteErrorCode.Constraint)
                {
                    return false; // Aynı ad ikinci kez kaydedilmez.
                }
            }
        }

        public static bool Giris(string ad, string sifre)
        {
            byte[] tuz;
            string kayit;
            using (var db = new SQLiteConnection(adres))
            using (var komut = new SQLiteCommand("SELECT Tuz, Parola FROM Oyuncular WHERE Ad=@ad", db))
            {
                db.Open();
                komut.Parameters.AddWithValue("@ad", ad.Trim());
                using (var satir = komut.ExecuteReader())
                {
                    if (!satir.Read()) return false;
                    tuz = Convert.FromBase64String(satir.GetString(0));
                    kayit = satir.GetString(1);
                }
            }
            return Ozet(sifre, tuz) == kayit;
        }

        public static string HataMesaji(Exception hata)
        {
            Exception neden = hata.GetBaseException();
            if (neden is DllNotFoundException || neden is BadImageFormatException || neden is FileNotFoundException)
                return "SQLite bileşenleri yüklenemedi. ZIP’in tamamını yeni bir klasöre çıkarıp EXE’yi oradan aç.";
            if (neden is MissingMethodException)
                return "Bu uygulama .NET Framework 4.8 gerektiriyor. " + neden.Message;
            if (neden is UnauthorizedAccessException)
                return "Kayıt klasörüne yazma izni yok. " + klasor;
            var sql = neden as SQLiteException;
            if (sql != null)
            {
                if (sql.ResultCode == SQLiteErrorCode.Locked || sql.ResultCode == SQLiteErrorCode.Busy)
                    return "Veritabanı meşgul. Oyunun diğer açık kopyalarını kapatıp yeniden dene.";
                if (sql.ResultCode == SQLiteErrorCode.ReadOnly || sql.ResultCode == SQLiteErrorCode.CantOpen)
                    return "Oyun veritabanına yazılamıyor. Klasör izinlerini kontrol et. " + klasor;
            }
            return neden.GetType().Name + " • " + neden.Message;
        }

        public static void SkorEkle(string ad, Oyun oyun, string sonuc)
        {
            using (var db = new SQLiteConnection(adres))
            {
                db.Open();
                var komut = new SQLiteCommand("INSERT INTO Skorlar VALUES (@ad,@puan,@seviye,@sonuc,@tarih)", db);
                komut.Parameters.AddWithValue("@ad", ad);
                komut.Parameters.AddWithValue("@puan", oyun.Puan);
                komut.Parameters.AddWithValue("@seviye", oyun.Seviye);
                komut.Parameters.AddWithValue("@sonuc", sonuc);
                komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                komut.ExecuteNonQuery();
            }
        }

        public static DataTable Skorlar(string ad)
        {
            using (var db = new SQLiteConnection(adres))
            {
                db.Open();
                var sorgu = new SQLiteDataAdapter("SELECT Tarih, Seviye, Puan, Sonuc FROM Skorlar " +
                    "WHERE Ad=@ad ORDER BY rowid DESC", db);
                sorgu.SelectCommand.Parameters.AddWithValue("@ad", ad);
                var tablo = new DataTable();
                sorgu.Fill(tablo);
                return tablo;
            }
        }
    }
}
