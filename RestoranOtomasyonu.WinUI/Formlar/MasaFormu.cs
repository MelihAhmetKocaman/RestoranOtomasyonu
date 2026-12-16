using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>Masa ekleme ve düzenleme penceresi.</summary>
public class MasaFormu : DuzenlemeFormuTemel<Masa>
{
    private static readonly string[] VarsayilanBolumler = { "Salon", "Bahçe", "Teras" };

    private readonly MasaServisi _masaServisi = new();
    private readonly SpinEdit _masaNo = new();
    private readonly SpinEdit _kapasite = new();
    private readonly ComboBoxEdit _bolum = new();
    private readonly CheckEdit _aktif = new() { Text = "Masa planında göster", Checked = true };
    private readonly LabelControl _durum = new();

    /// <summary>Pencereyi oluşturur.</summary>
    /// <param name="masa">Düzenlenecek masa; yeni kayıt için null.</param>
    /// <param name="onerilenNo">Yeni masada numara alanına yazılacak değer.</param>
    /// <param name="bolumler">Açılır listede önerilecek mevcut bölümler.</param>
    public MasaFormu(Masa? masa, int onerilenNo = 1, IEnumerable<string>? bolumler = null) : base(masa, "Masa", 250)
    {
        _masaNo.Properties.IsFloatValue = false;
        _masaNo.Value = onerilenNo;
        _kapasite.Properties.IsFloatValue = false;
        _kapasite.Value = 4;

        // Liste yalnızca öneridir; kullanıcı yeni bir bölüm adı da yazabilir.
        _bolum.Properties.Items.AddRange(VarsayilanBolumler.Concat(bolumler ?? []).Distinct().ToArray());
        _bolum.Properties.MaxLength = 30;
        _bolum.Text = "Salon";

        _durum.Text = masa is null ? "Boş (yeni masa)" : Metinler.DurumAdi(masa.Durum);
    }

    /// <inheritdoc />
    protected override void AlanlariOlustur()
    {
        Alan("Masa numarası", _masaNo, zorunlu: true);
        Alan("Kapasite (kişi)", _kapasite, zorunlu: true);
        Alan("Bölüm", _bolum, zorunlu: true);
        Alan("Durum", _durum);
        Alan(" ", _aktif);
    }

    /// <inheritdoc />
    protected override void Doldur(Masa kayit)
    {
        _masaNo.Value = kayit.MasaNo;
        _kapasite.Value = kayit.Kapasite;
        _bolum.Text = kayit.Bolum;
        _aktif.Checked = kayit.AktifMi;
    }

    /// <inheritdoc />
    protected override Masa FormdanOku()
    {
        var masa = new Masa { Id = KayitId, AktifMi = _aktif.Checked };
        Aktar(_masaNo, () => masa.MasaNo = (int)_masaNo.Value);
        Aktar(_kapasite, () => masa.Kapasite = (int)_kapasite.Value);
        Aktar(_bolum, () => masa.Bolum = _bolum.Text);
        return masa;
    }

    /// <inheritdoc />
    protected override Masa ServiseKaydet(Masa kayit) => _masaServisi.Kaydet(kayit);
}
