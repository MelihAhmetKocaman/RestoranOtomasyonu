using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Sipariş (adisyon) işlemleri: masada sipariş açma, ürün ekleme/çıkarma, indirim ve iptal.
/// Masanın durumu (boş/dolu) sipariş açılıp kapandıkça burada güncellenir.
/// </summary>
public partial class SiparisServisi : ServisTemel
{
    /// <summary>Servisi oluşturur.</summary>
    public SiparisServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    /// <summary>Siparişi masa, garson, kalemler (ürünleriyle) ve ödemelerle birlikte getiren sorgu.</summary>
    private static IQueryable<Siparis> TamSorgu(RestoranDbContext baglam) =>
        new EfDepo<Siparis>(baglam).Sorgu()
            .Include(s => s.Masa)
            .Include(s => s.Personel)
            .Include(s => s.Kalemler).ThenInclude(k => k.Urun)
            .Include(s => s.Odemeler);

    /// <summary>Düzenlenecek siparişi getirir; yoksa ya da kapalıysa anlamlı hata verir.</summary>
    private static Siparis AcikSiparisiBul(RestoranDbContext baglam, int siparisId)
    {
        var siparis = TamSorgu(baglam).FirstOrDefault(s => s.Id == siparisId)
                      ?? throw new KayitBulunamadiException("Sipariş", siparisId);
        if (!siparis.AcikMi)
            throw new IsKuraliException($"Sipariş #{siparisId} kapalı ya da iptal edilmiş; değişiklik yapılamaz.");
        return siparis;
    }

    /// <summary>Siparişi tüm ayrıntılarıyla getirir.</summary>
    public Siparis Getir(int siparisId) =>
        Calistir(baglam => TamSorgu(baglam).AsNoTracking().FirstOrDefault(s => s.Id == siparisId)
                           ?? throw new KayitBulunamadiException("Sipariş", siparisId));

    /// <summary>Masadaki açık siparişi getirir; masa boşsa null döner.</summary>
    public Siparis? AcikSiparisGetir(int masaId) =>
        Calistir(baglam => TamSorgu(baglam).AsNoTracking()
            .FirstOrDefault(s => s.MasaId == masaId && s.Durum == SiparisDurumu.Acik));

    /// <summary>Tüm açık siparişleri açılış saatine göre listeler.</summary>
    public List<Siparis> AcikSiparisleriListele() =>
        Calistir(baglam => TamSorgu(baglam).AsNoTracking()
            .Where(s => s.Durum == SiparisDurumu.Acik)
            .OrderBy(s => s.OlusturmaTarihi)
            .ToList());

    /// <summary>
    /// Masada yeni sipariş açar ve masayı dolu yapar. Masa aktif olmalı ve üzerinde açık sipariş
    /// bulunmamalı; siparişi açan personel aktif olmalıdır.
    /// </summary>
    public Siparis SiparisAc(int masaId, int personelId, string? not = null) =>
        Calistir(baglam =>
        {
            var masa = Bul(new EfDepo<Masa>(baglam), masaId, "Masa");
            if (!masa.AktifMi)
                throw new IsKuraliException($"Masa {masa.MasaNo} pasif; sipariş açılamaz.");

            var siparisDepo = new EfDepo<Siparis>(baglam);
            if (masa.Durum == MasaDurumu.Dolu ||
                siparisDepo.VarMi(s => s.MasaId == masaId && s.Durum == SiparisDurumu.Acik))
                throw new IsKuraliException($"Masa {masa.MasaNo} üzerinde zaten açık bir sipariş var.");

            var personel = Bul(new EfDepo<Personel>(baglam), personelId, "Personel");
            if (!personel.AktifMi)
                throw new IsKuraliException($"{personel.AdSoyad} pasif personel; sipariş açamaz.");

            var siparis = new Siparis { MasaId = masaId, PersonelId = personelId, Not = not };
            siparisDepo.Ekle(siparis);
            masa.Durum = MasaDurumu.Dolu;
            siparisDepo.Kaydet();
            return TamSorgu(baglam).AsNoTracking().First(s => s.Id == siparis.Id);
        });

    /// <summary>
    /// Siparişe ürün ekler. Ürün ve kategorisi satışta olmalıdır; aynı ürün aynı notla
    /// zaten varsa adedi artırılır.
    /// </summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis KalemEkle(int siparisId, int urunId, int adet = 1, string? not = null) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            var urun = new EfDepo<Urun>(baglam).Sorgu().Include(u => u.Kategori)
                           .FirstOrDefault(u => u.Id == urunId)
                       ?? throw new KayitBulunamadiException("Ürün", urunId);
            if (urun.Kategori is { AktifMi: false })
                throw new IsKuraliException($"'{urun.Kategori.Ad}' kategorisi satışta değil.");
            if (adet <= 0)
                throw new DogrulamaException("Adet en az 1 olmalıdır.");

            siparis.KalemEkle(urun, adet, not);
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>Kalemin adedini azaltır; adet sıfıra inerse kalem siparişten çıkarılır.</summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis KalemCikar(int siparisId, int kalemId, int adet = 1) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            var kalem = siparis.Kalemler.FirstOrDefault(k => k.Id == kalemId)
                        ?? throw new KayitBulunamadiException("Sipariş kalemi", kalemId);
            if (adet <= 0)
                throw new DogrulamaException("Çıkarılacak adet en az 1 olmalıdır.");

            siparis.KalemCikar(kalem, adet);
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>Hesaba yüzde indirim uygular (0-50).</summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis IndirimUygula(int siparisId, decimal oran) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            siparis.IndirimOrani = oran;
            if (siparis.OdenenTutar > siparis.GenelToplam)
                throw new IsKuraliException("Bu indirimle hesap, alınan ödemelerin altına düşüyor.");
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>
    /// Siparişi iptal eder ve masayı boşaltır. Ödeme alınmış sipariş iptal edilemez.
    /// </summary>
    public void Iptal(int siparisId) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            if (siparis.Odemeler.Count > 0)
                throw new IsKuraliException("Ödeme alınmış sipariş iptal edilemez.");

            siparis.Durum = SiparisDurumu.Iptal;
            siparis.KapanisTarihi = DateTime.Now;
            MasayiBosalt(siparis);
            baglam.SaveChanges();
        });

    /// <summary>Siparişin masasını boş duruma getirir.</summary>
    private static void MasayiBosalt(Siparis siparis)
    {
        if (siparis.Masa != null)
            siparis.Masa.Durum = MasaDurumu.Bos;
    }
}
