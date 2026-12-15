using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Menü yönetimi: kategori ve ürünlerin listelenmesi, eklenmesi, güncellenmesi, silinmesi/pasif yapılması.
/// </summary>
public class MenuServisi : ServisTemel
{
    /// <summary>Servisi oluşturur.</summary>
    public MenuServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    #region Kategoriler

    /// <summary>Kategorileri menü sırasına göre listeler.</summary>
    /// <param name="sadeceAktifler">true ise pasif kategoriler listelenmez.</param>
    public List<Kategori> KategorileriListele(bool sadeceAktifler = false) =>
        Calistir(baglam => new EfDepo<Kategori>(baglam).Sorgu()
            .AsNoTracking()
            .Where(k => !sadeceAktifler || k.AktifMi)
            .OrderBy(k => k.SiraNo).ThenBy(k => k.Ad)
            .ToList());

    /// <summary>Tek bir kategoriyi getirir.</summary>
    public Kategori KategoriGetir(int id) =>
        Calistir(baglam => Bul(new EfDepo<Kategori>(baglam), id, "Kategori"));

    /// <summary>
    /// Kategoriyi kaydeder: Id 0 ise yeni kayıt eklenir, değilse mevcut kayıt güncellenir.
    /// Aynı adda ikinci bir kategori açılamaz.
    /// </summary>
    /// <returns>Veritabanındaki güncel kayıt.</returns>
    public Kategori KategoriKaydet(Kategori kategori)
    {
        ArgumentNullException.ThrowIfNull(kategori);
        return Calistir(baglam =>
        {
            var depo = new EfDepo<Kategori>(baglam);
            var ad = kategori.Ad;
            if (depo.VarMi(k => k.Ad == ad && k.Id != kategori.Id))
                throw new IsKuraliException($"'{ad}' adında bir kategori zaten var.");

            Kategori kayit;
            if (kategori.Id == 0)
            {
                kayit = kategori;
                depo.Ekle(kayit);
            }
            else
            {
                kayit = Bul(depo, kategori.Id, "Kategori");
                kayit.Ad = kategori.Ad;
                kayit.Aciklama = kategori.Aciklama;
                kayit.SiraNo = kategori.SiraNo;
                kayit.AktifMi = kategori.AktifMi;
            }
            depo.Kaydet();
            return kayit;
        });
    }

    /// <summary>
    /// Kategoriyi siler. İçinde ürün olan kategori silinmez, pasif yapılır.
    /// </summary>
    public SilmeSonucu KategoriSil(int id) =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<Kategori>(baglam);
            var kategori = Bul(depo, id, "Kategori");

            if (new EfDepo<Urun>(baglam).VarMi(u => u.KategoriId == id))
            {
                kategori.AktifMi = false;
                depo.Kaydet();
                return SilmeSonucu.PasifYapildi;
            }

            depo.Sil(kategori);
            depo.Kaydet();
            return SilmeSonucu.Silindi;
        });

    /// <summary>Kategoriyi aktif ya da pasif yapar.</summary>
    public void KategoriAktiflikAyarla(int id, bool aktif) => AktiflikAyarla<Kategori>(id, aktif, "Kategori");

    #endregion

    #region Ürünler

    /// <summary>Ürünleri kategorisiyle birlikte listeler.</summary>
    /// <param name="kategoriId">Verilirse yalnızca o kategorinin ürünleri gelir.</param>
    /// <param name="sadeceAktifler">true ise yalnızca satıştaki (kendisi ve kategorisi aktif) ürünler gelir.</param>
    public List<Urun> UrunleriListele(int? kategoriId = null, bool sadeceAktifler = false) =>
        Calistir(baglam => new EfDepo<Urun>(baglam).Sorgu()
            .AsNoTracking()
            .Include(u => u.Kategori)
            .Where(u => kategoriId == null || u.KategoriId == kategoriId)
            .Where(u => !sadeceAktifler || (u.AktifMi && u.Kategori!.AktifMi))
            .OrderBy(u => u.Kategori!.SiraNo).ThenBy(u => u.Ad)
            .ToList());

    /// <summary>Tek bir ürünü kategorisiyle getirir.</summary>
    public Urun UrunGetir(int id) =>
        Calistir(baglam => new EfDepo<Urun>(baglam).Sorgu()
            .Include(u => u.Kategori)
            .FirstOrDefault(u => u.Id == id) ?? throw new KayitBulunamadiException("Ürün", id));

    /// <summary>
    /// Ürünü kaydeder (Id 0 ise ekler, değilse günceller). Kategori var olmalı; pasif kategoriye
    /// yeni ürün eklenemez; aynı kategoride aynı adla iki ürün olamaz.
    /// </summary>
    /// <returns>Veritabanındaki güncel kayıt.</returns>
    public Urun UrunKaydet(Urun urun)
    {
        ArgumentNullException.ThrowIfNull(urun);
        return Calistir(baglam =>
        {
            var depo = new EfDepo<Urun>(baglam);
            var kategori = Bul(new EfDepo<Kategori>(baglam), urun.KategoriId, "Kategori");
            if (urun.Id == 0 && !kategori.AktifMi)
                throw new IsKuraliException($"'{kategori.Ad}' kategorisi pasif olduğu için yeni ürün eklenemez.");

            var ad = urun.Ad;
            if (depo.VarMi(u => u.KategoriId == urun.KategoriId && u.Ad == ad && u.Id != urun.Id))
                throw new IsKuraliException($"'{kategori.Ad}' kategorisinde '{ad}' adında bir ürün zaten var.");

            Urun kayit;
            if (urun.Id == 0)
            {
                kayit = urun;
                kayit.Kategori = null; // Kategori nesnesi yeniden eklenmeye çalışılmasın.
                depo.Ekle(kayit);
            }
            else
            {
                kayit = Bul(depo, urun.Id, "Ürün");
                kayit.Ad = urun.Ad;
                kayit.Aciklama = urun.Aciklama;
                kayit.Fiyat = urun.Fiyat;
                kayit.KategoriId = urun.KategoriId;
                kayit.AktifMi = urun.AktifMi;
            }
            depo.Kaydet();
            kayit.Kategori = kategori;
            return kayit;
        });
    }

    /// <summary>
    /// Ürünü siler. Siparişlerde geçmiş ürün raporları bozmamak için silinmez, pasif yapılır.
    /// </summary>
    public SilmeSonucu UrunSil(int id) =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<Urun>(baglam);
            var urun = Bul(depo, id, "Ürün");

            if (new EfDepo<SiparisKalemi>(baglam).VarMi(k => k.UrunId == id))
            {
                urun.AktifMi = false;
                depo.Kaydet();
                return SilmeSonucu.PasifYapildi;
            }

            depo.Sil(urun);
            depo.Kaydet();
            return SilmeSonucu.Silindi;
        });

    /// <summary>Ürünü satışa açar ya da satıştan kaldırır.</summary>
    public void UrunAktiflikAyarla(int id, bool aktif) => AktiflikAyarla<Urun>(id, aktif, "Ürün");

    #endregion
}
