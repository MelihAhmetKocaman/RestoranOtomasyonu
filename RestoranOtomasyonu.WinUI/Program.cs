using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace RestoranOtomasyonu.WinUI;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası: DevExpress tema ve yazı tipi ayarlarını yapar, ana formu açar.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9.75f);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);

        Application.Run(new AnaForm());
    }
}
