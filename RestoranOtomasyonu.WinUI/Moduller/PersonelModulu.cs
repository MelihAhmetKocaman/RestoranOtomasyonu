using DevExpress.Data;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Formlar;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Personel ekranı: çalışanların listelenmesi, eklenmesi, düzenlenmesi ve işten ayrılanların
/// pasif yapılması. Sipariş açmış personel silinmez; son aktif yönetici silinemez.
/// </summary>
public class PersonelModulu : TanimModulTemel<PersonelModulu.PersonelSatiri>
{
    private readonly PersonelServisi _personelServisi = new();

    /// <summary>Grid satırı.</summary>
    public sealed record PersonelSatiri(int Id, string Ad, bool AktifMi, string Gorev, string? Telefon, DateTime KayitTarihi)
        : ListeSatiri(Id, Ad, AktifMi);

    /// <summary>Sütunları oluşturur.</summary>
    public PersonelModulu() : base("Personel ara...")
    {
        Sutun("Ad", "Ad soyad", 220).SortOrder = ColumnSortOrder.Ascending;
        Sutun("Gorev", "Görev", 120);
        Sutun("Telefon", "Telefon", 140);
        var tarih = Sutun("KayitTarihi", "Kayıt tarihi", 120);
        tarih.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "dd.MM.yyyy";
        Sutun("AktifMi", "Aktif", 60);
    }

    /// <inheritdoc />
    public override string Baslik => "Personel";

    /// <inheritdoc />
    protected override string KayitTuru => "Personel";

    /// <inheritdoc />
    protected override string KullanimNedeni => "sipariş kaydı bulunduğu";

    /// <inheritdoc />
    protected override string SilmeNotu =>
        "Sipariş açmış personel silinmez, pasif yapılır. Sistemde en az bir aktif yönetici kalmalıdır.";

    /// <inheritdoc />
    protected override IEnumerable<PersonelSatiri> SatirlariGetir() =>
        _personelServisi.Listele()
            .Select(p => new PersonelSatiri(p.Id, p.AdSoyad, p.AktifMi, Metinler.RolAdi(p.Rol),
                TelefonBicimle(p.Telefon), p.OlusturmaTarihi));

    /// <inheritdoc />
    protected override int? YeniKayitAc()
    {
        using var form = new PersonelFormu(null);
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.Kayit?.Id : null;
    }

    /// <inheritdoc />
    protected override bool KayitDuzenle(int id)
    {
        using var form = new PersonelFormu(_personelServisi.Getir(id));
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    /// <inheritdoc />
    protected override SilmeSonucu KayitSil(int id) => _personelServisi.Sil(id);

    /// <inheritdoc />
    protected override void KayitAktiflikAyarla(int id, bool aktif) => _personelServisi.AktiflikAyarla(id, aktif);

    /// <summary>05321112233 biçimindeki numarayı 0532 111 22 33 olarak gösterir.</summary>
    private static string? TelefonBicimle(string? telefon) =>
        telefon is { Length: 11 }
            ? $"{telefon[..4]} {telefon[4..7]} {telefon[7..9]} {telefon[9..]}"
            : telefon;
}
