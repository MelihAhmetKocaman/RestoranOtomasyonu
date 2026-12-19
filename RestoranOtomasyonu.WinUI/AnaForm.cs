using DevExpress.Utils;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;
using RestoranOtomasyonu.WinUI.Formlar;
using RestoranOtomasyonu.WinUI.Moduller;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI;

/// <summary>
/// Uygulamanın ana penceresi. Üstte DevExpress Ribbon menüsü, ortada seçilen modülün
/// gösterildiği içerik alanı, altta durum çubuğu bulunur.
/// </summary>
public class AnaForm : RibbonForm
{
    private readonly RibbonControl _ribbon = new();
    private readonly RibbonStatusBar _durumCubugu = new();
    private readonly BarStaticItem _durumMetni = new();
    private readonly BarStaticItem _tarihMetni = new();
    private readonly PanelControl _icerikPaneli = new();

    private BarButtonItem _btnAnaSayfa = null!;
    private BarButtonItem _btnMasaPlani = null!;
    private BarButtonItem _btnSiparisler = null!;
    private BarButtonItem _btnKategoriler = null!;
    private BarButtonItem _btnMenu = null!;
    private BarButtonItem _btnMasalar = null!;
    private BarButtonItem _btnPersonel = null!;
    private BarButtonItem _btnRaporlar = null!;
    private BarButtonItem _btnAsistan = null!;
    private BarButtonItem _btnYenile = null!;
    private BarButtonItem _btnCikis = null!;

    /// <summary>Bir kez oluşturulan modüller saklanır; tekrar açıldığında yeniden yaratılmaz.</summary>
    private readonly Dictionary<Type, ModulTemel> _moduller = new();
    private ModulTemel? _aktifModul;

    /// <summary>Ana formu ve menüsünü oluşturur.</summary>
    public AnaForm()
    {
        Text = "Restoran Otomasyonu";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1100, 700);
        WindowState = FormWindowState.Maximized;
        // Görev çubuğunda ve pencere başlığında exe'ye gömülü uygulama simgesi görünür.
        IconOptions.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        RibbonOlustur();
        DurumCubuguOlustur();

        _icerikPaneli.Dock = DockStyle.Fill;
        _icerikPaneli.BorderStyle = DevExpress.XtraEditors.Controls.BorderStyles.NoBorder;

        // Sıra önemli: önce doldurulan alan, sonra alt ve üst çubuklar eklenir.
        Controls.Add(_icerikPaneli);
        Controls.Add(_durumCubugu);
        Controls.Add(_ribbon);
        Ribbon = _ribbon;
        StatusBar = _durumCubugu;

        ModulDugmeleriniBagla();
        Shown += (_, _) => ModulGoster<GirisModulu>();
    }

    /// <summary>Ribbon düğmelerini açacakları modüllere bağlar.</summary>
    private void ModulDugmeleriniBagla()
    {
        _btnAnaSayfa.ItemClick += (_, _) => ModulGoster<GirisModulu>();
        _btnYenile.ItemClick += (_, _) => AktifModuluYenile();
        _btnMasaPlani.ItemClick += (_, _) => ModulGoster<MasaPlaniModulu>();
        _btnSiparisler.ItemClick += (_, _) => ModulGoster<AcikSiparislerModulu>();
        _btnKategoriler.ItemClick += (_, _) => ModulGoster<KategoriModulu>();
        _btnMenu.ItemClick += (_, _) => ModulGoster<MenuModulu>();
        _btnMasalar.ItemClick += (_, _) => ModulGoster<MasaModulu>();
        _btnPersonel.ItemClick += (_, _) => ModulGoster<PersonelModulu>();
        _btnRaporlar.ItemClick += (_, _) => ModulGoster<RaporModulu>();
        _btnAsistan.ItemClick += (_, _) => ModulGoster<AsistanModulu>();
    }

    /// <summary>
    /// T türündeki modülü içerik alanında gösterir. Generic kısıt (new()) sayesinde modül
    /// gerektiğinde burada oluşturulabilir; ilk açılışta yaratılır, sonra saklanan nesne kullanılır.
    /// </summary>
    private void ModulGoster<T>() where T : ModulTemel, new()
    {
        Mesaj.Dene(() =>
        {
            if (!_moduller.TryGetValue(typeof(T), out var modul))
            {
                modul = new T();
                _moduller[typeof(T)] = modul;
                _icerikPaneli.Controls.Add(modul);
            }

            modul.Yenile();
            modul.BringToFront();
            _aktifModul = modul;
            Text = $"Restoran Otomasyonu - {modul.Baslik}";
            DurumYaz($"{modul.Baslik} gösteriliyor.");
        });
    }

    /// <summary>Açık modülün verilerini veritabanından yeniden yükler.</summary>
    private void AktifModuluYenile()
    {
        if (_aktifModul is null)
            return;
        if (Mesaj.Dene(_aktifModul.Yenile))
            DurumYaz($"{_aktifModul.Baslik} yenilendi ({DateTime.Now:HH:mm:ss}).");
    }

    /// <summary>Ribbon sayfalarını, gruplarını ve düğmelerini oluşturur.</summary>
    private void RibbonOlustur()
    {
        _ribbon.ShowApplicationButton = DefaultBoolean.False;
        _ribbon.ToolbarLocation = RibbonQuickAccessToolbarLocation.Hidden;
        _ribbon.RibbonStyle = RibbonControlStyle.Office2019;

        var restoranSayfasi = new RibbonPage("Restoran");
        _ribbon.Pages.Add(restoranSayfasi);

        var genel = Grup(restoranSayfasi, "Genel");
        _btnAnaSayfa = Dugme(genel, "Ana Sayfa", Ikonlar.AnaSayfa);
        _btnYenile = Dugme(genel, "Yenile", Ikonlar.Yenile);

        var satis = Grup(restoranSayfasi, "Satış");
        _btnMasaPlani = Dugme(satis, "Masa Planı", Ikonlar.MasaPlani);
        _btnSiparisler = Dugme(satis, "Açık Siparişler", Ikonlar.Siparis);

        var tanimlar = Grup(restoranSayfasi, "Tanımlar");
        _btnKategoriler = Dugme(tanimlar, "Kategoriler", Ikonlar.Kategori);
        _btnMenu = Dugme(tanimlar, "Menü", Ikonlar.Menu);
        _btnMasalar = Dugme(tanimlar, "Masalar", Ikonlar.Masa);
        _btnPersonel = Dugme(tanimlar, "Personel", Ikonlar.Personel);

        var raporlar = Grup(restoranSayfasi, "Raporlar");
        _btnRaporlar = Dugme(raporlar, "Satış Raporları", Ikonlar.Rapor);
        _btnAsistan = Dugme(raporlar, "Yapay Zekâ Asistanı", Ikonlar.Asistan);

        var uygulama = Grup(restoranSayfasi, "Uygulama");
        var hakkinda = Dugme(uygulama, "Hakkında", Ikonlar.Hakkinda);
        hakkinda.ItemClick += (_, _) =>
        {
            using var pencere = new HakkindaFormu();
            pencere.ShowDialog(this);
        };
        _btnCikis = Dugme(uygulama, "Çıkış", Ikonlar.Cikis);
        _btnCikis.ItemClick += (_, _) => Close();

        // Görünüm sayfası: DevExpress temaları arasında geçiş.
        var gorunumSayfasi = new RibbonPage("Görünüm");
        _ribbon.Pages.Add(gorunumSayfasi);
        var temaGrubu = Grup(gorunumSayfasi, "Tema");
        var temaGalerisi = new SkinRibbonGalleryBarItem();
        _ribbon.Items.Add(temaGalerisi);
        temaGrubu.ItemLinks.Add(temaGalerisi);
    }

    /// <summary>Alt durum çubuğunu oluşturur.</summary>
    private void DurumCubuguOlustur()
    {
        _durumCubugu.Ribbon = _ribbon;
        _durumMetni.Caption = "Hazır";
        _tarihMetni.Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd");
        _tarihMetni.Alignment = BarItemLinkAlignment.Right;
        _ribbon.Items.AddRange(new BarItem[] { _durumMetni, _tarihMetni });
        _durumCubugu.ItemLinks.Add(_durumMetni);
        _durumCubugu.ItemLinks.Add(_tarihMetni);
    }

    /// <summary>Sayfaya yeni bir düğme grubu ekler.</summary>
    private static RibbonPageGroup Grup(RibbonPage sayfa, string baslik)
    {
        var grup = new RibbonPageGroup(baslik) { AllowTextClipping = false };
        sayfa.Groups.Add(grup);
        return grup;
    }

    /// <summary>Gruba büyük ikonlu bir düğme ekler.</summary>
    private BarButtonItem Dugme(RibbonPageGroup grup, string baslik, string ikon)
    {
        var dugme = new BarButtonItem { Caption = baslik, RibbonStyle = RibbonItemStyles.Large };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        _ribbon.Items.Add(dugme);
        grup.ItemLinks.Add(dugme);
        return dugme;
    }

    /// <summary>Durum çubuğundaki mesajı değiştirir.</summary>
    internal void DurumYaz(string mesaj) => _durumMetni.Caption = mesaj;
}
