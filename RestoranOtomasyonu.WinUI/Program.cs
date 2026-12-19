using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası: DevExpress tema ayarlarını yapar, beklenmeyen hataları yakalayacak
    /// olayları bağlar, veritabanını hazırlar ve ana formu açar.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        TurkceYerellestirme.Uygula();

        // Hiçbir yerde yakalanmayan hatalar uygulamayı kapatmak yerine mesaj olarak gösterilir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => Mesaj.Hata(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                Mesaj.Hata(ex);
        };

        // Aynı anda iki kopya açılırsa iki pencere aynı masaya sipariş girebilir; ikinci kopya açılmaz.
        using var tekKopya = new Mutex(initiallyOwned: true, TekKopyaAdi, out var ilkKopya);
        if (!ilkKopya)
        {
            Mesaj.Bilgi("Restoran Otomasyonu zaten açık. Görev çubuğundaki pencereyi kullanın.");
            return;
        }

        HataGunlugu.EskileriTemizle();
        if (!VeritabaniniHazirla())
            return;

        Application.Run(new AnaForm());
    }

    /// <summary>
    /// Uygulamanın tek kopya çalışmasını sağlayan kilidin (Mutex) adı. Kurulum programı da aynı adı
    /// kullanarak uygulama açıkken güncelleme ya da kaldırma yapılmasını engeller.
    /// </summary>
    internal const string TekKopyaAdi = "RestoranOtomasyonu.TekKopya";

    /// <summary>
    /// Açılış ekranı gösterirken bekleyen migration'ları uygular.
    /// Veritabanına ulaşılamazsa kullanıcıya nedenini söyler ve uygulama açılmaz.
    /// </summary>
    private static bool VeritabaniniHazirla()
    {
        SplashScreenManager.ShowSkinSplashScreen(
            title: "Restoran Otomasyonu",
            subtitle: "Nesne Tabanlı Programlama Dönem Projesi",
            footer: "Melih Ahmet Kocaman - 250541088",
            loading: "Veritabanı hazırlanıyor...");
        Exception? hata = null;
        try
        {
            new VeritabaniServisi().Hazirla();
        }
        catch (Exception ex)
        {
            hata = ex;
        }
        finally
        {
            SplashScreenManager.CloseForm(false);
        }

        if (hata is null)
            return true;

        // Mesaj, açılış ekranı kapandıktan sonra gösterilir; aksi halde arkada kalabilir.
        Mesaj.Hata(hata);
        return false;
    }
}
