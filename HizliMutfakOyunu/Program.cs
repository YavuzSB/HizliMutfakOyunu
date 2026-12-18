using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Veritabanı ve tabloları uygulama açılışında hazırla
        Veritabani.TablolariOlustur();

        Application.Run(new GirisForm());
    }
}
