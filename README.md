# Hızlı Mutfak: Sipariş Ustası

Windows Forms (.NET 8.0) ve SQLite kullanılarak geliştirilmiş zaman yönetimi ve dikkat temalı sipariş hazırlama oyunu.

## Özellikler

- **Kullanıcı Kayıt ve Giriş:** SHA256 şifre özetleme ve SQLite veritabanı ile kullanıcı yönetimi (`GirisForm`).
- **Seviye ve Puan Sistemi:**
  - **Seviye 1 (Çırak):** 3 malzemeli siparişler, 15 saniye süre, doğru sipariş +10 puan.
  - **Seviye 2 (Usta Şef):** 5 malzemeli siparişler, 12 saniye süre, doğru sipariş +20 puan.
  - Seviye 1'de 50 puana ulaşıldığında otomatik olarak Seviye 2'ye geçiş yapılır.
- **Formlar Arası Veri Alışverişi (5 Form):**
  - `GirisForm` -> `AnaMenuForm` -> `OyunForm` / `IstatistikForm` / `HakkimdaForm`
- **Menü Kullanımı:** `AnaMenuForm` üzerinde `MenuStrip` ile oyun başlatma, raporlama ve kurallar menüleri.
- **Grafik (Chart) ve Liderlik Tablosu:** `WinForms.DataVisualization` (`Chart`) ile oturum bazlı puan ve doğru sipariş grafiği, `DataGridView` ile genel liderlik tablosu (`IstatistikForm`).
- **Dosyalama İşlemleri:**
  - Oyun sonunda sipariş fişini `.txt` olarak kaydetme (`SaveFileDialog` + `File.WriteAllText`).
  - İstatistik ve skor geçmişini `.csv` olarak dışa aktarma (`StreamWriter`).
  - Oyun kurallarını `kurallar.txt` dosyasından okuma/oluşturma (`File.ReadAllText`).

## Kullanılan Teknolojiler

- C# / .NET 8.0 Windows Forms
- `Microsoft.Data.Sqlite` (SQLite veritabanı)
- `WinForms.DataVisualization` (Chart grafikleri)

## Kurulum ve Çalıştırma (Windows)

1. Depoyu klonlayın veya ZIP olarak indirin.
2. `HizliMutfakOyunu.sln` dosyasını **Visual Studio 2022** (veya üzeri) ile açın.
3. NuGet paketlerinin geri yüklenmesini bekleyin ve **F5 (Başlat)** tuşuna basın.
   - İlk çalıştırmada `mutfak_oyunu.db` veritabanı ve `kurallar.txt` otomatik oluşturulur.
