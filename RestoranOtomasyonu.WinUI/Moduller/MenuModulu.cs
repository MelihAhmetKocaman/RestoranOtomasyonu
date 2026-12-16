using DevExpress.Utils;
using DevExpress.XtraGrid;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Formlar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Menüdeki ürünleri kategoriye göre gruplanmış bir DevExpress GridControl'de listeler ve
/// ürün ekleme, düzenleme, silme, satıştan kaldırma işlemlerini sunar. Siparişlerde geçmiş
/// ürün silinmez, pasif yapılır; böylece geçmiş siparişler ve raporlar bozulmaz.
/// </summary>
public class MenuModulu : TanimModulTemel<MenuModulu.UrunSatiri>
{
    private readonly MenuServisi _menuServisi = new();

    /// <summary>Grid satırı: ürünün ekranda gereken alanları.</summary>
    /// <param name="KategoriId">Yeni ürün eklenirken önerilecek kategori için tutulur.</param>
    /// <param name="KategoriSira">Grupların menü sırasıyla dizilmesi için kategorinin sıra numarası.</param>
    /// <param name="Kategori">Gruplama başlığı; kategori pasifse belirtilir.</param>
    /// <param name="Satista">Ürün ve kategorisi aktifse true (siparişe eklenebilir).</param>
    public sealed record UrunSatiri(int Id, string Ad, bool AktifMi, int KategoriId, int KategoriSira, string Kategori,
        string? Aciklama, decimal Fiyat, bool Satista) : ListeSatiri(Id, Ad, AktifMi);

    /// <summary>Sütunları oluşturur.</summary>
    public MenuModulu() : base("Ürün ara...")
    {
        var kategori = Sutun("Kategori", "Kategori");
        kategori.GroupIndex = 0;
        // Gruplar alfabetik değil, kategorilerin menü sırasına göre dizilir.
        kategori.SortMode = ColumnSortMode.Custom;
        Gorunum.CustomColumnSort += (_, e) =>
        {
            if (e.Column != kategori)
                return;
            var sira1 = (int)Gorunum.GetListSourceRowCellValue(e.ListSourceRowIndex1, "KategoriSira");
            var sira2 = (int)Gorunum.GetListSourceRowCellValue(e.ListSourceRowIndex2, "KategoriSira");
            e.Result = sira1 != sira2 ? sira1.CompareTo(sira2) : Comparer<object>.Default.Compare(e.Value1, e.Value2);
            e.Handled = true;
        };

        Sutun("Ad", "Ürün", 220);
        Sutun("Aciklama", "Açıklama", 340);
        var fiyat = Sutun("Fiyat", "Fiyat (₺)", 100);
        fiyat.DisplayFormat.FormatType = FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "N2";
        Sutun("Satista", "Satışta", 70);
    }

    /// <inheritdoc />
    public override string Baslik => "Menü";

    /// <inheritdoc />
    protected override string KayitTuru => "Ürün";

    /// <inheritdoc />
    protected override string KullanimNedeni => "geçmiş siparişlerde yer aldığı";

    /// <inheritdoc />
    protected override string SilmeNotu => "Siparişlerde geçmiş ürün silinmez, satıştan kaldırılır (pasif yapılır).";

    /// <inheritdoc />
    protected override IEnumerable<UrunSatiri> SatirlariGetir() =>
        _menuServisi.UrunleriListele()
            .Select(u => new UrunSatiri(
                u.Id, u.Ad, u.AktifMi, u.KategoriId, u.Kategori?.SiraNo ?? 0,
                u.Kategori is null ? "-" : u.Kategori.AktifMi ? u.Kategori.Ad : u.Kategori.Ad + " (pasif kategori)",
                u.Aciklama, u.Fiyat,
                u.AktifMi && u.Kategori?.AktifMi != false));

    /// <inheritdoc />
    protected override int? YeniKayitAc()
    {
        // Seçili ürünün kategorisi yeni ürün için önerilir.
        using var form = new UrunFormu(null, SeciliSatir?.KategoriId);
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.Kayit?.Id : null;
    }

    /// <inheritdoc />
    protected override bool KayitDuzenle(int id)
    {
        using var form = new UrunFormu(_menuServisi.UrunGetir(id));
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    /// <inheritdoc />
    protected override SilmeSonucu KayitSil(int id) => _menuServisi.UrunSil(id);

    /// <inheritdoc />
    protected override void KayitAktiflikAyarla(int id, bool aktif) => _menuServisi.UrunAktiflikAyarla(id, aktif);
}
