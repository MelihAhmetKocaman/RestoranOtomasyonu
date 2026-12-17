using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Formlar;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Açık siparişler listesi: hangi masada ne kadar süredir hangi garsonun siparişi açık,
/// hesap tutarı ve kalan ödeme. Buradan sipariş ekranı açılabilir, hesap kapatılabilir
/// ya da ödeme alınmamış sipariş iptal edilebilir. Altta toplam tutarlar gösterilir.
/// </summary>
public class AcikSiparislerModulu : ModulTemel
{
    /// <summary>Grid satırı.</summary>
    public sealed record SiparisSatiri(int Id, int MasaId, string Masa, string Bolum, string Garson,
        DateTime Acilis, int SureDakika, int UrunAdedi, decimal Tutar, decimal Odenen, decimal Kalan, string? Not);

    private readonly SiparisServisi _siparisServisi = new();
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;
    private readonly SimpleButton _btnAc;
    private readonly SimpleButton _btnHesap;
    private readonly SimpleButton _btnIptal;

    /// <summary>Listeyi ve araç çubuğunu oluşturur.</summary>
    public AcikSiparislerModulu()
    {
        _gorunum = new GridView(_grid);
        _grid.MainView = _gorunum;
        GorunumuAyarla();

        var aracCubugu = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 0, 0, 8),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        _btnAc = Dugme(aracCubugu, "Siparişi aç", Ikonlar.Siparis, SiparisiAc, 130);
        _btnHesap = Dugme(aracCubugu, "Hesap kapat", Ikonlar.Para, HesapKapat, 130);
        _btnIptal = Dugme(aracCubugu, "İptal et", Ikonlar.Iptal, Iptal, 110);

        var baslik = new LabelControl
        {
            Text = Baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 12)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        Controls.Add(_grid);
        Controls.Add(aracCubugu);
        Controls.Add(baslik);
        DugmeleriGuncelle();
    }

    /// <inheritdoc />
    public override string Baslik => "Açık Siparişler";

    /// <inheritdoc />
    public override void Yenile()
    {
        var seciliId = SeciliSatir?.Id;
        var simdi = DateTime.Now;
        _grid.DataSource = _siparisServisi.AcikSiparisleriListele()
            .Select(s => new SiparisSatiri(s.Id, s.MasaId, s.Masa?.GorunenAd ?? "-", s.Masa?.Bolum ?? "-",
                s.Personel?.AdSoyad ?? "-", s.OlusturmaTarihi, (int)(simdi - s.OlusturmaTarihi).TotalMinutes,
                s.Kalemler.Sum(k => k.Adet), s.GenelToplam, s.OdenenTutar, s.KalanTutar, s.Not))
            .ToList();
        if (seciliId is int id)
        {
            var satir = _gorunum.LocateByValue("Id", id);
            if (satir >= 0)
                _gorunum.FocusedRowHandle = satir;
        }
        DugmeleriGuncelle();
    }

    private SiparisSatiri? SeciliSatir => _gorunum.GetFocusedRow() as SiparisSatiri;

    private void DugmeleriGuncelle()
    {
        var satir = SeciliSatir;
        _btnAc.Enabled = satir is not null;
        _btnHesap.Enabled = satir is { UrunAdedi: > 0 };
        _btnIptal.Enabled = satir is { Odenen: 0 };
    }

    /// <summary>Seçili siparişin masasındaki sipariş ekranını açar.</summary>
    private void SiparisiAc()
    {
        if (SeciliSatir is not { } satir)
            return;
        var siparis = _siparisServisi.Getir(satir.Id);
        using (var form = new SiparisFormu(siparis.Masa!))
            form.ShowDialog(FindForm());
        Yenile();
    }

    /// <summary>Seçili siparişin hesabını doğrudan kapatır (hesap penceresi + fiş).</summary>
    private void HesapKapat()
    {
        if (SeciliSatir is not { } satir)
            return;
        var kapandi = HesapFormu.HesabiKapat(FindForm()!, satir.Id);
        Yenile();
        if (kapandi)
            DurumYaz($"{satir.Masa} hesabı kapandı.");
    }

    /// <summary>Ödeme alınmamış siparişi onay alarak iptal eder.</summary>
    private void Iptal()
    {
        if (SeciliSatir is not { } satir)
            return;
        if (!Mesaj.Onay($"{satir.Masa} masasındaki Sipariş #{satir.Id} ({satir.Tutar:N2} ₺) iptal edilsin mi?" +
                        $"{Environment.NewLine}Masa boşaltılır; bu işlem geri alınamaz.", "Siparişi iptal et"))
            return;
        _siparisServisi.Iptal(satir.Id);
        Yenile();
        DurumYaz($"Sipariş #{satir.Id} iptal edildi, {satir.Masa} boşaltıldı.");
    }

    /// <summary>Sütunlar, toplam satırı, uzun süredir açık siparişlerin vurgulanması ve kısayollar.</summary>
    private void GorunumuAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 30;

        var masa = Sutun("Masa", "Masa", 90);
        masa.Summary.Add(SummaryItemType.Count, "Masa", "{0} sipariş");
        Sutun("Bolum", "Bölüm", 100);
        Sutun("Garson", "Garson", 150);
        var acilis = Sutun("Acilis", "Açılış", 80);
        acilis.DisplayFormat.FormatType = FormatType.DateTime;
        acilis.DisplayFormat.FormatString = "HH:mm";
        acilis.SortOrder = ColumnSortOrder.Ascending;
        Sutun("SureDakika", "Süre (dk)", 80);
        Sutun("UrunAdedi", "Ürün", 60);
        Para(Sutun("Tutar", "Tutar", 100));
        Para(Sutun("Odenen", "Ödenen", 100));
        Para(Sutun("Kalan", "Kalan", 100));
        Sutun("Not", "Not", 200);

        // 90 dakikadan uzun süredir açık siparişler dikkat çeksin.
        _gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column.FieldName == "SureDakika" && _gorunum.GetRow(e.RowHandle) is SiparisSatiri { SureDakika: > 90 })
                e.Appearance.ForeColor = Color.FromArgb(215, 58, 73);
        };
        _gorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();
        _gorunum.DoubleClick += (_, _) =>
        {
            if (_gorunum.CalcHitInfo(_grid.PointToClient(MousePosition)).InRow)
                Mesaj.Dene(SiparisiAc);
        };
        _gorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                Mesaj.Dene(SiparisiAc);
            else if (e.KeyCode == Keys.F9)
                Mesaj.Dene(HesapKapat);
        };
    }

    private GridColumn Sutun(string alan, string baslik, int genislik)
    {
        var sutun = _gorunum.Columns.AddVisible(alan, baslik);
        sutun.Width = genislik;
        return sutun;
    }

    private static void Para(GridColumn sutun)
    {
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "N2";
        sutun.Summary.Add(SummaryItemType.Sum, sutun.FieldName, "{0:N2} ₺");
    }

    private static SimpleButton Dugme(Control kap, string metin, string ikon, Action islem, int genislik)
    {
        var dugme = new SimpleButton { Text = metin, Width = genislik, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.Click += (_, _) => Mesaj.Dene(islem);
        kap.Controls.Add(dugme);
        return dugme;
    }
}
