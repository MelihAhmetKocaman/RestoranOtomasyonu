using System.IO;
using System.Text;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// Fiş metnini dosyaya yazar: düz metin (.txt) ya da PDF. PDF, DevExpress'in yazdırma
/// altyapısı (PrintingSystem) ile oluşturulur; Türkçe karakterler için yazı tipi PDF'e gömülür.
/// </summary>
internal static class FisCiktisi
{
    /// <summary>Fişlerin varsayılan olarak kaydedildiği klasör (Belgeler\RestoranOtomasyonu\Fisler).</summary>
    public static string VarsayilanKlasor
    {
        get
        {
            var klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "RestoranOtomasyonu", "Fisler");
            Directory.CreateDirectory(klasor);
            return klasor;
        }
    }

    /// <summary>Sipariş için uzantısız dosya adı önerir, ör. Fis_12_Masa3_20261217_1945.</summary>
    public static string DosyaAdi(Siparis siparis) =>
        $"Fis_{siparis.Id}_Masa{siparis.Masa?.MasaNo}_{(siparis.KapanisTarihi ?? DateTime.Now):yyyyMMdd_HHmm}";

    /// <summary>Fiş metnini UTF-8 (BOM'lu, Not Defteri'nde Türkçe doğru görünür) metin dosyasına yazar.</summary>
    public static void TxtKaydet(string metin, string yol)
    {
        ArgumentException.ThrowIfNullOrEmpty(yol);
        File.WriteAllText(yol, metin, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    /// <summary>Fiş metnini eş aralıklı yazı tipiyle A5 sayfaya çizip PDF olarak kaydeder.</summary>
    public static void PdfKaydet(string metin, string yol)
    {
        ArgumentException.ThrowIfNullOrEmpty(yol);
        // 15 birimde y, p, ç gibi harflerin alt uçları kesiliyordu; satır yazı boyuna göre biraz yüksek tutulur.
        const float satirYuksekligi = 18f;
        var satirlar = metin.Replace("\r\n", "\n").Split('\n');

        using var yazdirma = new PrintingSystem();
        var baglanti = new Link(yazdirma) { PaperKind = DXPaperKind.A5 };
        baglanti.CreateDetailArea += (_, e) =>
        {
            e.Graph.Font = new DXFont("Consolas", 9.5f);
            e.Graph.BackColor = Color.Transparent;
            var y = 0f;
            foreach (var satir in satirlar)
            {
                e.Graph.DrawString(satir, Color.Black, new RectangleF(0, y, 420, satirYuksekligi), BorderSide.None);
                y += satirYuksekligi;
            }
        };
        baglanti.CreateDocument();
        yazdirma.ExportToPdf(yol);
    }
}
