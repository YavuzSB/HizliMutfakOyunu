namespace HizliMutfakOyunu.Models;

/// <summary>
/// Sisteme kayıtlı oyuncuyu temsil eden model sınıfı.
/// </summary>
public class Kullanici
{
    public int Id { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public string KayitTarihi { get; set; } = string.Empty;
}

/// <summary>
/// Bir oyun oturumunun sonucunu temsil eden model sınıfı.
/// </summary>
public class OyunSkoru
{
    public int Id { get; set; }
    public int KullaniciId { get; set; }
    public string KullaniciAdi { get; set; } = string.Empty;
    public int Seviye { get; set; }
    public int Puan { get; set; }
    public int DogruSayisi { get; set; }
    public int YanlisSayisi { get; set; }
    public string Tarih { get; set; } = string.Empty;
}
