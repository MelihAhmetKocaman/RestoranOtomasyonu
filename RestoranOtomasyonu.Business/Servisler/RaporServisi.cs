using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.Business.Raporlar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Satış raporları: günlük ciro, en çok satan ürünler, ödeme türleri, garson ve saat dağılımı.
/// Yalnızca hesabı kapanmış (ödenmiş) siparişler kapanış tarihine göre hesaba katılır.
/// </summary>
public class RaporServisi : ServisTemel
{
    /// <summary>Tek raporda seçilebilecek en uzun dönem (gün).</summary>
    public const int EnUzunDonemGun = 366;

    /// <summary>Servisi oluşturur.</summary>
    public RaporServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    /// <summary>Bugünün raporunu oluşturur.</summary>
    public RaporOzeti GunlukRapor(DateTime gun) => Olustur(gun, gun);

    /// <summary>
    /// Verilen tarih aralığının (iki gün de dahil) satış raporunu oluşturur.
    /// </summary>
    /// <exception cref="DogrulamaException">Başlangıç bitişten sonraysa ya da dönem bir yıldan uzunsa.</exception>
    public RaporOzeti Olustur(DateTime baslangic, DateTime bitis)
    {
        var ilk = baslangic.Date;
        var son = bitis.Date;
        if (ilk > son)
            throw new DogrulamaException("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
        if ((son - ilk).TotalDays >= EnUzunDonemGun)
            throw new DogrulamaException($"Rapor dönemi en fazla {EnUzunDonemGun} gün olabilir.");

        var sinir = son.AddDays(1);
        return Calistir(baglam =>
        {
            var donemdekiler = new EfDepo<Siparis>(baglam).Sorgu().AsNoTracking()
                .Where(s => s.KapanisTarihi >= ilk && s.KapanisTarihi < sinir);

            var odenenler = donemdekiler
                .Where(s => s.Durum == SiparisDurumu.Odendi)
                .Include(s => s.Personel)
                .Include(s => s.Kalemler).ThenInclude(k => k.Urun).ThenInclude(u => u!.Kategori)
                .Include(s => s.Odemeler)
                .AsSplitQuery()
                .ToList();
            var iptalSayisi = donemdekiler.Count(s => s.Durum == SiparisDurumu.Iptal);

            return new RaporOzeti
            {
                Baslangic = ilk,
                Bitis = son,
                Gunler = Gunler(odenenler, ilk, son),
                Urunler = Urunler(odenenler),
                OdemeTurleri = OdemeTurleri(odenenler),
                Garsonlar = Garsonlar(odenenler),
                Saatler = Saatler(odenenler),
                IptalSayisi = iptalSayisi
            };
        });
    }

    /// <summary>Dönemdeki her gün için bir satır; satış olmayan gün 0 olarak yer alır.</summary>
    private static List<GunlukCiro> Gunler(List<Siparis> siparisler, DateTime ilk, DateTime son)
    {
        var gunlereGore = siparisler.ToLookup(s => s.KapanisTarihi!.Value.Date);
        var sonuc = new List<GunlukCiro>();
        for (var gun = ilk; gun <= son; gun = gun.AddDays(1))
        {
            var o = gunlereGore[gun].ToList();
            var odemeler = o.SelectMany(s => s.Odemeler).ToList();
            sonuc.Add(new GunlukCiro(gun, o.Count, o.Sum(s => s.GenelToplam),
                odemeler.OfType<NakitOdeme>().Sum(x => x.Tutar),
                odemeler.OfType<KartOdeme>().Sum(x => x.Tutar),
                o.Sum(s => s.IndirimTutari)));
        }
        return sonuc;
    }

    /// <summary>Ürünleri satılan adede (eşitse tutara) göre sıralar.</summary>
    private static List<UrunSatisi> Urunler(List<Siparis> siparisler) =>
        siparisler.SelectMany(s => s.Kalemler)
            .GroupBy(k => k.UrunId)
            .Select(g => new UrunSatisi(
                g.First().Urun?.Ad ?? $"Ürün #{g.Key}",
                g.First().Urun?.Kategori?.Ad ?? "-",
                g.Sum(k => k.Adet),
                g.Sum(k => k.Tutar)))
            .OrderByDescending(u => u.Adet).ThenByDescending(u => u.Tutar).ThenBy(u => u.Urun)
            .ToList();

    /// <summary>
    /// Ödemeleri türlerine göre toplar. Tür adı her alt sınıfın OdemeTuruAdi özelliğinden gelir
    /// (çok biçimlilik); yeni bir ödeme türü eklense de bu metot değişmez.
    /// </summary>
    private static List<OdemeTuruToplami> OdemeTurleri(List<Siparis> siparisler) =>
        siparisler.SelectMany(s => s.Odemeler)
            .GroupBy(o => o.OdemeTuruAdi)
            .Select(g => new OdemeTuruToplami(g.Key, g.Count(), g.Sum(o => o.Tutar)))
            .OrderByDescending(o => o.Tutar)
            .ToList();

    /// <summary>Garsonları cirolarına göre sıralar.</summary>
    private static List<GarsonSatisi> Garsonlar(List<Siparis> siparisler) =>
        siparisler.GroupBy(s => s.PersonelId)
            .Select(g => new GarsonSatisi(g.First().Personel?.AdSoyad ?? "-", g.Count(), g.Sum(s => s.GenelToplam)))
            .OrderByDescending(g => g.Ciro)
            .ToList();

    /// <summary>Kapanış saatine göre satışlar (yalnızca satış olan saatler).</summary>
    private static List<SaatlikSatis> Saatler(List<Siparis> siparisler) =>
        siparisler.GroupBy(s => s.KapanisTarihi!.Value.Hour)
            .Select(g => new SaatlikSatis(g.Key, g.Count(), g.Sum(s => s.GenelToplam)))
            .OrderBy(s => s.Saat)
            .ToList();
}
