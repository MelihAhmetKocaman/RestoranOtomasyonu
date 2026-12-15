using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Alt katmanlardan gelen teknik istisnaları (EF Core, SQL Server, doğrulama) kullanıcıya
/// gösterilebilecek RestoranException türlerine çevirir. Asıl hata iç istisna olarak saklanır.
/// </summary>
public static class HataCevirici
{
    /// <summary>SQL Server: benzersiz indeks ihlali.</summary>
    private const int BenzersizIndeksHatasi = 2601;

    /// <summary>SQL Server: birincil anahtar / benzersiz kısıt ihlali.</summary>
    private const int BenzersizKisitHatasi = 2627;

    /// <summary>SQL Server: yabancı anahtar (ilişki) kısıtı ihlali.</summary>
    private const int YabanciAnahtarHatasi = 547;

    /// <summary>Verilen istisnayı uygun RestoranException türüne çevirir.</summary>
    public static RestoranException Cevir(Exception ex)
    {
        ArgumentNullException.ThrowIfNull(ex);

        switch (ex)
        {
            case RestoranException restoran:
                return restoran;

            case ArgumentException arguman:
                return new DogrulamaException(arguman.Message, arguman);

            // Concurrency istisnası DbUpdateException'dan türediği için önce kontrol edilir.
            case DbUpdateConcurrencyException:
                return new IsKuraliException(
                    "Kayıt siz düzenlerken değiştirilmiş ya da silinmiş. Listeyi yenileyip tekrar deneyin.", ex);

            case DbUpdateException guncelleme when SqlHataNo(guncelleme) is BenzersizIndeksHatasi or BenzersizKisitHatasi:
                return new IsKuraliException(
                    "Aynı bilgilerle bir kayıt zaten var. Lütfen farklı bir değer girin.", ex);

            case DbUpdateException guncelleme when SqlHataNo(guncelleme) == YabanciAnahtarHatasi:
                return new IsKuraliException(
                    "Bu kayıt başka kayıtlarda kullanıldığı için silinemez. Bunun yerine pasif yapabilirsiniz.", ex);

            case DbUpdateException:
                return new VeritabaniException(
                    "Değişiklikler kaydedilemedi. Girilen bilgileri kontrol edip tekrar deneyin.", ex);

            case SqlException:
                return BaglantiHatasi(ex);

            case InvalidOperationException islem when islem.InnerException is SqlException:
                return BaglantiHatasi(ex);

            // EF Core, izlenen ilişkili kayıtlar varken silmede InvalidOperationException fırlatır.
            case InvalidOperationException islem when EfCoreKaynakli(islem):
                return new IsKuraliException(
                    "Bu kayıt başka kayıtlarla ilişkili olduğu için işlem yapılamadı. Silmek yerine pasif yapabilirsiniz.", ex);

            // Varlık sınıflarının kendi kural mesajları (ör. "Kapalı siparişte değişiklik yapılamaz.").
            case InvalidOperationException islem:
                return new IsKuraliException(islem.Message, islem);

            default:
                return new VeritabaniException($"Beklenmeyen bir hata oluştu: {ex.Message}", ex);
        }
    }

    private static VeritabaniException BaglantiHatasi(Exception ex) =>
        new("Veritabanına bağlanılamadı. SQL Server LocalDB'nin kurulu ve çalışır olduğunu, " +
            "appsettings.json içindeki bağlantı dizesinin doğru olduğunu kontrol edin.", ex);

    private static int? SqlHataNo(DbUpdateException ex) => (ex.InnerException as SqlException)?.Number;

    private static bool EfCoreKaynakli(Exception ex) =>
        ex.TargetSite?.DeclaringType?.Assembly == typeof(DbContext).Assembly;
}
