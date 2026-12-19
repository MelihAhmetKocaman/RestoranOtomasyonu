using System.IO;
using System.Diagnostics;
using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// Kapanan hesabın fişini gösterir; fiş .txt ya da PDF olarak kaydedilebilir.
/// Fiş metni iş katmanındaki SiparisServisi.FisMetni ile oluşturulur.
/// </summary>
public class FisFormu : XtraForm
{
    private readonly Siparis _siparis;
    private readonly string _metin;

    /// <summary>Verilen siparişin fiş penceresini oluşturur.</summary>
    public FisFormu(Siparis siparis)
    {
        ArgumentNullException.ThrowIfNull(siparis);
        _siparis = siparis;
        _metin = SiparisServisi.FisMetni(siparis);

        Text = $"Fiş - {siparis.Masa?.GorunenAd} (Sipariş #{siparis.Id})";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        IconOptions.Icon = Ikonlar.UygulamaSimgesi;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(470, 600);

        var fis = new MemoEdit { Dock = DockStyle.Fill, Text = _metin };
        fis.Properties.ReadOnly = true;
        fis.Properties.ScrollBars = ScrollBars.Vertical;
        fis.Properties.Appearance.Font = new Font("Consolas", 10f);

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8, 10, 8, 8),
            BackColor = Color.Transparent
        };
        var btnKapat = Dugme(dugmeler, "Kapat", Ikonlar.Cikis, Close);
        Dugme(dugmeler, "PDF kaydet", Ikonlar.Rapor, () => Kaydet(pdf: true));
        Dugme(dugmeler, "TXT kaydet", Ikonlar.Kaydet, () => Kaydet(pdf: false));
        CancelButton = btnKapat;
        Shown += (_, _) => btnKapat.Focus(); // Fiş metni seçili (mavi) açılmasın.

        var kenar = new Panel { Dock = DockStyle.Fill, Padding = new Padding(12, 12, 12, 0) };
        kenar.Controls.Add(fis);
        Controls.Add(kenar);
        Controls.Add(dugmeler);
    }

    /// <summary>Kayıt yeri sorar, fişi seçilen biçimde kaydeder ve isterse dosyayı açar.</summary>
    private void Kaydet(bool pdf)
    {
        using var pencere = new SaveFileDialog
        {
            Title = pdf ? "Fişi PDF olarak kaydet" : "Fişi metin dosyası olarak kaydet",
            Filter = pdf ? "PDF dosyası (*.pdf)|*.pdf" : "Metin dosyası (*.txt)|*.txt",
            InitialDirectory = FisCiktisi.VarsayilanKlasor,
            FileName = FisCiktisi.DosyaAdi(_siparis) + (pdf ? ".pdf" : ".txt"),
            OverwritePrompt = true
        };
        if (pencere.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            if (pdf)
                FisCiktisi.PdfKaydet(_metin, pencere.FileName);
            else
                FisCiktisi.TxtKaydet(_metin, pencere.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Mesaj.Uyari($"Fiş kaydedilemedi: {ex.Message}{Environment.NewLine}" +
                        "Dosya başka bir programda açık olabilir ya da klasöre yazma izniniz olmayabilir.",
                "Kaydetme hatası");
            return;
        }

        if (Mesaj.Onay($"Fiş kaydedildi:{Environment.NewLine}{pencere.FileName}{Environment.NewLine}{Environment.NewLine}" +
                       "Dosya şimdi açılsın mı?", "Fiş kaydedildi"))
            Process.Start(new ProcessStartInfo(pencere.FileName) { UseShellExecute = true });
    }

    private static SimpleButton Dugme(Control kap, string metin, string ikon, Action islem)
    {
        var dugme = new SimpleButton { Text = metin, Size = new Size(120, 36), Margin = new Padding(0, 0, 8, 0) };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.Click += (_, _) => Mesaj.Dene(islem);
        kap.Controls.Add(dugme);
        return dugme;
    }
}
