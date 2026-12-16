using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>Personel ekleme ve düzenleme penceresi. Görev Türkçe adlarıyla listeden seçilir.</summary>
public class PersonelFormu : DuzenlemeFormuTemel<Personel>
{
    private readonly PersonelServisi _personelServisi = new();
    private readonly TextEdit _ad = new();
    private readonly TextEdit _soyad = new();
    private readonly TextEdit _telefon = new();
    private readonly ImageComboBoxEdit _rol = new();
    private readonly CheckEdit _aktif = new() { Text = "Çalışıyor (aktif)", Checked = true };

    /// <summary>Pencereyi oluşturur.</summary>
    /// <param name="personel">Düzenlenecek personel; yeni kayıt için null.</param>
    public PersonelFormu(Personel? personel) : base(personel, "Personel", 260)
    {
        _ad.Properties.MaxLength = 50;
        _soyad.Properties.MaxLength = 50;
        _telefon.Properties.MaxLength = 16;
        _telefon.Properties.NullValuePrompt = "05XX XXX XX XX";

        foreach (var rol in Enum.GetValues<PersonelRolu>())
            _rol.Properties.Items.Add(new ImageComboBoxItem(Metinler.RolAdi(rol), rol));
        _rol.EditValue = PersonelRolu.Garson;
    }

    /// <inheritdoc />
    protected override void AlanlariOlustur()
    {
        Alan("Ad", _ad, zorunlu: true);
        Alan("Soyad", _soyad, zorunlu: true);
        Alan("Telefon", _telefon);
        Alan("Görev", _rol, zorunlu: true);
        Alan(" ", _aktif);
    }

    /// <inheritdoc />
    protected override void Doldur(Personel kayit)
    {
        _ad.Text = kayit.Ad;
        _soyad.Text = kayit.Soyad;
        _telefon.Text = kayit.Telefon;
        _rol.EditValue = kayit.Rol;
        _aktif.Checked = kayit.AktifMi;
    }

    /// <inheritdoc />
    protected override Personel FormdanOku()
    {
        var personel = new Personel { Id = KayitId, AktifMi = _aktif.Checked };
        Aktar(_ad, () => personel.Ad = _ad.Text);
        Aktar(_soyad, () => personel.Soyad = _soyad.Text);
        Aktar(_telefon, () => personel.Telefon = _telefon.Text);
        Aktar(_rol, () => personel.Rol = _rol.EditValue is PersonelRolu rol
            ? rol
            : throw new ArgumentException("Görev seçilmelidir."));
        return personel;
    }

    /// <inheritdoc />
    protected override Personel ServiseKaydet(Personel kayit) => _personelServisi.Kaydet(kayit);
}
