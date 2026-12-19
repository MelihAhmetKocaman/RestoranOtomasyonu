using System.IO;
using DevExpress.Images;
using DevExpress.Utils.Svg;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// DevExpress.Images paketindeki hazır SVG ikonlara kısa adlarla erişim sağlar.
/// SVG ikonlar her ekran ölçeğinde net görünür ve seçilen temanın renklerine uyar.
/// </summary>
internal static class Ikonlar
{
    public const string AnaSayfa = "svgimages/icon builder/actions_home.svg";
    public const string MasaPlani = "svgimages/icon builder/actions_table.svg";
    public const string Siparis = "svgimages/business objects/bo_order.svg";
    public const string Menu = "svgimages/business objects/bo_product.svg";
    public const string Kategori = "svgimages/business objects/bo_category.svg";
    public const string Masa = "svgimages/icon builder/travel_restaurant.svg";
    public const string Personel = "svgimages/business objects/bo_employee.svg";
    public const string Rapor = "svgimages/business objects/bo_report.svg";
    public const string Satis = "svgimages/icon builder/shopping_sales.svg";
    public const string Para = "svgimages/icon builder/business_cash.svg";
    public const string Asistan = "svgimages/icon builder/business_idea.svg";
    public const string Yenile = "svgimages/icon builder/actions_refresh.svg";
    public const string Cikis = "svgimages/xaf/action_exit.svg";
    public const string Ekle = "svgimages/icon builder/actions_add.svg";
    public const string Duzenle = "svgimages/icon builder/actions_edit.svg";
    public const string Sil = "svgimages/icon builder/actions_trash.svg";
    public const string Kaydet = "svgimages/save/save.svg";
    public const string Iptal = "svgimages/icon builder/actions_deletecircled.svg";
    public const string AktifYap = "svgimages/icon builder/actions_checkcircled.svg";
    public const string PasifYap = "svgimages/icon builder/actions_remove.svg";
    public const string Rezervasyon = "svgimages/icon builder/actions_calendar.svg";
    public const string Excel = "svgimages/export/exporttoxlsx.svg";
    public const string Pdf = "svgimages/export/exporttopdf.svg";
    public const string Hakkinda = "svgimages/icon builder/actions_info.svg";

    private static Icon? _uygulamaSimgesi;

    /// <summary>
    /// Exe'ye gömülü uygulama simgesi (uygulama.ico). Ana pencere ve diğer pencereler bunu kullanır;
    /// böylece başlık çubuğunda DevExpress'in varsayılan simgesi yerine uygulamanın simgesi görünür.
    /// </summary>
    public static Icon? UygulamaSimgesi => _uygulamaSimgesi ??= SimgeyiOku();

    private static Icon? SimgeyiOku()
    {
        try
        {
            return Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }
        catch (Exception ex) when (ex is ArgumentException or IOException)
        {
            return null;
        }
    }

    /// <summary>Verilen yoldaki SVG ikonu döndürür; bulunamazsa null (düğme ikonsuz görünür).</summary>
    public static SvgImage? Getir(string yol)
    {
        try
        {
            return ImageResourceCache.Default.GetSvgImage(yol)
                   ?? ImageResourceCache.Default.GetSvgImage(yol.Replace(" ", "%20"));
        }
        catch (Exception ex) when (ex is ArgumentException or IOException or InvalidOperationException)
        {
            return null;
        }
    }
}
