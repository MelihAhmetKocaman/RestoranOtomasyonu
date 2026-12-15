using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.DataAccess.Depolar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Personel yönetimi. Sistemde her zaman en az bir aktif yönetici kalması gerekir.
/// </summary>
public class PersonelServisi : ServisTemel
{
    /// <summary>Servisi oluşturur.</summary>
    public PersonelServisi(Func<RestoranDbContext>? baglamUretici = null) : base(baglamUretici)
    {
    }

    /// <summary>Personeli ad-soyad sırasıyla listeler.</summary>
    /// <param name="rol">Verilirse yalnızca o roldeki personel gelir.</param>
    /// <param name="sadeceAktifler">true ise pasif personel listelenmez.</param>
    public List<Personel> Listele(PersonelRolu? rol = null, bool sadeceAktifler = false) =>
        Calistir(baglam => new EfDepo<Personel>(baglam).Sorgu()
            .AsNoTracking()
            .Where(p => rol == null || p.Rol == rol)
            .Where(p => !sadeceAktifler || p.AktifMi)
            .OrderBy(p => p.Ad).ThenBy(p => p.Soyad)
            .ToList());

    /// <summary>Sipariş açabilecek aktif garsonları listeler.</summary>
    public List<Personel> GarsonlariListele() => Listele(PersonelRolu.Garson, sadeceAktifler: true);

    /// <summary>Tek bir personeli getirir.</summary>
    public Personel Getir(int id) => Calistir(baglam => Bul(new EfDepo<Personel>(baglam), id, "Personel"));

    /// <summary>
    /// Personeli kaydeder (Id 0 ise ekler, değilse günceller). Telefon numarası başka bir
    /// personelde kayıtlı olamaz; son aktif yönetici başka role alınamaz ya da pasif yapılamaz.
    /// </summary>
    /// <returns>Veritabanındaki güncel kayıt.</returns>
    public Personel Kaydet(Personel personel)
    {
        ArgumentNullException.ThrowIfNull(personel);
        return Calistir(baglam =>
        {
            var depo = new EfDepo<Personel>(baglam);
            var telefon = personel.Telefon;
            if (telefon != null && depo.VarMi(p => p.Telefon == telefon && p.Id != personel.Id))
                throw new IsKuraliException($"{telefon} numarası başka bir personelde kayıtlı.");

            Personel kayit;
            if (personel.Id == 0)
            {
                kayit = personel;
                depo.Ekle(kayit);
            }
            else
            {
                kayit = Bul(depo, personel.Id, "Personel");
                var yoneticiliktenCikiyor = kayit.Rol == PersonelRolu.Yonetici && kayit.AktifMi &&
                                            (personel.Rol != PersonelRolu.Yonetici || !personel.AktifMi);
                if (yoneticiliktenCikiyor)
                    SonYoneticiKontrolu(depo, kayit.Id);

                kayit.Ad = personel.Ad;
                kayit.Soyad = personel.Soyad;
                kayit.Telefon = personel.Telefon;
                kayit.Rol = personel.Rol;
                kayit.AktifMi = personel.AktifMi;
            }
            depo.Kaydet();
            return kayit;
        });
    }

    /// <summary>
    /// Personeli siler. Sipariş açmış personel silinmez, pasif yapılır. Son aktif yönetici silinemez.
    /// </summary>
    public SilmeSonucu Sil(int id) =>
        Calistir(baglam =>
        {
            var depo = new EfDepo<Personel>(baglam);
            var personel = Bul(depo, id, "Personel");
            if (personel.Rol == PersonelRolu.Yonetici && personel.AktifMi)
                SonYoneticiKontrolu(depo, id);

            if (new EfDepo<Siparis>(baglam).VarMi(s => s.PersonelId == id))
            {
                personel.AktifMi = false;
                depo.Kaydet();
                return SilmeSonucu.PasifYapildi;
            }

            depo.Sil(personel);
            depo.Kaydet();
            return SilmeSonucu.Silindi;
        });

    /// <summary>Personeli aktif ya da pasif yapar. Son aktif yönetici pasif yapılamaz.</summary>
    public void AktiflikAyarla(int id, bool aktif)
    {
        if (!aktif)
        {
            Calistir(baglam =>
            {
                var depo = new EfDepo<Personel>(baglam);
                var personel = Bul(depo, id, "Personel");
                if (personel.Rol == PersonelRolu.Yonetici && personel.AktifMi)
                    SonYoneticiKontrolu(depo, id);
            });
        }
        AktiflikAyarla<Personel>(id, aktif, "Personel");
    }

    /// <summary>Verilen kişi dışında aktif yönetici yoksa işlemi durdurur.</summary>
    private static void SonYoneticiKontrolu(IDepo<Personel> depo, int haricId)
    {
        if (!depo.VarMi(p => p.Rol == PersonelRolu.Yonetici && p.AktifMi && p.Id != haricId))
            throw new IsKuraliException("Sistemde en az bir aktif yönetici kalmalıdır.");
    }
}
