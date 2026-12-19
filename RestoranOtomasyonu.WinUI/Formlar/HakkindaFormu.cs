using System.Diagnostics;
using System.IO;
using System.Reflection;
using DevExpress.XtraEditors;
using Microsoft.Data.SqlClient;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// Uygulamanın sürümünü, geliştiricisini, kullanılan teknolojileri ve çalışma bilgilerini
/// (veritabanı, hata günlüğü ve çıktı klasörleri) gösteren pencere. Bilgiler exe'nin
/// derleme özelliklerinden (Version, Product, Copyright) okunur; elle yazılmaz.
/// </summary>
public class HakkindaFormu : XtraForm
{
    /// <summary>Pencereyi oluşturur.</summary>
    public HakkindaFormu()
    {
        Text = "Hakkında";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(640, 480);
        Padding = new Padding(20);

        var derleme = Assembly.GetExecutingAssembly();
        var urun = derleme.GetCustomAttribute<AssemblyProductAttribute>()?.Product ?? "Restoran Otomasyonu";
        var hakki = derleme.GetCustomAttribute<AssemblyCopyrightAttribute>()?.Copyright ?? string.Empty;
        var surum = derleme.GetName().Version?.ToString(3) ?? "1.0.0";

        var resim = new PictureEdit
        {
            Location = new Point(20, 20),
            Size = new Size(96, 96),
            BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder,
        };
        resim.Properties.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
        resim.Properties.ShowMenu = false;
        resim.Properties.ReadOnly = true;
        resim.BackColor = Color.Transparent;
        resim.Image = Ikonlar.UygulamaSimgesi?.ToBitmap();

        var baslik = new LabelControl { Text = urun, Location = new Point(136, 24) };
        baslik.Appearance.Font = new Font(Font.FontFamily, 18f, FontStyle.Bold);

        var altBaslik = new LabelControl
        {
            Text = $"Sürüm {surum}{Environment.NewLine}Nesne Tabanlı Programlama Dönem Projesi{Environment.NewLine}" +
                   $"Melih Ahmet KOCAMAN - 250541088{Environment.NewLine}Fırat Üniversitesi Teknoloji Fakültesi",
            Location = new Point(136, 64),
        };

        var ayrintilar = new MemoEdit
        {
            Location = new Point(20, 170),
            Size = new Size(600, 240),
            Text = AyrintiMetni(hakki),
        };
        ayrintilar.Properties.ReadOnly = true;
        ayrintilar.Properties.ScrollBars = ScrollBars.Vertical;

        var gunlukDugmesi = new SimpleButton { Text = "Hata günlüğü klasörünü aç", Location = new Point(20, 428), Size = new Size(220, 32) };
        gunlukDugmesi.Click += (_, _) => KlasorAc(HataGunlugu.Klasor);

        var kapatDugmesi = new SimpleButton
        {
            Text = "Kapat", Location = new Point(520, 428), Size = new Size(100, 32), DialogResult = DialogResult.OK,
        };
        AcceptButton = CancelButton = kapatDugmesi;
        // Açılışta odak Kapat düğmesinde olsun; aksi halde metin kutusunun tamamı seçili görünür.
        // (ActiveControl kurucuda atanamaz: denetimler henüz görünür değildir.)
        Shown += (_, _) => kapatDugmesi.Focus();

        Controls.AddRange(new Control[] { resim, baslik, altBaslik, ayrintilar, gunlukDugmesi, kapatDugmesi });
    }

    /// <summary>Kullanılan teknolojileri ve çalışma klasörlerini satır satır yazar.</summary>
    private static string AyrintiMetni(string hakki)
    {
        var belgeler = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "RestoranOtomasyonu");
        var satirlar = new[]
        {
            "Kullanılan teknolojiler:",
            "  C# / .NET 10, Windows Forms, DevExpress WinForms 26.1",
            "  SQL Server LocalDB, Entity Framework Core 10 (Code First)",
            "  Google Gemini API (yapay zekâ asistanı)",
            "",
            $"Veritabanı: {VeritabaniAdi()}",
            $"Fiş ve rapor çıktıları: {belgeler}",
            $"Hata günlüğü: {HataGunlugu.Klasor}",
            $"Uygulama klasörü: {AppContext.BaseDirectory.TrimEnd('\\')}",
            $"Yapay zekâ anahtarı (GEMINI_API_KEY): {(AnahtarTanimliMi() ? "tanımlı" : "tanımlı değil")}",
            "",
            hakki,
        };
        return string.Join(Environment.NewLine, satirlar);
    }

    /// <summary>Bağlantı dizesinden sunucu ve veritabanı adını okur; parolayı asla göstermez.</summary>
    private static string VeritabaniAdi()
    {
        try
        {
            var baglanti = new SqlConnectionStringBuilder(BaglantiAyarlari.BaglantiDizesi);
            return $"{baglanti.InitialCatalog} ({baglanti.DataSource})";
        }
        catch (ArgumentException)
        {
            return "bağlantı dizesi okunamadı";
        }
    }

    /// <summary>Anahtarın yalnızca tanımlı olup olmadığına bakılır; değeri hiçbir yerde gösterilmez.</summary>
    private static bool AnahtarTanimliMi() =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY")) ||
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GEMINI_API_KEY", EnvironmentVariableTarget.User));

    /// <summary>Klasörü (yoksa oluşturup) Windows Gezgini'nde açar.</summary>
    private static void KlasorAc(string klasor) =>
        Mesaj.Dene(() =>
        {
            Directory.CreateDirectory(klasor);
            Process.Start(new ProcessStartInfo("explorer.exe", $"\"{klasor}\"") { UseShellExecute = true });
        });
}
