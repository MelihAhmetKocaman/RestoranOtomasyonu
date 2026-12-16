using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>Kategori ekleme ve düzenleme penceresi.</summary>
public class KategoriFormu : DuzenlemeFormuTemel<Kategori>
{
    private readonly MenuServisi _menuServisi = new();
    private readonly TextEdit _ad = new();
    private readonly MemoEdit _aciklama = new();
    private readonly SpinEdit _siraNo = new();
    private readonly CheckEdit _aktif = new() { Text = "Menüde göster", Checked = true };

    /// <summary>Pencereyi oluşturur.</summary>
    /// <param name="kategori">Düzenlenecek kategori; yeni kayıt için null.</param>
    /// <param name="onerilenSiraNo">Yeni kategoride sıra numarası alanına yazılacak değer.</param>
    public KategoriFormu(Kategori? kategori, int onerilenSiraNo = 0) : base(kategori, "Kategori", 260)
    {
        _ad.Properties.MaxLength = 50;
        _ad.Properties.NullValuePrompt = "Ör. Tatlılar";
        _aciklama.Properties.MaxLength = 200;
        _siraNo.Properties.IsFloatValue = false;
        _siraNo.Properties.MinValue = 0;
        _siraNo.Properties.MaxValue = 999;
        _siraNo.Value = onerilenSiraNo;
    }

    /// <inheritdoc />
    protected override void AlanlariOlustur()
    {
        Alan("Kategori adı", _ad, zorunlu: true);
        Alan("Açıklama", _aciklama, yukseklik: 64);
        Alan("Menü sırası", _siraNo);
        Alan(" ", _aktif);
    }

    /// <inheritdoc />
    protected override void Doldur(Kategori kayit)
    {
        _ad.Text = kayit.Ad;
        _aciklama.Text = kayit.Aciklama;
        _siraNo.Value = kayit.SiraNo;
        _aktif.Checked = kayit.AktifMi;
    }

    /// <inheritdoc />
    protected override Kategori FormdanOku()
    {
        var kategori = new Kategori { Id = KayitId, AktifMi = _aktif.Checked };
        Aktar(_ad, () => kategori.Ad = _ad.Text);
        Aktar(_aciklama, () => kategori.Aciklama = _aciklama.Text);
        Aktar(_siraNo, () => kategori.SiraNo = (int)_siraNo.Value);
        return kategori;
    }

    /// <inheritdoc />
    protected override Kategori ServiseKaydet(Kategori kayit) => _menuServisi.KategoriKaydet(kayit);
}
