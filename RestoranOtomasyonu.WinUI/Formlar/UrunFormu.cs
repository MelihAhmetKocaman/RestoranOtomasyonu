using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>Ürün ekleme ve düzenleme penceresi. Kategori açılır listeden seçilir.</summary>
public class UrunFormu : DuzenlemeFormuTemel<Urun>
{
    private readonly MenuServisi _menuServisi = new();
    private readonly LookUpEdit _kategori = new();
    private readonly TextEdit _ad = new();
    private readonly MemoEdit _aciklama = new();
    private readonly SpinEdit _fiyat = new();
    private readonly CheckEdit _aktif = new() { Text = "Satışta", Checked = true };

    /// <summary>Pencereyi oluşturur.</summary>
    /// <param name="urun">Düzenlenecek ürün; yeni kayıt için null.</param>
    /// <param name="varsayilanKategoriId">Yeni üründe önceden seçilecek kategori.</param>
    public UrunFormu(Urun? urun, int? varsayilanKategoriId = null) : base(urun, "Ürün", 300)
    {
        // Yalnızca aktif kategoriler seçilebilir; düzenlenen ürünün kategorisi pasifse o da listede kalır.
        var kategoriler = _menuServisi.KategorileriListele()
            .Where(k => k.AktifMi || k.Id == urun?.KategoriId)
            .Select(k => new { k.Id, Ad = k.AktifMi ? k.Ad : k.Ad + " (pasif)" })
            .ToList();

        _kategori.Properties.DataSource = kategoriler;
        _kategori.Properties.DisplayMember = "Ad";
        _kategori.Properties.ValueMember = "Id";
        _kategori.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Kategori"));
        _kategori.Properties.ShowHeader = false;
        _kategori.Properties.ShowFooter = false;
        _kategori.Properties.NullText = "Kategori seçin";
        _kategori.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
        if (urun is null && varsayilanKategoriId is int kategoriId && kategoriler.Any(k => k.Id == kategoriId))
            _kategori.EditValue = kategoriId;

        _ad.Properties.MaxLength = 100;
        _ad.Properties.NullValuePrompt = "Ör. Mercimek Çorbası";
        _aciklama.Properties.MaxLength = 250;

        _fiyat.Properties.IsFloatValue = true;
        _fiyat.Properties.Increment = 5;
        _fiyat.Properties.DisplayFormat.FormatType = FormatType.Numeric;
        _fiyat.Properties.DisplayFormat.FormatString = "N2";
        _fiyat.Properties.EditFormat.FormatType = FormatType.Numeric;
        _fiyat.Properties.EditFormat.FormatString = "N2";
    }

    /// <inheritdoc />
    protected override void AlanlariOlustur()
    {
        Alan("Kategori", _kategori, zorunlu: true);
        Alan("Ürün adı", _ad, zorunlu: true);
        Alan("Açıklama", _aciklama, yukseklik: 64);
        Alan("Fiyat (₺)", _fiyat, zorunlu: true);
        Alan(" ", _aktif);
    }

    /// <inheritdoc />
    protected override void Doldur(Urun kayit)
    {
        _kategori.EditValue = kayit.KategoriId;
        _ad.Text = kayit.Ad;
        _aciklama.Text = kayit.Aciklama;
        _fiyat.Value = kayit.Fiyat;
        _aktif.Checked = kayit.AktifMi;
    }

    /// <inheritdoc />
    protected override Urun FormdanOku()
    {
        var urun = new Urun { Id = KayitId, AktifMi = _aktif.Checked };
        Aktar(_kategori, () => urun.KategoriId = _kategori.EditValue is int id ? id : 0);
        Aktar(_ad, () => urun.Ad = _ad.Text);
        Aktar(_aciklama, () => urun.Aciklama = _aciklama.Text);
        Aktar(_fiyat, () => urun.Fiyat = _fiyat.Value);
        return urun;
    }

    /// <inheritdoc />
    protected override Urun ServiseKaydet(Urun kayit) => _menuServisi.UrunKaydet(kayit);
}
