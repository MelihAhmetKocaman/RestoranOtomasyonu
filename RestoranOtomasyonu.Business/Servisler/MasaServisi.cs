using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Masa yönetimi: listeleme, ekleme/güncelleme, silme/pasif yapma ve rezervasyon durumu.
/// </summary>
public class MasaServisi : ServisTemel
{
    /// <summary>Servisi oluşturur.</summary>
    public MasaServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    /// <summary>Masaları numara sırasıyla listeler.</summary>
    /// <param name="sadeceAktifler">true ise pasif masalar listelenmez.</param>
    public List<Masa> Listele(bool sadeceAktifler = false) =>
        Calistir(baglam => new EfDepo<Masa>(baglam).Sorgu()
            .AsNoTracking()
            .Where(m => !sadeceAktifler || m.AktifMi)
            .OrderBy(m => m.MasaNo)
            .ToList());

    /// <summary>Tek bir masayı getirir.</summary>
    public Masa Getir(int id) => Calistir(baglam => Bul(new EfDepo<Masa>(baglam), id, "Masa"));

    /// <summary>
    /// Masayı kaydeder (Id 0 ise ekler, değilse günceller). Masa numarası benzersiz olmalıdır;
    /// üzerinde açık sipariş olan masa pasif yapılamaz.
    /// </summary>
    /// <returns>Veritabanındaki güncel kayıt.</returns>
    public Masa Kaydet(Masa masa)
    {
        ArgumentNullException.ThrowIfNull(masa);
        return Calistir(baglam =>
        {
            var depo = new EfDepo<Masa>(baglam);
            var no = masa.MasaNo;
            if (depo.VarMi(m => m.MasaNo == no && m.Id != masa.Id))
                throw new IsKuraliException($"{no} numaralı bir masa zaten var.");

            Masa kayit;
            if (masa.Id == 0)
            {
                kayit = masa;
                kayit.Durum = MasaDurumu.Bos;
                depo.Ekle(kayit);
            }
            else
            {
                kayit = Bul(depo, masa.Id, "Masa");
                if (!masa.AktifMi && kayit.Durum == MasaDurumu.Dolu)
                    throw new IsKuraliException($"Masa {kayit.MasaNo} dolu; hesap kapanmadan pasif yapılamaz.");
                kayit.MasaNo = masa.MasaNo;
                kayit.Kapasite = masa.Kapasite;
                kayit.Bolum = masa.Bolum;
                kayit.AktifMi = masa.AktifMi;
            }
            depo.Kaydet();
            return kayit;
        });
    }

    /// <summary>
    /// Masayı siler. Dolu masa silinemez; geçmiş siparişi olan masa silinmez, pasif yapılır.
    /// </summary>
    public SilmeSonucu Sil(int id) =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<Masa>(baglam);
            var masa = Bul(depo, id, "Masa");
            if (masa.Durum == MasaDurumu.Dolu)
                throw new IsKuraliException($"Masa {masa.MasaNo} dolu; önce hesabı kapatın.");

            if (new EfDepo<Siparis>(baglam).VarMi(s => s.MasaId == id))
            {
                masa.AktifMi = false;
                depo.Kaydet();
                return SilmeSonucu.PasifYapildi;
            }

            depo.Sil(masa);
            depo.Kaydet();
            return SilmeSonucu.Silindi;
        });

    /// <summary>
    /// Masayı rezerve eder ya da rezervasyonu kaldırır. Yalnızca boş ve aktif masa rezerve edilebilir.
    /// </summary>
    public void RezervasyonAyarla(int id, bool rezerve) =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<Masa>(baglam);
            var masa = Bul(depo, id, "Masa");

            if (rezerve)
            {
                if (!masa.AktifMi)
                    throw new IsKuraliException($"Masa {masa.MasaNo} pasif; rezerve edilemez.");
                if (masa.Durum == MasaDurumu.Dolu)
                    throw new IsKuraliException($"Masa {masa.MasaNo} dolu; rezerve edilemez.");
                masa.Durum = MasaDurumu.Rezerve;
            }
            else if (masa.Durum == MasaDurumu.Rezerve)
            {
                masa.Durum = MasaDurumu.Bos;
            }
            depo.Kaydet();
        });

    /// <summary>Masayı aktif ya da pasif yapar. Dolu masa pasif yapılamaz.</summary>
    public void AktiflikAyarla(int id, bool aktif)
    {
        if (!aktif && Getir(id).Durum == MasaDurumu.Dolu)
            throw new IsKuraliException("Dolu masa hesap kapanmadan pasif yapılamaz.");
        AktiflikAyarla<Masa>(id, aktif, "Masa");
    }
}
