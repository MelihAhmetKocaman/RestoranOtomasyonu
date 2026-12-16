using DevExpress.Data;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Formlar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Menü kategorilerinin listelendiği ve yönetildiği ekran. Her kategorinin kaç ürünü olduğu
/// da gösterilir; içinde ürün olan kategori silinmez, pasif yapılır.
/// </summary>
public class KategoriModulu : TanimModulTemel<KategoriModulu.KategoriSatiri>
{
    private readonly MenuServisi _menuServisi = new();

    /// <summary>Grid satırı: kategori ve içindeki ürün sayısı.</summary>
    public sealed record KategoriSatiri(int Id, string Ad, bool AktifMi, int SiraNo, string? Aciklama, int UrunSayisi)
        : ListeSatiri(Id, Ad, AktifMi);

    /// <summary>Sütunları oluşturur.</summary>
    public KategoriModulu() : base("Kategori ara...")
    {
        var sira = Sutun("SiraNo", "Sıra", 60);
        sira.SortOrder = ColumnSortOrder.Ascending;
        Sutun("Ad", "Kategori", 200);
        Sutun("Aciklama", "Açıklama", 360);
        Sutun("UrunSayisi", "Ürün sayısı", 90);
        Sutun("AktifMi", "Aktif", 60);
    }

    /// <inheritdoc />
    public override string Baslik => "Kategoriler";

    /// <inheritdoc />
    protected override string KayitTuru => "Kategori";

    /// <inheritdoc />
    protected override string KullanimNedeni => "içinde ürün bulunduğu";

    /// <inheritdoc />
    protected override string SilmeNotu => "İçinde ürün bulunan kategori silinmez, pasif yapılır (ürünleri satıştan kalkar).";

    /// <inheritdoc />
    protected override IEnumerable<KategoriSatiri> SatirlariGetir()
    {
        var urunSayilari = _menuServisi.UrunleriListele()
            .GroupBy(u => u.KategoriId)
            .ToDictionary(g => g.Key, g => g.Count());

        return _menuServisi.KategorileriListele()
            .Select(k => new KategoriSatiri(k.Id, k.Ad, k.AktifMi, k.SiraNo, k.Aciklama,
                urunSayilari.GetValueOrDefault(k.Id)));
    }

    /// <inheritdoc />
    protected override int? YeniKayitAc()
    {
        // Yeni kategori varsayılan olarak menünün sonuna eklenir.
        var sonSira = _menuServisi.KategorileriListele().Select(k => k.SiraNo).DefaultIfEmpty(0).Max();
        using var form = new KategoriFormu(null, Math.Min(sonSira + 1, 999));
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.Kayit?.Id : null;
    }

    /// <inheritdoc />
    protected override bool KayitDuzenle(int id)
    {
        using var form = new KategoriFormu(_menuServisi.KategoriGetir(id));
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    /// <inheritdoc />
    protected override SilmeSonucu KayitSil(int id) => _menuServisi.KategoriSil(id);

    /// <inheritdoc />
    protected override void KayitAktiflikAyarla(int id, bool aktif) => _menuServisi.KategoriAktiflikAyarla(id, aktif);
}
