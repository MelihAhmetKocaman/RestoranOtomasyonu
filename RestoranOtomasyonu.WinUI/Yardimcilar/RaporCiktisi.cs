using System.IO;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Export.Xl;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
using RestoranOtomasyonu.Business.Raporlar;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// Satış raporunu dosyaya aktarır. Excel dosyası DevExpress'in XlExport kütüphanesiyle her tablo ayrı
/// sayfada olacak şekilde yazılır; PDF ise PrintingSystem ile başlık, özet, grafikler ve tablolar
/// alt alta gelecek şekilde oluşturulur.
/// </summary>
internal static class RaporCiktisi
{
    /// <summary>Raporların varsayılan olarak kaydedildiği klasör (Belgeler\RestoranOtomasyonu\Raporlar).</summary>
    public static string VarsayilanKlasor
    {
        get
        {
            var klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RestoranOtomasyonu", "Raporlar");
            Directory.CreateDirectory(klasor);
            return klasor;
        }
    }

    /// <summary>Uzantısız dosya adı önerir, ör. SatisRaporu_20261218 ya da SatisRaporu_20261214_20261218.</summary>
    public static string DosyaAdi(RaporOzeti rapor) => rapor.Baslangic == rapor.Bitis
        ? $"SatisRaporu_{rapor.Baslangic:yyyyMMdd}"
        : $"SatisRaporu_{rapor.Baslangic:yyyyMMdd}_{rapor.Bitis:yyyyMMdd}";

    #region Excel

    /// <summary>Bir Excel sütununun tanımı: başlık, değeri okuyan metot, sayı biçimi ve genişlik.</summary>
    private sealed record Sutun<T>(string Baslik, Func<T, object> Deger, string? Bicim = null, int Genislik = 110);

    private const string ParaBicimi = "#,##0.00 \"₺\"";

    /// <summary>Raporu Özet, Günlük Ciro, Ürünler, Ödeme Türleri, Garsonlar ve Saatler sayfalarıyla .xlsx olarak kaydeder.</summary>
    public static void ExcelKaydet(RaporOzeti rapor, string yol)
    {
        ArgumentNullException.ThrowIfNull(rapor);
        ArgumentException.ThrowIfNullOrEmpty(yol);

        var disaAktarici = XlExport.CreateExporter(XlDocumentFormat.Xlsx);
        using var akis = new FileStream(yol, FileMode.Create, FileAccess.Write);
        using var belge = disaAktarici.CreateDocument(akis);

        var ozet = new List<(string Baslik, object Deger, string? Bicim)>
        {
            ("Dönem", rapor.DonemMetni, null),
            ("Kapanan sipariş", rapor.SiparisSayisi, "0"),
            ("İptal edilen sipariş", rapor.IptalSayisi, "0"),
            ("Ciro", rapor.Ciro, ParaBicimi),
            ("Ortalama hesap", rapor.OrtalamaHesap, ParaBicimi),
            ("Toplam indirim", rapor.Indirim, ParaBicimi),
            ("Oluşturulma", DateTime.Now.ToString("dd.MM.yyyy HH:mm"), null)
        };
        Sayfa(belge, "Özet", ozet,
            new Sutun<(string Baslik, object Deger, string? Bicim)>("Bilgi", s => s.Baslik, Genislik: 170),
            new Sutun<(string Baslik, object Deger, string? Bicim)>("Değer", s => s.Deger, Genislik: 190),
            satirBicimi: s => s.Bicim);

        Sayfa(belge, "Günlük Ciro", rapor.Gunler,
            new Sutun<GunlukCiro>("Tarih", g => g.Tarih, "dd.mm.yyyy"),
            new Sutun<GunlukCiro>("Sipariş", g => g.SiparisSayisi, "0", 80),
            new Sutun<GunlukCiro>("Ciro", g => g.Ciro, ParaBicimi),
            new Sutun<GunlukCiro>("Nakit", g => g.Nakit, ParaBicimi),
            new Sutun<GunlukCiro>("Kart", g => g.Kart, ParaBicimi),
            new Sutun<GunlukCiro>("İndirim", g => g.Indirim, ParaBicimi),
            new Sutun<GunlukCiro>("Ort. hesap", g => g.OrtalamaHesap, ParaBicimi));
        Sayfa(belge, "Ürünler", rapor.Urunler,
            new Sutun<UrunSatisi>("Ürün", u => u.Urun, Genislik: 180),
            new Sutun<UrunSatisi>("Kategori", u => u.Kategori, Genislik: 160),
            new Sutun<UrunSatisi>("Adet", u => u.Adet, "0", 70),
            new Sutun<UrunSatisi>("Tutar", u => u.Tutar, ParaBicimi));
        Sayfa(belge, "Ödeme Türleri", rapor.OdemeTurleri,
            new Sutun<OdemeTuruToplami>("Ödeme türü", o => o.OdemeTuru, Genislik: 140),
            new Sutun<OdemeTuruToplami>("İşlem", o => o.IslemSayisi, "0", 70),
            new Sutun<OdemeTuruToplami>("Tutar", o => o.Tutar, ParaBicimi));
        Sayfa(belge, "Garsonlar", rapor.Garsonlar,
            new Sutun<GarsonSatisi>("Garson", g => g.Garson, Genislik: 170),
            new Sutun<GarsonSatisi>("Sipariş", g => g.SiparisSayisi, "0", 80),
            new Sutun<GarsonSatisi>("Ciro", g => g.Ciro, ParaBicimi));
        Sayfa(belge, "Saatler", rapor.Saatler,
            new Sutun<SaatlikSatis>("Saat", s => s.SaatAraligi, Genislik: 80),
            new Sutun<SaatlikSatis>("Sipariş", s => s.SiparisSayisi, "0", 80),
            new Sutun<SaatlikSatis>("Ciro", s => s.Ciro, ParaBicimi));
    }

    /// <summary>
    /// Belgeye bir sayfa ekler: kalın, renkli başlık satırı ve her kayıt için bir satır.
    /// Generic olduğu için rapordaki her tablo türü aynı metotla yazılır.
    /// </summary>
    private static void Sayfa<T>(IXlDocument belge, string ad, IEnumerable<T> satirlar, params Sutun<T>[] sutunlar) =>
        Sayfa(belge, ad, satirlar, sutunlar, satirBicimi: null);

    private static void Sayfa<T>(IXlDocument belge, string ad, IEnumerable<T> satirlar, Sutun<T> s1, Sutun<T> s2,
        Func<T, string?> satirBicimi) => Sayfa(belge, ad, satirlar, new[] { s1, s2 }, satirBicimi);

    private static void Sayfa<T>(IXlDocument belge, string ad, IEnumerable<T> satirlar, Sutun<T>[] sutunlar,
        Func<T, string?>? satirBicimi)
    {
        using var sayfa = belge.CreateSheet();
        sayfa.Name = ad;
        foreach (var sutun in sutunlar)
        {
            using var excelSutunu = sayfa.CreateColumn();
            excelSutunu.WidthInPixels = sutun.Genislik;
        }

        var baslikBicimi = new XlCellFormatting
        {
            Font = new XlFont { Bold = true, Color = Color.White },
            Fill = XlFill.SolidFill(Color.FromArgb(9, 105, 218))
        };
        using (var baslik = sayfa.CreateRow())
        {
            foreach (var sutun in sutunlar)
            {
                using var hucre = baslik.CreateCell();
                hucre.Value = sutun.Baslik;
                hucre.ApplyFormatting(baslikBicimi);
            }
        }

        foreach (var kayit in satirlar)
        {
            using var satir = sayfa.CreateRow();
            foreach (var sutun in sutunlar)
            {
                using var hucre = satir.CreateCell();
                hucre.Value = Deger(sutun.Deger(kayit));
                var bicim = satirBicimi?.Invoke(kayit) ?? sutun.Bicim;
                if (bicim is not null && sutun.Deger(kayit) is not string)
                    hucre.ApplyFormatting(new XlCellFormatting { NumberFormat = bicim });
            }
        }
    }

    /// <summary>C# değerini Excel hücre değerine çevirir (decimal ve int Excel'de sayı olarak saklanır).</summary>
    private static XlVariantValue Deger(object deger) => deger switch
    {
        decimal d => (double)d,
        int i => i,
        DateTime t => t,
        _ => deger.ToString() ?? string.Empty
    };

    #endregion

    #region PDF

    /// <summary>
    /// Raporu A4 PDF olarak kaydeder: başlık ve özet, ardından verilen grafik ve tablolar
    /// (DevExpress GridControl/ChartControl gibi yazdırılabilir bileşenler) sırayla eklenir.
    /// </summary>
    /// <param name="rapor">Rapor verisi.</param>
    /// <param name="yol">Kaydedilecek dosya.</param>
    /// <param name="bolumler">Her bölümün başlığı ve yazdırılabilir bileşeni.</param>
    public static void PdfKaydet(RaporOzeti rapor, string yol, IEnumerable<(string Baslik, IPrintable Bilesen)> bolumler)
    {
        ArgumentNullException.ThrowIfNull(rapor);
        ArgumentException.ThrowIfNullOrEmpty(yol);

        using var yazdirma = new PrintingSystem();
        var birlesik = new CompositeLink(yazdirma)
        {
            PaperKind = DXPaperKind.A4,
            Margins = new DXMargins(50, 50, 50, 50)
        };

        birlesik.Links.Add(MetinBaglantisi(yazdirma, new[]
        {
            ("Satış Raporu", 18f, true),
            ($"Dönem: {rapor.DonemMetni}", 11f, false),
            ($"Kapanan sipariş: {rapor.SiparisSayisi}    İptal: {rapor.IptalSayisi}", 11f, false),
            ($"Ciro: {rapor.Ciro:N2} ₺    Ortalama hesap: {rapor.OrtalamaHesap:N2} ₺    İndirim: {rapor.Indirim:N2} ₺", 11f, false),
            ($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}", 9f, false)
        }));

        foreach (var (baslik, bilesen) in bolumler)
        {
            // Grafiklerin kendi başlığı olduğu için başlıksız (boş) gönderilebilir.
            if (!string.IsNullOrWhiteSpace(baslik))
                birlesik.Links.Add(MetinBaglantisi(yazdirma, new[] { (baslik, 13f, true) }));
            birlesik.Links.Add(new PrintableComponentLink(yazdirma) { Component = bilesen });
        }

        birlesik.CreateDocument();
        yazdirma.ExportToPdf(yol);
    }

    /// <summary>Verilen satırları (metin, punto, kalın mı) alt alta yazan bir yazdırma bağlantısı oluşturur.</summary>
    private static Link MetinBaglantisi(PrintingSystem yazdirma, IReadOnlyList<(string Metin, float Punto, bool Kalin)> satirlar)
    {
        var baglanti = new Link(yazdirma);
        baglanti.CreateDetailArea += (_, e) =>
        {
            // Genişlik sayfanın yazılabilir alanından alınır; daha geniş çizilirse taşan kısım
            // sağda boş bir ek sayfa oluşturur.
            var genislik = e.Graph.ClientPageSize.Width;
            var y = 6f;
            e.Graph.BackColor = Color.Transparent;
            e.Graph.StringFormat = new BrickStringFormat(DXStringAlignment.Near, DXStringAlignment.Center);
            foreach (var (metin, punto, kalin) in satirlar)
            {
                e.Graph.Font = new DXFont("Segoe UI", punto, kalin ? DXFontStyle.Bold : DXFontStyle.Regular);
                var yukseklik = punto * 2f;
                e.Graph.DrawString(metin, Color.Black, new RectangleF(0, y, genislik, yukseklik), BorderSide.None);
                y += yukseklik;
            }
        };
        return baglanti;
    }

    #endregion
}
