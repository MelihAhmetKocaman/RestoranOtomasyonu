using System.Diagnostics;
using System.IO;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraTab;
using RestoranOtomasyonu.Business.Raporlar;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Satış raporları ekranı: seçilen tarih aralığının cirosu, sipariş sayısı, ortalama hesap; günlük
/// (tek günde saatlik) ciro grafiği ve en çok satan 10 ürün grafiği (DevExpress ChartControl);
/// altta ürün, gün, ödeme türü, garson ve saat tabloları. Rapor Excel'e ve PDF'e aktarılabilir.
/// </summary>
public class RaporModulu : ModulTemel
{
    private readonly RaporServisi _raporServisi = new();
    private RaporOzeti? _rapor;

    private readonly DateEdit _baslangic = TarihKutusu();
    private readonly DateEdit _bitis = TarihKutusu();
    private readonly ChartControl _ciroGrafigi = Grafik();
    private readonly ChartControl _urunGrafigi = Grafik();
    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly GridControl _urunTablosu;
    private readonly GridControl _gunTablosu;
    private readonly GridControl _odemeTablosu;
    private readonly GridControl _garsonTablosu;
    private readonly GridControl _saatTablosu;

    private readonly LabelControl _ciro;
    private readonly LabelControl _siparis;
    private readonly LabelControl _ortalama;
    private readonly LabelControl _indirim;
    private readonly LabelControl _iptal;

    /// <summary>Tarih seçimini, özet kartlarını, grafikleri ve tabloları oluşturur.</summary>
    public RaporModulu()
    {
        var baslik = new LabelControl
        {
            Text = Baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 8)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        var aracCubugu = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 44,
            Padding = new Padding(0, 0, 0, 8),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        aracCubugu.Controls.Add(Etiket("Başlangıç:"));
        aracCubugu.Controls.Add(_baslangic);
        aracCubugu.Controls.Add(Etiket("Bitiş:"));
        aracCubugu.Controls.Add(_bitis);
        Dugme(aracCubugu, "Getir", Ikonlar.Yenile, Yenile, 90);
        Dugme(aracCubugu, "Bugün", null, () => DonemSec(DateTime.Today, DateTime.Today), 70);
        Dugme(aracCubugu, "Dün", null, () => DonemSec(DateTime.Today.AddDays(-1), DateTime.Today.AddDays(-1)), 60);
        Dugme(aracCubugu, "Bu hafta", null, () => DonemSec(HaftaBasi(DateTime.Today), DateTime.Today), 80);
        Dugme(aracCubugu, "Bu ay", null, () => DonemSec(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today), 70);
        Dugme(aracCubugu, "Excel'e aktar", Ikonlar.Excel, ExcelAktar, 125).Margin = new Padding(24, 0, 8, 0);
        Dugme(aracCubugu, "PDF'e aktar", Ikonlar.Pdf, PdfAktar, 115);

        var kartlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 92,
            BackColor = Color.Transparent,
            WrapContents = false
        };
        _ciro = Kart(kartlar, "Ciro", Color.FromArgb(46, 160, 67));
        _siparis = Kart(kartlar, "Kapanan sipariş", Color.FromArgb(9, 105, 218));
        _ortalama = Kart(kartlar, "Ortalama hesap", Color.FromArgb(130, 80, 223));
        _indirim = Kart(kartlar, "Yapılan indirim", Color.FromArgb(219, 171, 9));
        _iptal = Kart(kartlar, "İptal edilen", Color.FromArgb(215, 58, 73));

        var grafikler = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        grafikler.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        grafikler.Controls.Add(_ciroGrafigi, 0, 0);
        grafikler.Controls.Add(_urunGrafigi, 1, 0);

        _urunTablosu = Tablo("Ürünler", ("Urun", "Ürün", null, 200), ("Kategori", "Kategori", null, 160),
            ("Adet", "Adet", "N0", 80), ("Tutar", "Tutar", "N2", 110));
        _gunTablosu = Tablo("Günler", ("Tarih", "Tarih", "dd.MM.yyyy dddd", 170), ("SiparisSayisi", "Sipariş", "N0", 80),
            ("Ciro", "Ciro", "N2", 110), ("Nakit", "Nakit", "N2", 110), ("Kart", "Kart", "N2", 110),
            ("Indirim", "İndirim", "N2", 100), ("OrtalamaHesap", "Ort. hesap", "N2", 100));
        _odemeTablosu = Tablo("Ödeme türleri", ("OdemeTuru", "Ödeme türü", null, 160), ("IslemSayisi", "İşlem", "N0", 80),
            ("Tutar", "Tutar", "N2", 120));
        _garsonTablosu = Tablo("Garsonlar", ("Garson", "Garson", null, 200), ("SiparisSayisi", "Sipariş", "N0", 80),
            ("Ciro", "Ciro", "N2", 120));
        _saatTablosu = Tablo("Saatler", ("SaatAraligi", "Saat", null, 100), ("SiparisSayisi", "Sipariş", "N0", 80),
            ("Ciro", "Ciro", "N2", 120));

        var bolucu = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            Horizontal = false,
            SplitterPosition = 310
        };
        // Sabit 310 piksel küçük ekranlarda tablolara yer bırakmıyordu; grafikler yüksekliğin yarısını alır.
        bolucu.SizeChanged += (_, _) => bolucu.SplitterPosition = Math.Max(220, bolucu.Height / 2);
        bolucu.Panel1.Controls.Add(grafikler);
        bolucu.Panel2.Controls.Add(_sekmeler);
        bolucu.Panel2.Padding = new Padding(0, 8, 0, 0);

        Controls.Add(bolucu);
        Controls.Add(kartlar);
        Controls.Add(aracCubugu);
        Controls.Add(baslik);

        _baslangic.DateTime = _bitis.DateTime = DateTime.Today;
    }

    /// <inheritdoc />
    public override string Baslik => "Satış Raporları";

    /// <summary>Seçili dönemin raporunu yükler; ekran her açıldığında ve "Getir" ile çalışır.</summary>
    public override void Yenile()
    {
        _rapor = _raporServisi.Olustur(_baslangic.DateTime, _bitis.DateTime);

        _ciro.Text = $"{_rapor.Ciro:N2} ₺";
        _siparis.Text = _rapor.SiparisSayisi.ToString();
        _ortalama.Text = $"{_rapor.OrtalamaHesap:N2} ₺";
        _indirim.Text = $"{_rapor.Indirim:N2} ₺";
        _iptal.Text = _rapor.IptalSayisi.ToString();

        CiroGrafiginiDoldur(_rapor);
        UrunGrafiginiDoldur(_rapor);

        _urunTablosu.DataSource = _rapor.Urunler;
        _gunTablosu.DataSource = _rapor.Gunler;
        _odemeTablosu.DataSource = _rapor.OdemeTurleri;
        _garsonTablosu.DataSource = _rapor.Garsonlar;
        _saatTablosu.DataSource = _rapor.Saatler;

        DurumYaz(_rapor.BosMu
            ? $"{_rapor.DonemMetni}: kapanmış satış yok."
            : $"{_rapor.DonemMetni}: {_rapor.SiparisSayisi} sipariş, {_rapor.Ciro:N2} ₺ ciro.");
    }

    /// <summary>Hazır dönem düğmeleri için tarihleri ayarlayıp raporu yeniler.</summary>
    private void DonemSec(DateTime baslangic, DateTime bitis)
    {
        _baslangic.DateTime = baslangic;
        _bitis.DateTime = bitis;
        Yenile();
    }

    /// <summary>Haftanın pazartesi gününü bulur.</summary>
    private static DateTime HaftaBasi(DateTime gun) => gun.AddDays(-(((int)gun.DayOfWeek + 6) % 7));

    /// <summary>
    /// Tek günlük raporda saatlere göre, çok günlük raporda günlere göre ciro sütun grafiği çizer.
    /// </summary>
    private void CiroGrafiginiDoldur(RaporOzeti rapor)
    {
        var tekGun = rapor.Gunler.Count == 1;
        var noktalar = tekGun
            ? rapor.Saatler.Select(s => (Etiket: s.SaatAraligi, Deger: s.Ciro)).ToList()
            : rapor.Gunler.Select(g => (Etiket: g.Tarih.ToString("dd.MM ddd"), Deger: g.Ciro)).ToList();

        var seri = new Series("Ciro", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var (etiket, deger) in noktalar)
            seri.Points.Add(new SeriesPoint(etiket, (double)deger));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:N0} ₺";
        ((SideBySideBarSeriesView)seri.View).Color = Color.FromArgb(9, 105, 218);

        GrafigiYenile(_ciroGrafigi, seri, tekGun ? "Saatlere göre ciro (₺)" : "Günlere göre ciro (₺)");
    }

    /// <summary>En çok satan 10 ürünü yatay çubuk grafikte, en çok satan en üstte olacak şekilde gösterir.</summary>
    private void UrunGrafiginiDoldur(RaporOzeti rapor)
    {
        var seri = new Series("Adet", ViewType.Bar) { ArgumentScaleType = ScaleType.Qualitative };
        foreach (var urun in rapor.Urunler.Take(10))
            seri.Points.Add(new SeriesPoint(urun.Urun, urun.Adet));
        seri.LabelsVisibility = DefaultBoolean.True;
        seri.Label.TextPattern = "{V:N0}";
        ((SideBySideBarSeriesView)seri.View).Color = Color.FromArgb(46, 160, 67);

        GrafigiYenile(_urunGrafigi, seri, "En çok satan 10 ürün (adet)");
        if (_urunGrafigi.Diagram is XYDiagram diyagram)
        {
            diyagram.Rotated = true;
            diyagram.AxisX.Reverse = true;
            // Grafik alçak olduğunda DevExpress çakışan etiketleri gizler ve ürünlerin yarısının adı
            // görünmez; on ürünün hepsinin adı yazılsın diye gizleme kapatılır.
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;
            diyagram.AxisX.Label.ResolveOverlappingOptions.AllowStagger = false;
            diyagram.AxisX.QualitativeScaleOptions.AutoGrid = false;
            diyagram.AxisX.QualitativeScaleOptions.GridSpacing = 1;
        }
    }

    /// <summary>Grafiğin serisini ve başlığını değiştirir.</summary>
    private static void GrafigiYenile(ChartControl grafik, Series seri, string baslik)
    {
        grafik.BeginInit();
        try
        {
            grafik.Series.Clear();
            grafik.Titles.Clear();
            grafik.Series.Add(seri);
            var ust = new ChartTitle { Text = baslik, Alignment = StringAlignment.Near };
            ust.DXFont = new DevExpress.Drawing.DXFont("Segoe UI Semibold", 12f);
            grafik.Titles.Add(ust);
            if (grafik.Diagram is XYDiagram diyagram)
            {
                diyagram.AxisY.Label.TextPattern = "{V:N0}";
                diyagram.AxisX.Label.ResolveOverlappingOptions.AllowRotate = true;
            }
        }
        finally
        {
            grafik.EndInit();
        }
    }

    /// <summary>Raporu Excel dosyasına aktarır.</summary>
    private void ExcelAktar() =>
        DosyayaAktar("Raporu Excel'e aktar", "Excel dosyası (*.xlsx)|*.xlsx", ".xlsx",
            (rapor, yol) => RaporCiktisi.ExcelKaydet(rapor, yol));

    /// <summary>Raporu grafikler ve tablolarla birlikte PDF'e aktarır.</summary>
    private void PdfAktar() =>
        DosyayaAktar("Raporu PDF'e aktar", "PDF dosyası (*.pdf)|*.pdf", ".pdf",
            (rapor, yol) => RaporCiktisi.PdfKaydet(rapor, yol, new (string, IPrintable)[]
            {
                ("", _ciroGrafigi),
                ("", _urunGrafigi),
                ("Ürün satışları", _urunTablosu),
                ("Günlük ciro", _gunTablosu),
                ("Ödeme türleri", _odemeTablosu),
                ("Garsonlar", _garsonTablosu)
            }));

    /// <summary>Kayıt yeri sorar, raporu kaydeder ve isterse dosyayı açar.</summary>
    private void DosyayaAktar(string baslik, string filtre, string uzanti, Action<RaporOzeti, string> kaydet)
    {
        if (_rapor is null)
            return;
        if (_rapor.BosMu)
        {
            Mesaj.Uyari($"{_rapor.DonemMetni} döneminde kapanmış satış yok; dışa aktarılacak veri bulunamadı.", baslik);
            return;
        }

        using var pencere = new SaveFileDialog
        {
            Title = baslik,
            Filter = filtre,
            InitialDirectory = RaporCiktisi.VarsayilanKlasor,
            FileName = RaporCiktisi.DosyaAdi(_rapor) + uzanti,
            OverwritePrompt = true
        };
        if (pencere.ShowDialog(FindForm()) != DialogResult.OK)
            return;

        try
        {
            kaydet(_rapor, pencere.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Mesaj.Uyari($"Rapor kaydedilemedi: {ex.Message}{Environment.NewLine}" +
                        "Dosya başka bir programda (ör. Excel) açık olabilir ya da klasöre yazma izniniz olmayabilir.",
                "Kaydetme hatası");
            return;
        }

        DurumYaz($"Rapor kaydedildi: {pencere.FileName}");
        if (Mesaj.Onay($"Rapor kaydedildi:{Environment.NewLine}{pencere.FileName}{Environment.NewLine}{Environment.NewLine}" +
                       "Dosya şimdi açılsın mı?", "Rapor kaydedildi"))
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }

    /// <summary>Alt sekmelere salt okunur, toplam satırlı bir tablo ekler.</summary>
    private GridControl Tablo(string sekme, params (string Alan, string Baslik, string? Bicim, int Genislik)[] sutunlar)
    {
        var grid = new GridControl { Dock = DockStyle.Fill };
        var gorunum = new GridView(grid);
        grid.MainView = gorunum;
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowFooter = true;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsPrint.AutoWidth = true;
        gorunum.OptionsPrint.PrintFooter = true;
        gorunum.RowHeight = 26;

        foreach (var (alan, baslik, bicim, genislik) in sutunlar)
        {
            var sutun = gorunum.Columns.AddVisible(alan, baslik);
            sutun.Width = genislik;
            if (bicim is null)
                continue;
            sutun.DisplayFormat.FormatType = bicim.StartsWith('N') ? FormatType.Numeric : FormatType.DateTime;
            sutun.DisplayFormat.FormatString = bicim;
            if (alan == "OrtalamaHesap")
                continue; // Ortalamaların toplamı anlamsızdır; alt satırda gösterilmez.
            if (bicim == "N2")
                sutun.Summary.Add(SummaryItemType.Sum, alan, "{0:N2} ₺");
            else if (bicim == "N0")
                sutun.Summary.Add(SummaryItemType.Sum, alan, "{0:N0}");
        }

        var sayfa = new XtraTabPage { Text = sekme };
        sayfa.Controls.Add(grid);
        _sekmeler.TabPages.Add(sayfa);
        return grid;
    }

    private static ChartControl Grafik()
    {
        var grafik = new ChartControl { Dock = DockStyle.Fill };
        grafik.Legend.Visibility = DefaultBoolean.False;
        grafik.EmptyChartText.Text = "Bu dönemde satış yok";
        grafik.OptionsPrint.SizeMode = DevExpress.XtraCharts.Printing.PrintSizeMode.Zoom;
        return grafik;
    }

    private static DateEdit TarihKutusu()
    {
        // 120 piksel WXI temasında "13.12.2026" metnini kesiyordu.
        var kutu = new DateEdit { Width = 140, Margin = new Padding(0, 4, 12, 0) };
        kutu.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        kutu.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        kutu.Properties.MaskSettings.UseMaskAsDisplayFormat = true;
        kutu.Properties.MaxValue = DateTime.Today;
        return kutu;
    }

    private static LabelControl Etiket(string metin) => new() { Text = metin, Margin = new Padding(0, 8, 6, 0) };

    private static SimpleButton Dugme(Control kap, string metin, string? ikon, Action islem, int genislik)
    {
        var dugme = new SimpleButton { Text = metin, Width = genislik, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        if (ikon is not null)
        {
            dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
            dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        }
        dugme.Click += (_, _) => Mesaj.Dene(islem);
        kap.Controls.Add(dugme);
        return dugme;
    }

    /// <summary>Sol kenarı renkli küçük bir özet kartı ekler, değerin yazılacağı etiketi döndürür.</summary>
    private static LabelControl Kart(Control kap, string baslik, Color renk)
    {
        var kart = new PanelControl { Size = new Size(210, 80), Margin = new Padding(0, 0, 12, 8) };
        var serit = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = renk };
        var deger = new LabelControl
        {
            Text = "-",
            Location = new Point(18, 10),
            AutoSizeMode = LabelAutoSizeMode.None,
            Size = new Size(185, 36)
        };
        deger.Appearance.Font = new Font("Segoe UI Semibold", 18f);
        var etiket = new LabelControl { Text = baslik, Location = new Point(19, 50) };
        etiket.Appearance.ForeColor = Color.Gray;
        kart.Controls.AddRange(new Control[] { deger, etiket, serit });
        kap.Controls.Add(kart);
        return deger;
    }
}
