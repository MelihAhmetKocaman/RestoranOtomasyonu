using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>Siparişe toplu eklenecek bir ürün satırı.</summary>
/// <param name="UrunId">Eklenecek ürün.</param>
/// <param name="Adet">Adet (1-99).</param>
/// <param name="Not">Mutfak notu (isteğe bağlı).</param>
public sealed record YeniKalem(int UrunId, int Adet, string? Not = null);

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
            var siparis = YeniSiparisHazirla(baglam, masaId, personelId, not);
            baglam.SaveChanges();
            return TamSorgu(baglam).AsNoTracking().First(s => s.Id == siparis.Id);
        });

    /// <summary>
    /// Kuralları kontrol edip yeni siparişi bağlama ekler ve masayı dolu yapar; kaydetmeyi çağırana bırakır.
    /// Böylece sipariş açma ve ilk kalemlerin eklenmesi tek kayıtta (hep birlikte ya da hiç) yapılabilir.
    /// </summary>
    private static Siparis YeniSiparisHazirla(RestoranDbContext baglam, int masaId, int personelId, string? not)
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

        var siparis = new Siparis { MasaId = masaId, Masa = masa, PersonelId = personelId, Not = not };
        siparisDepo.Ekle(siparis);
        masa.Durum = MasaDurumu.Dolu;
        return siparis;
    }

    /// <summary>
    /// Birden çok ürünü tek seferde masaya ekler (yapay zekâ asistanının onaylanan önerisi için).
    /// Masada açık sipariş varsa ona eklenir, yoksa verilen garsonla yeni sipariş açılır.
    /// Kalemlerden biri eklenemezse hiçbiri eklenmez ve sipariş açılmaz.
    /// </summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis KalemleriEkle(int masaId, int personelId, IReadOnlyCollection<YeniKalem> kalemler)
    {
        ArgumentNullException.ThrowIfNull(kalemler);
        if (kalemler.Count == 0)
            throw new DogrulamaException("Eklenecek ürün yok.");

        return Calistir(baglam =>
        {
            var siparis = TamSorgu(baglam).FirstOrDefault(s => s.MasaId == masaId && s.Durum == SiparisDurumu.Acik)
                          ?? YeniSiparisHazirla(baglam, masaId, personelId, null);

            var urunDepo = new EfDepo<Urun>(baglam);
            foreach (var yeni in kalemler)
            {
                if (yeni.Adet <= 0 || yeni.Adet > SiparisKalemi.EnFazlaAdet)
                    throw new DogrulamaException($"Adet 1 ile {SiparisKalemi.EnFazlaAdet} arasında olmalıdır.");
                var urun = urunDepo.Sorgu().Include(u => u.Kategori).FirstOrDefault(u => u.Id == yeni.UrunId)
                           ?? throw new KayitBulunamadiException("Ürün", yeni.UrunId);
                if (urun.Kategori is { AktifMi: false })
                    throw new IsKuraliException($"'{urun.Kategori.Ad}' kategorisi satışta değil.");
                siparis.KalemEkle(urun, yeni.Adet, yeni.Not);
            }

            baglam.SaveChanges();
            return TamSorgu(baglam).AsNoTracking().First(s => s.Id == siparis.Id);
        });
    }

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

    /// <summary>
    /// Kalemin adedini doğrudan verilen değere ayarlar (sipariş ekranındaki adet kutusu için).
    /// Yeni adet 0 ise kalem siparişten çıkarılır.
    /// </summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis KalemAdediAyarla(int siparisId, int kalemId, int yeniAdet) =>
        Calistir(baglam =>
        {
            if (yeniAdet < 0 || yeniAdet > SiparisKalemi.EnFazlaAdet)
                throw new DogrulamaException($"Adet 0 ile {SiparisKalemi.EnFazlaAdet} arasında olmalıdır.");

            var siparis = AcikSiparisiBul(baglam, siparisId);
            var kalem = siparis.Kalemler.FirstOrDefault(k => k.Id == kalemId)
                        ?? throw new KayitBulunamadiException("Sipariş kalemi", kalemId);

            if (yeniAdet == 0)
                siparis.KalemCikar(kalem, kalem.Adet);
            else
                kalem.Adet = yeniAdet;

            if (siparis.OdenenTutar > siparis.GenelToplam)
                throw new IsKuraliException("Bu değişiklikle hesap, alınan ödemelerin altına düşüyor.");
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>Kaleme mutfak notu yazar ya da notu siler (boş metin).</summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis KalemNotuDegistir(int siparisId, int kalemId, string? not) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            var kalem = siparis.Kalemler.FirstOrDefault(k => k.Id == kalemId)
                        ?? throw new KayitBulunamadiException("Sipariş kalemi", kalemId);
            kalem.Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim();
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>Siparişle ilgilenen garsonu değiştirir. Yeni personel aktif olmalıdır.</summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis GarsonDegistir(int siparisId, int personelId) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            var personel = Bul(new EfDepo<Personel>(baglam), personelId, "Personel");
            if (!personel.AktifMi)
                throw new IsKuraliException($"{personel.AdSoyad} pasif personel; siparişe atanamaz.");

            siparis.PersonelId = personel.Id;
            siparis.Personel = personel;
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>Siparişin genel notunu günceller (boş metin notu siler).</summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis NotGuncelle(int siparisId, string? not) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            siparis.Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim();
            baglam.SaveChanges();
            return siparis;
        });

    /// <summary>
    /// Açık siparişi başka bir masaya taşır: eski masa boşalır, yeni masa dolu olur.
    /// Yeni masa aktif olmalı ve üzerinde açık sipariş bulunmamalıdır.
    /// </summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis MasaDegistir(int siparisId, int yeniMasaId) =>
        Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            if (siparis.MasaId == yeniMasaId)
                return siparis;

            var yeniMasa = Bul(new EfDepo<Masa>(baglam), yeniMasaId, "Masa");
            if (!yeniMasa.AktifMi)
                throw new IsKuraliException($"Masa {yeniMasa.MasaNo} pasif; sipariş taşınamaz.");
            if (yeniMasa.Durum == MasaDurumu.Dolu)
                throw new IsKuraliException($"Masa {yeniMasa.MasaNo} dolu; sipariş taşınamaz.");

            MasayiBosalt(siparis);
            siparis.MasaId = yeniMasa.Id;
            siparis.Masa = yeniMasa;
            yeniMasa.Durum = MasaDurumu.Dolu;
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
