using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.DataAccess;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Uygulama açılırken veritabanını hazırlar: veritabanı yoksa oluşturur, uygulanmamış
/// migration'ları uygular ve başlangıç verilerinin gelmesini sağlar.
/// </summary>
public class VeritabaniServisi : ServisTemel
{
    /// <summary>Servisi oluşturur.</summary>
    public VeritabaniServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    /// <summary>
    /// Bekleyen migration'ları uygular. Bağlantı kurulamazsa VeritabaniException fırlatır;
    /// arayüz bu durumda kullanıcıya LocalDB kurulumunu kontrol etmesini söyler.
    /// </summary>
    /// <returns>Bu açılışta uygulanan migration sayısı.</returns>
    public int Hazirla() =>
        Calistir(baglam =>
        {
            var bekleyenler = baglam.Database.GetPendingMigrations().Count();
            if (bekleyenler > 0)
                baglam.Database.Migrate();
            return bekleyenler;
        });
}
