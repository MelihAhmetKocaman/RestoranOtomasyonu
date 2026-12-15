using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Tüm servislerin soyut taban sınıfı. Her işlem için kısa ömürlü bir veritabanı oturumu açar,
/// işlemi try/catch içinde çalıştırır ve teknik hataları HataCevirici ile anlamlı mesajlara çevirir.
/// Böylece arayüz katmanı yalnızca RestoranException türlerini yakalamak zorundadır.
/// </summary>
public abstract class ServisTemel
{
    private readonly Func<RestoranDbContext> _baglamUretici;

    /// <summary>
    /// Servisi oluşturur. Test için farklı bir veritabanı oturumu üreticisi verilebilir;
    /// verilmezse appsettings.json'daki bağlantı kullanılır.
    /// </summary>
    protected ServisTemel(Func<RestoranDbContext>? baglamUretici = null)
    {
        _baglamUretici = baglamUretici ?? (() => new RestoranDbContext());
    }

    /// <summary>Sonuç döndüren bir veritabanı işlemini güvenli biçimde çalıştırır.</summary>
    protected TSonuc Calistir<TSonuc>(Func<RestoranDbContext, TSonuc> islem)
    {
        try
        {
            using var baglam = _baglamUretici();
            return islem(baglam);
        }
        catch (Exception ex) when (ex is not RestoranException)
        {
            throw HataCevirici.Cevir(ex);
        }
    }

    /// <summary>Sonuç döndürmeyen bir veritabanı işlemini güvenli biçimde çalıştırır.</summary>
    protected void Calistir(Action<RestoranDbContext> islem) =>
        Calistir(baglam =>
        {
            islem(baglam);
            return true;
        });

    /// <summary>Kaydı kimliğine göre getirir; yoksa KayitBulunamadiException fırlatır.</summary>
    protected static T Bul<T>(IDepo<T> depo, int id, string kayitTuru) where T : VarlikTemel =>
        depo.Getir(id) ?? throw new KayitBulunamadiException(kayitTuru, id);

    /// <summary>
    /// Pasif yapılabilen herhangi bir kaydı (kategori, ürün, masa, personel) aktif ya da pasif yapar.
    /// Generic kısıt sayesinde yalnızca IPasifYapilabilir uygulayan sınıflarla çağrılabilir.
    /// </summary>
    protected void AktiflikAyarla<T>(int id, bool aktif, string kayitTuru)
        where T : VarlikTemel, IPasifYapilabilir =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<T>(baglam);
            var kayit = Bul(depo, id, kayitTuru);
            kayit.AktifMi = aktif;
            depo.Kaydet();
        });
}
