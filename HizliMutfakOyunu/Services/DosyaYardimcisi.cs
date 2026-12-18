using System.Text;
using HizliMutfakOyunu.Models;

namespace HizliMutfakOyunu.Services;

/// <summary>
/// Metin ve CSV dosyası okuma/yazma işlemlerini yöneten sınıf.
/// </summary>
public static class DosyaYardimcisi
{
    private static readonly string KurallarYolu = Path.Combine(
        AppDomain.CurrentDomain.BaseDirectory, "kurallar.txt");

    /// <summary>
    /// Oyun sonunda oluşan sipariş özetini ve fişi .txt dosyasına kaydeder.
    /// </summary>
    public static void SiparisFisiKaydet(
        string dosyaYolu,
        string kullaniciAdi,
        int seviye,
        int puan,
        int dogru,
        int yanlis,
        List<string> siparisGecmisi)
    {
        var sb = new StringBuilder();
        sb.AppendLine("==========================================");
        sb.AppendLine("     HIZLI MUTFAK - SİPARİŞ FİŞİ");
        sb.AppendLine("==========================================");
        sb.AppendLine($"Oyuncu       : {kullaniciAdi}");
        sb.AppendLine($"Seviye       : {seviye}");
        sb.AppendLine($"Tarih        : {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Toplam Puan  : {puan}");
        sb.AppendLine($"Doğru / Yanlış: {dogru} / {yanlis}");
        sb.AppendLine("------------------------------------------");
        sb.AppendLine("Hazırlanan Siparişler:");

        if (siparisGecmisi.Count == 0)
        {
            sb.AppendLine(" - Hiç sipariş tamamlanmadı.");
        }
        else
        {
            foreach (string satir in siparisGecmisi)
            {
                sb.AppendLine($" - {satir}");
            }
        }

        sb.AppendLine("==========================================");
        File.WriteAllText(dosyaYolu, sb.ToString(), Encoding.UTF8);
    }

    /// <summary>
    /// Kullanıcının geçmiş skorlarını CSV dosyası olarak dışa aktarır.
    /// </summary>
    public static void SkorlariCsvKaydet(string dosyaYolu, List<OyunSkoru> skorlar)
    {
        using var yazici = new StreamWriter(dosyaYolu, false, Encoding.UTF8);
        yazici.WriteLine("OyunNo;Oyuncu;Seviye;Puan;Dogru;Yanlis;Tarih");

        int sira = 1;
        foreach (var skor in skorlar)
        {
            yazici.WriteLine($"{sira};{skor.KullaniciAdi};{skor.Seviye};{skor.Puan};{skor.DogruSayisi};{skor.YanlisSayisi};{skor.Tarih}");
            sira++;
        }
    }

    /// <summary>
    /// Oyun kurallarını kurallar.txt dosyasından okur; dosya yoksa oluşturur.
    /// </summary>
    public static string KurallariOku()
    {
        if (!File.Exists(KurallarYolu))
        {
            string varsayilanKurallar = """
                HIZLI MUTFAK: SİPARİŞ USTASI - OYUN KURALLARI

                1. Amaç:
                   Müşterinin istediği malzemeleri doğru sırayla seçip süre dolmadan "Teslim Et" butonuna basmaktır.

                2. Seviyeler:
                   - Seviye 1 (Çırak): 3 malzemeli siparişler, sipariş başına 15 saniye. Doğru sipariş +10 puan.
                   - Seviye 2 (Usta Şef): 5 malzemeli siparişler, sipariş başına 12 saniye. Doğru sipariş +20 puan.
                   * Seviye 1'de 50 puana ulaştığınızda otomatik olarak Seviye 2'ye geçebilirsiniz!

                3. Hata ve Süre:
                   - Yanlış sırayla veya eksik teslim edilen sipariş -5 puan düşer ve 1 can götürür.
                   - Toplam 3 canınız vardır; canlar bitince oyun sona erer ve skorunuz SQLite veritabanına kaydedilir.

                4. Dosyalama & Grafik:
                   - Oyun sonunda sipariş fişinizi .txt olarak kaydedebilir, İstatistikler menüsünden
                     geçmiş puan grafiğinizi (Chart) inceleyip CSV raporu alabilirsiniz.
                """;
            File.WriteAllText(KurallarYolu, varsayilanKurallar, Encoding.UTF8);
        }

        return File.ReadAllText(KurallarYolu, Encoding.UTF8);
    }
}
