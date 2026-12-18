using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;
using HizliMutfakOyunu.Models;

namespace HizliMutfakOyunu.Services;

/// <summary>
/// SQLite veritabanı işlemlerini yöneten sınıf.
/// </summary>
public static class Veritabani
{
    private static readonly string DbYolu = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "mutfak_oyunu.db");

    private static string BaglantiCumlesi => $"Data Source={DbYolu}";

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

    private static string SifreOzetle(string sifre)
    {
        byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sifre));
        return Convert.ToHexString(bytes);
    }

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

        using var kontrol = baglanti.CreateCommand();
        kontrol.CommandText = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad";
        kontrol.Parameters.AddWithValue("@ad", kullaniciAdi);
        if ((long)(kontrol.ExecuteScalar() ?? 0L) > 0)
        {
            mesaj = "Bu kullanıcı adı zaten kayıtlı.";
            return false;
        }

        using var ekle = baglanti.CreateCommand();
        ekle.CommandText = "INSERT INTO Kullanicilar (KullaniciAdi, SifreHash, KayitTarihi) VALUES (@ad, @sifre, @tarih)";
        ekle.Parameters.AddWithValue("@ad", kullaniciAdi);
        ekle.Parameters.AddWithValue("@sifre", SifreOzetle(sifre));
        ekle.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        ekle.ExecuteNonQuery();

        mesaj = "Kayıt başarılı! Şimdi giriş yapabilirsiniz.";
        return true;
    }

    public static Kullanici? GirisYap(string kullaniciAdi, string sifre)
    {
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = "SELECT Id, KullaniciAdi, KayitTarihi FROM Kullanicilar WHERE KullaniciAdi = @ad AND SifreHash = @sifre";
        komut.Parameters.AddWithValue("@ad", kullaniciAdi.Trim());
        komut.Parameters.AddWithValue("@sifre", SifreOzetle(sifre));

        using var okuyucu = komut.ExecuteReader();
        if (!okuyucu.Read()) return null;

        return new Kullanici
        {
            Id = okuyucu.GetInt32(0),
            KullaniciAdi = okuyucu.GetString(1),
            KayitTarihi = okuyucu.GetString(2)
        };
    }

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

    public static List<OyunSkoru> KullaniciSkorlariniGetir(int kullaniciId) =>
        SkorListesiGetir("WHERE s.KullaniciId = @uid ORDER BY s.Id ASC", kullaniciId);

    public static List<OyunSkoru> LiderlikTablosuGetir() =>
        SkorListesiGetir("ORDER BY s.Puan DESC, s.DogruSayisi DESC LIMIT 20", null);

    private static List<OyunSkoru> SkorListesiGetir(string kosulVeSira, int? kullaniciId)
    {
        var liste = new List<OyunSkoru>();
        using var baglanti = new SqliteConnection(BaglantiCumlesi);
        baglanti.Open();

        using var komut = baglanti.CreateCommand();
        komut.CommandText = $"""
            SELECT s.Id, s.KullaniciId, k.KullaniciAdi, s.Seviye, s.Puan, s.DogruSayisi, s.YanlisSayisi, s.Tarih
            FROM OyunSkorlari s
            INNER JOIN Kullanicilar k ON k.Id = s.KullaniciId
            {kosulVeSira}
            """;
        if (kullaniciId.HasValue)
            komut.Parameters.AddWithValue("@uid", kullaniciId.Value);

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
