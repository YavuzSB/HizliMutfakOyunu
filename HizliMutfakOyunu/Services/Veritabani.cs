using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using HizliMutfakOyunu.Models;

namespace HizliMutfakOyunu.Services;

/// <summary>
/// SQLite veritabanı bağlantı ve sorgu işlemlerini yöneten sınıf.
/// </summary>
public static class Veritabani
{
    private static readonly string DbYolu = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "mutfak_oyunu.db");

    private static string BaglantiCumlesi => $"Data Source={DbYolu}";

    /// <summary>
    /// Uygulama açılışında gerekli tabloları yoksa oluşturur.
    /// </summary>
    public static void TablolariOlustur()
    {
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            CREATE TABLE IF NOT EXISTS Kullanicilar (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciAdi TEXT NOT NULL UNIQUE,
                SifreHash TEXT NOT NULL,
                KayitTarihi TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS OyunSkorlari (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                KullaniciId INTEGER NOT NULL,
                Seviye INTEGER NOT NULL,
                Puan INTEGER NOT NULL,
                DogruSayisi INTEGER NOT NULL,
                YanlisSayisi INTEGER NOT NULL,
                Tarih TEXT NOT NULL,
                FOREIGN KEY (KullaniciId) REFERENCES Kullanicilar(Id)
            );
            """;
        komut.ExecuteNonQuery();
    }

    /// <summary>
    /// Şifreyi veritabanında açık metin tutmamak için SHA256 ile özetler.
    /// </summary>
    private static string SifreOzetle(string sifre)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
        return Convert.ToHexString(bytes);
    }

    /// <summary>
    /// Yeni kullanıcı kaydı yapar. Kullanıcı adı zaten varsa false döner.
    /// </summary>
    public static bool KayitOl(string kullaniciAdi, string sifre, out string mesaj)
    {
        kullaniciAdi = kullaniciAdi.Trim();
        if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrWhiteSpace(sifre))
        {
            mesaj = "Kullanıcı adı ve şifre boş bırakılamaz.";
            return false;
        }

        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using (var kontrol = baglanti.CreateCommand())
        {
            kontrol.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad";
            kontrol.Parameters.AddWithValue("@ad", kullaniciAdi);
            long mevcut = (long)(kontrol.ExecuteScalar() ?? 0L);
            if (mevcut > 0)
            {
                mesaj = "Bu kullanıcı adı zaten kayıtlı.";
                return false;
            }
        }

        using var ekle = baglanti.CreateCommand();
        ekle.CommandText = """
            INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, KayitTarihi)
            VALUES (@ad, @sifre, @tarih)
            """;
        ekle.Parameters.AddWithValue("@ad", kullaniciAdi);
        ekle.Parameters.AddWithValue("@sifre", SifreOzetle(sifre));
        ekle.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        ekle.ExecuteNonQuery();

        mesaj = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
        return true;
    }

    /// <summary>
    /// Kullanıcı adı ve şifreyi doğrular; başarılıysa Kullanici nesnesi döner.
    /// </summary>
    public static Kullanici? GirisYap(string kullaniciAdi, string sifre)
    {
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            SELECT Id, KullaniciAdi, KayitTarihi
            FROM Kullanicilar
            WHERE KullaniciAdi = @ad AND SifreHash = @sifre
            """;
        komut.Parameters.AddWithValue("@ad", kullaniciAdi.Trim());
        komut.Parameters.AddWithValue("@sifre", SifreOzetle(sifre));

        using var okuyucu = komut.ExecuteReader();
        if (okuyucu.Read())
        {
            return new Kullanici
            {
                Id = okuyucu.GetInt32(0),
                KullaniciAdi = okuyucu.GetString(1),
                KayitTarihi = okuyucu.GetString(2)
            };
        }

        return null;
    }

    /// <summary>
    /// Tamamlanan oyunun sonucunu veritabanına kaydeder.
    /// </summary>
    public static void SkorKaydet(int kullaniciId, int seviye, int puan, int dogru, int yanlis)
    {
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            INSERT INTO OyunSkorlari (KullaniciId, Seviye, Puan, DogruSayisi, YanlisSayisi, Tarih)
            VALUES (@uid, @seviye, @puan, @dogru, @yanlis, @tarih)
            """;
        komut.Parameters.AddWithValue("@uid", kullaniciId);
        komut.Parameters.AddWithValue("@seviye", seviye);
        komut.Parameters.AddWithValue("@puan", puan);
        komut.Parameters.AddWithValue("@dogru", dogru);
        komut.Parameters.AddWithValue("@yanlis", yanlis);
        komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        komut.ExecuteNonQuery();
    }

    /// <summary>
    /// Belirli bir kullanıcının tüm oyun skorlarını getirir.
    /// </summary>
    public static List<OyunSkoru> KullaniciSkorlariniGetir(int kullaniciId)
    {
        var liste = new List<OyunSkoru>();
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            SELECT s.Id, s.KullaniciId, k.KullaniciAdi, s.Seviye, s.Puan, s.DogruSayisi, s.YanlisSayisi, s.Tarih
            FROM OyunSkorlari s
            INNER JOIN Kullanicilar k ON k.Id = s.KullaniciId
            WHERE s.KullaniciId = @uid
            ORDER BY s.Id ASC
            """;
        komut.Parameters.AddWithValue("@uid", kullaniciId);

        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            liste.Add(new OyunSkoru
            {
                Id = okuyucu.GetInt32(0),
                KullaniciId = okuyucu.GetInt32(1),
                KullaniciAdi = okuyucu.GetString(2),
                Seviye = okuyucu.GetInt32(3),
                Puan = okuyucu.GetInt32(4),
                DogruSayisi = okuyucu.GetInt32(5),
                YanlisSayisi = okuyucu.GetInt32(6),
                Tarih = okuyucu.GetString(7)
            });
        }

        return liste;
    }

    /// <summary>
    /// Tüm oyuncuların en yüksek skorlarını sıralı şekilde getirir.
    /// </summary>
    public static List<OyunSkoru> LiderlikTablosuGetir()
    {
        var liste = new List<OyunSkoru>();
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = """
            SELECT s.Id, s.KullaniciId, k.KullaniciAdi, s.Seviye, s.Puan, s.DogruSayisi, s.YanlisSayisi, s.Tarih
            FROM OyunSkorlari s
            INNER JOIN Kullanicilar k ON k.Id = s.KullaniciId
            ORDER BY s.Puan DESC, s.DogruSayisi DESC
            LIMIT 20
            """;

        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            liste.Add(new OyunSkoru
            {
                Id = okuyucu.GetInt32(0),
                KullaniciId = okuyucu.GetInt32(1),
                KullaniciAdi = okuyucu.GetString(2),
                Seviye = okuyucu.GetInt32(3),
                Puan = okuyucu.GetInt32(4),
                DogruSayisi = okuyucu.GetInt32(5),
                YanlisSayisi = okuyucu.GetInt32(6),
                Tarih = okuyucu.GetString(7)
            });
        }

        return liste;
    }
}
