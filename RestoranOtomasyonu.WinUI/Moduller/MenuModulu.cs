using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using RestoranOtomasyonu.Business.Servisler;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Menüdeki ürünleri kategoriye göre gruplanmış bir DevExpress GridControl'de listeler.
/// Üstteki arama kutusuyla ürün adında ve açıklamasında anlık arama yapılır.
/// </summary>
public class MenuModulu : ModulTemel
{
    private readonly MenuServisi _menuServisi = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;

    /// <summary>Grid'de gösterilen satır: ürünün yalnızca ekranda gereken alanları.</summary>
    private sealed record UrunSatiri(int Id, string Kategori, string Ad, string? Aciklama, decimal Fiyat, bool Satista);

    /// <summary>Başlığı ve ürün tablosunu oluşturur.</summary>
    public MenuModulu()
    {
        _gorunum = new GridView(_grid);
        _grid.MainView = _gorunum;
        _grid.ViewCollection.Add(_gorunum);
        GorunumuAyarla();

        var baslik = new LabelControl
        {
            Text = "Menü",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 12)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        Controls.Add(_grid);
        Controls.Add(baslik);
    }

    /// <inheritdoc />
    public override string Baslik => "Menü";

    /// <inheritdoc />
    public override void Yenile()
    {
        _grid.DataSource = _menuServisi.UrunleriListele()
            .Select(u => new UrunSatiri(u.Id, u.Kategori?.Ad ?? "-", u.Ad, u.Aciklama, u.Fiyat, u.AktifMi && u.Kategori?.AktifMi != false))
            .ToList();
        _gorunum.ExpandAllGroups();
    }

    /// <summary>Grid sütunlarını ve davranışını ayarlar (salt okunur, kategoriye göre gruplu).</summary>
    private void GorunumuAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowAutoFilterRow = false;
        _gorunum.OptionsFind.AlwaysVisible = true;
        _gorunum.OptionsFind.FindNullPrompt = "Ürün ara...";
        _gorunum.OptionsFind.FindMode = FindMode.Always;
        _gorunum.OptionsFind.ShowFindButton = false;
        _gorunum.OptionsFind.ShowClearButton = false;
        _gorunum.OptionsFind.ShowCloseButton = false;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

        var kategori = Sutun("Kategori", "Kategori");
        kategori.GroupIndex = 0;

        Sutun("Ad", "Ürün").Width = 220;
        Sutun("Aciklama", "Açıklama").Width = 320;

        var fiyat = Sutun("Fiyat", "Fiyat (₺)");
        fiyat.DisplayFormat.FormatType = FormatType.Numeric;
        fiyat.DisplayFormat.FormatString = "N2";
        fiyat.Width = 100;

        Sutun("Satista", "Satışta").Width = 70;
    }

    /// <summary>Görünür bir sütun ekler.</summary>
    private GridColumn Sutun(string alan, string baslik) => _gorunum.Columns.AddVisible(alan, baslik);
}
