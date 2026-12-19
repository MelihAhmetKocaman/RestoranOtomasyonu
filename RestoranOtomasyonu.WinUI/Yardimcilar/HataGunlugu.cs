using System.IO;
using System.Text;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// Beklenmeyen ve veritabanı kaynaklı hataların teknik ayrıntılarını (iç istisnalar ve yığın izi)
/// günlük dosyasına yazar. Kullanıcı yalnızca anlaşılır mesajı görür; sorunu araştırmak gerektiğinde
/// ayrıntı bu dosyadan okunur. Günlük her gün için ayrı dosyadır ve 30 günden eskileri silinir.
/// </summary>
internal static class HataGunlugu
{
    private static readonly object Kilit = new();

    /// <summary>Günlük dosyalarının tutulduğu klasör (%LocalAppData%\RestoranOtomasyonu\Gunluk).</summary>
    public static string Klasor { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "RestoranOtomasyonu", "Gunluk");

    /// <summary>Bugünün günlük dosyasının yolu.</summary>
    public static string BugununDosyasi => Path.Combine(Klasor, $"hatalar-{DateTime.Now:yyyyMMdd}.log");

    /// <summary>
    /// İstisnayı günlüğe yazar. Günlük yazılamazsa (disk dolu, izin yok) uygulama etkilenmez.
    /// </summary>
    /// <returns>Yazma başarılıysa true.</returns>
    public static bool Yaz(Exception ex)
    {
        try
        {
            var metin = new StringBuilder()
                .AppendLine(new string('-', 70))
                .AppendLine($"{DateTime.Now:dd.MM.yyyy HH:mm:ss}  {ex.GetType().FullName}")
                .AppendLine(ex.ToString())
                .AppendLine()
                .ToString();

            lock (Kilit)
            {
                Directory.CreateDirectory(Klasor);
                File.AppendAllText(BugununDosyasi, metin, Encoding.UTF8);
            }
            return true;
        }
        catch (Exception yazmaHatasi) when (yazmaHatasi is IOException or UnauthorizedAccessException)
        {
            return false;
        }
    }

    /// <summary>30 günden eski günlük dosyalarını siler. Açılışta bir kez çağrılır.</summary>
    public static void EskileriTemizle()
    {
        try
        {
            if (!Directory.Exists(Klasor))
                return;
            var sinir = DateTime.Now.AddDays(-30);
            foreach (var dosya in Directory.GetFiles(Klasor, "hatalar-*.log"))
            {
                if (File.GetLastWriteTime(dosya) < sinir)
                    File.Delete(dosya);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Temizlik yapılamazsa bir sonraki açılışta yeniden denenir.
        }
    }
}
