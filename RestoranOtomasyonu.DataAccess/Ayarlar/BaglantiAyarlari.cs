using Microsoft.Extensions.Configuration;

namespace RestoranOtomasyonu.DataAccess;

/// <summary>
/// Veritabanı bağlantı dizesini uygulamanın yanındaki appsettings.json dosyasından okur.
/// Dosya repoya konmaz (.gitignore); örneği appsettings.example.json içindedir.
/// </summary>
public static class BaglantiAyarlari
{
    /// <summary>appsettings.json içindeki bağlantı dizesinin adı.</summary>
    public const string BaglantiAdi = "RestoranDb";

    /// <summary>Ayar dosyası yoksa ya da okunamazsa kullanılan yerel LocalDB bağlantısı.</summary>
    public const string VarsayilanBaglanti =
        @"Server=(localdb)\MSSQLLocalDB;Database=RestoranOtomasyonuDb;Trusted_Connection=True;TrustServerCertificate=True";

    private static string? _onbellek;

    /// <summary>
    /// Bağlantı dizesini döndürür. Sırasıyla appsettings.json, appsettings.example.json ve
    /// varsayılan değer denenir; sonuç bir kez okunup saklanır.
    /// </summary>
    public static string BaglantiDizesi => _onbellek ??= Oku();

    private static string Oku()
    {
        var klasor = AppContext.BaseDirectory;
        foreach (var dosya in new[] { "appsettings.json", "appsettings.example.json" })
        {
            var yol = Path.Combine(klasor, dosya);
            if (!File.Exists(yol))
                continue;

            try
            {
                var ayarlar = new ConfigurationBuilder().AddJsonFile(yol, optional: true).Build();
                var deger = ayarlar.GetConnectionString(BaglantiAdi);
                if (!string.IsNullOrWhiteSpace(deger))
                    return deger;
            }
            catch (Exception ex) when (ex is FormatException or InvalidDataException or IOException)
            {
                // Bozuk ayar dosyası uygulamayı durdurmasın; sıradaki kaynağa geçilir.
            }
        }
        return VarsayilanBaglanti;
    }
}
