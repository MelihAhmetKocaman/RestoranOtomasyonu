using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using Padding = System.Windows.Forms.Padding;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;
using HataSaglayici = DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// Hesap kapatma penceresi: indirim uygulama, nakit ya da kartla ödeme alma ve para üstü hesabı.
/// Tutar kalan hesaptan az girilirse parçalı ödeme yapılır (ör. yarısı nakit, yarısı kart);
/// kalan sıfırlanınca sipariş kapanır ve masa boşalır.
/// Nakit ve kart ödemesi aynı servis metoduna soyut Odeme tipiyle gönderilir (çok biçimlilik).
/// </summary>
public class HesapFormu : XtraForm
{
    private const int NakitSecimi = 0;
    private const int KartSecimi = 1;

    private readonly SiparisServisi _siparisServisi = new();
    private readonly HataSaglayici _hataSaglayici;
    private readonly List<(Control Alan, string Mesaj)> _hatalar = new();
    private Siparis _siparis;

    private readonly LayoutControl _yerlesim = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _araToplam = new();
    private readonly LabelControl _genelToplam = new();
    private readonly LabelControl _odenen = new();
    private readonly LabelControl _kalan = new();
    private readonly SpinEdit _indirimOrani = new();
    private readonly SimpleButton _btnIndirim = new() { Text = "İndirimi uygula" };
    private readonly RadioGroup _odemeTuru = new();
    private readonly SpinEdit _tutar = new();
    private readonly SpinEdit _alinan = new();
    private readonly LabelControl _paraUstu = new();
    private readonly TextEdit _sonDortHane = new();
    private readonly SpinEdit _taksit = new();
    private readonly ListBoxControl _odemeler = new();
    private readonly SimpleButton _btnOdemeAl = new() { Text = "Ödemeyi al" };
    private readonly SimpleButton _btnVazgec = new() { Text = "Vazgeç" };

    private LayoutControlItem _alinanOgesi = null!;
    private LayoutControlItem _paraUstuOgesi = null!;
    private LayoutControlItem _kartOgesi = null!;
    private LayoutControlItem _taksitOgesi = null!;

    /// <summary>Verilen açık siparişin hesap penceresini oluşturur.</summary>
    public HesapFormu(Siparis siparis)
    {
        ArgumentNullException.ThrowIfNull(siparis);
        _siparis = siparis;
        Text = $"Hesap kapat - {siparis.Masa?.GorunenAd} (Sipariş #{siparis.Id})";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        IconOptions.Icon = Ikonlar.UygulamaSimgesi;
        MaximizeBox = MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(600, 600); // Yükseklik OnLoad'da içeriğe göre ayarlanır.
        _hataSaglayici = new HataSaglayici(this);

        AlanlariAyarla();
        YerlesimiOlustur();

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 56,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8, 10, 8, 8),
            BackColor = Color.Transparent
        };
        _btnVazgec.Size = new Size(110, 36);
        _btnVazgec.DialogResult = DialogResult.Cancel;
        _btnOdemeAl.Size = new Size(150, 36);
        _btnOdemeAl.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Para);
        _btnOdemeAl.ImageOptions.SvgImageSize = new Size(18, 18);
        _btnOdemeAl.Click += (_, _) => Mesaj.Dene(OdemeAl);
        dugmeler.Controls.Add(_btnVazgec);
        dugmeler.Controls.Add(_btnOdemeAl);
        AcceptButton = _btnOdemeAl;
        CancelButton = _btnVazgec;

        Controls.Add(_yerlesim);
        Controls.Add(dugmeler);
        Goster(siparis);
    }

    /// <summary>
    /// Hesap penceresini açar; hesap tamamen kapanırsa para üstünü söyler ve fişi gösterir.
    /// Masa planı, sipariş ekranı ve açık siparişler ekranı bu tek akışı kullanır.
    /// </summary>
    /// <returns>Hesap kapandıysa true; parçalı ödemede ya da vazgeçilirse false.</returns>
    public static bool HesabiKapat(IWin32Window sahip, int siparisId)
    {
        Siparis? kapanan;
        Odeme? sonOdeme;
        using (var form = new HesapFormu(new SiparisServisi().Getir(siparisId)))
        {
            if (form.ShowDialog(sahip) != DialogResult.OK || form.KapananSiparis is null)
                return false;
            kapanan = form.KapananSiparis;
            sonOdeme = form.SonOdeme;
        }

        var paraUstu = sonOdeme is NakitOdeme { ParaUstu: > 0 } nakit
            ? $"{Environment.NewLine}Para üstü: {nakit.ParaUstu:N2} ₺"
            : string.Empty;
        Mesaj.Bilgi($"{kapanan.Masa?.GorunenAd} hesabı kapandı: {kapanan.GenelToplam:N2} ₺{paraUstu}", "Hesap kapandı");

        using var fis = new FisFormu(kapanan);
        fis.ShowDialog(sahip);
        return true;
    }

    /// <summary>Hesap tamamen kapandıysa kapanan sipariş (fiş için); aksi hâlde null.</summary>
    public Siparis? KapananSiparis { get; private set; }

    /// <summary>Pencere açıkken alınan son nakit ödeme (para üstünü göstermek için).</summary>
    public Odeme? SonOdeme { get; private set; }

    /// <summary>Toplamları, önceki ödemeleri ve önerilen tutarı ekrana yazar.</summary>
    private void Goster(Siparis siparis)
    {
        _siparis = siparis;
        _araToplam.Text = siparis.IndirimOrani > 0
            ? $"{siparis.AraToplam:N2} ₺  (%{siparis.IndirimOrani:0.##} indirim: -{siparis.IndirimTutari:N2} ₺)"
            : $"{siparis.AraToplam:N2} ₺";
        _genelToplam.Text = $"{siparis.GenelToplam:N2} ₺";
        _odenen.Text = $"{siparis.OdenenTutar:N2} ₺";
        _kalan.Text = $"{siparis.KalanTutar:N2} ₺";
        _indirimOrani.Value = siparis.IndirimOrani;

        _odemeler.Items.Clear();
        foreach (var odeme in siparis.Odemeler)
            _odemeler.Items.Add(odeme.GorunenAd);
        if (_odemeler.Items.Count == 0)
            _odemeler.Items.Add("Henüz ödeme alınmadı.");

        _tutar.Properties.MaxValue = Math.Max(siparis.KalanTutar, 0.01m);
        _tutar.Value = siparis.KalanTutar;
        _alinan.Value = siparis.KalanTutar;
        ParaUstunuHesapla();
    }

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Pencere, tüm alanlar kaydırma çubuğu olmadan görünecek yükseklikte açılır.
        var dugmeYuksekligi = ClientSize.Height - _yerlesim.Height;
        var gereken = _yerlesim.Root.MinSize.Height + dugmeYuksekligi + 4;
        var ekran = Screen.FromControl(this).WorkingArea.Height - 60;
        ClientSize = new Size(ClientSize.Width, Math.Min(gereken, ekran));
        Shown += (_, _) => _alinan.Focus(); // Kasiyer müşteriden alınan parayı hemen yazabilsin.
    }

    /// <summary>İndirim oranını siparişe uygular; ödenecek tutar yeniden hesaplanır.</summary>
    private void IndirimUygula()
    {
        Goster(_siparisServisi.IndirimUygula(_siparis.Id, _indirimOrani.Value));
    }

    /// <summary>Ödeme türüne göre nakit ya da kart alanlarını gösterir.</summary>
    private void OdemeTuruDegisti()
    {
        var nakit = (int)_odemeTuru.EditValue == NakitSecimi;
        _alinanOgesi.Visibility = _paraUstuOgesi.Visibility = nakit ? LayoutVisibility.Always : LayoutVisibility.Never;
        _kartOgesi.Visibility = _taksitOgesi.Visibility = nakit ? LayoutVisibility.Never : LayoutVisibility.Always;
        _hataSaglayici.ClearErrors();
        ParaUstunuHesapla();
    }

    /// <summary>
    /// Alınan paradan tutarı düşerek para üstünü anlık gösterir. Kullanıcı yazarken değer henüz
    /// onaylanmamış olabileceği için kutudaki metin okunur.
    /// </summary>
    private void ParaUstunuHesapla()
    {
        var fark = Deger(_alinan) - Deger(_tutar);
        _paraUstu.Text = fark >= 0 ? $"{fark:N2} ₺" : $"Eksik: {-fark:N2} ₺";
        _paraUstu.Appearance.ForeColor = fark >= 0 ? Color.FromArgb(46, 160, 67) : Color.FromArgb(215, 58, 73);
    }

    /// <summary>
    /// Formdaki değerlerden NakitOdeme ya da KartOdeme nesnesi oluşturur ve servise gönderir.
    /// Geçersiz alanlar DXErrorProvider ile işaretlenir.
    /// </summary>
    private void OdemeAl()
    {
        _hataSaglayici.ClearErrors();
        _hatalar.Clear();

        Odeme odeme;
        if ((int)_odemeTuru.EditValue == NakitSecimi)
        {
            var nakit = new NakitOdeme();
            Aktar(_tutar, () => nakit.Tutar = _tutar.Value);
            Aktar(_alinan, () => nakit.AlinanTutar = _alinan.Value);
            if (_hatalar.Count == 0 && _alinan.Value < _tutar.Value)
                Hata(_alinan, $"Alınan para ödeme tutarından {(_tutar.Value - _alinan.Value):N2} ₺ eksik.");
            odeme = nakit;
        }
        else
        {
            var kart = new KartOdeme();
            Aktar(_tutar, () => kart.Tutar = _tutar.Value);
            Aktar(_sonDortHane, () => kart.SonDortHane = _sonDortHane.Text);
            Aktar(_taksit, () => kart.TaksitSayisi = Convert.ToInt32(_taksit.Value));
            odeme = kart;
        }

        if (_hatalar.Count > 0)
        {
            var liste = string.Join(Environment.NewLine, _hatalar.Select(h => "• " + h.Mesaj));
            Mesaj.Uyari($"Lütfen işaretli alanları düzeltin:{Environment.NewLine}{Environment.NewLine}{liste}",
                "Eksik ya da hatalı bilgi");
            _hatalar[0].Alan.Focus();
            return;
        }

        var guncel = _siparisServisi.OdemeAl(_siparis.Id, odeme);
        SonOdeme = odeme;
        if (guncel.Durum == SiparisDurumu.Odendi)
        {
            KapananSiparis = guncel;
            DialogResult = DialogResult.OK;
            return;
        }

        Goster(guncel);
        Mesaj.Bilgi($"{odeme.GorunenAd} alındı.{Environment.NewLine}Kalan tutar: {guncel.KalanTutar:N2} ₺",
            "Parçalı ödeme");
    }

    /// <summary>Değeri ödeme nesnesine aktarır; property reddederse alanı işaretler.</summary>
    private void Aktar(Control alan, Action atama)
    {
        try
        {
            atama();
        }
        catch (ArgumentException ex)
        {
            Hata(alan, ex.Message);
        }
    }

    private void Hata(Control alan, string mesaj)
    {
        _hataSaglayici.SetError(alan, mesaj, ErrorType.Critical);
        _hatalar.Add((alan, mesaj));
    }

    /// <summary>Giriş alanlarının biçim ve sınırlarını ayarlar.</summary>
    private void AlanlariAyarla()
    {
        var buyuk = new Font("Segoe UI Semibold", 14f);
        _genelToplam.Appearance.Font = buyuk;
        _kalan.Appearance.Font = buyuk;
        _kalan.Appearance.ForeColor = Color.FromArgb(215, 58, 73);
        _paraUstu.Appearance.Font = buyuk;

        ParaAlani(_tutar);
        ParaAlani(_alinan);
        _alinan.Properties.MaxValue = 1_000_000m;
        _tutar.EditValueChanged += (_, _) => ParaUstunuHesapla();
        _alinan.EditValueChanged += (_, _) => ParaUstunuHesapla();

        _indirimOrani.Properties.MinValue = 0;
        _indirimOrani.Properties.MaxValue = Siparis.EnFazlaIndirimOrani;
        _indirimOrani.Properties.Increment = 5;
        _btnIndirim.Click += (_, _) => Mesaj.Dene(IndirimUygula);

        _odemeTuru.Properties.Items.AddRange(new[]
        {
            new RadioGroupItem(NakitSecimi, "Nakit"),
            new RadioGroupItem(KartSecimi, "Kredi / banka kartı")
        });
        _odemeTuru.Properties.Columns = 2;
        _odemeTuru.EditValue = NakitSecimi;
        _odemeTuru.EditValueChanged += (_, _) => OdemeTuruDegisti();

        _sonDortHane.Properties.MaxLength = 4;
        _sonDortHane.Properties.NullValuePrompt = "İsteğe bağlı, ör. 1234";
        // Yalnızca rakam yazılabilsin; kalan kontrolü KartOdeme.SonDortHane property'si yapar.
        _sonDortHane.KeyPress += (_, e) => e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);

        _taksit.Properties.MinValue = 1;
        _taksit.Properties.MaxValue = 12;
        _taksit.Properties.IsFloatValue = false;
        _taksit.Value = 1;
    }

    /// <summary>Kutudaki metni sayıya çevirir; çevrilemezse kutunun onaylı değerini döndürür.</summary>
    private static decimal Deger(SpinEdit alan) =>
        decimal.TryParse(alan.Text, System.Globalization.NumberStyles.Number,
            System.Globalization.CultureInfo.CurrentCulture, out var sayi) ? sayi : alan.Value;

    private static void ParaAlani(SpinEdit alan)
    {
        alan.TextChanged += (_, _) => (alan.FindForm() as HesapFormu)?.ParaUstunuHesapla();
        alan.Properties.MinValue = 0;
        alan.Properties.Increment = 10;
        alan.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        alan.Properties.DisplayFormat.FormatString = "N2";
        alan.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
        alan.Properties.EditFormat.FormatString = "N2";
    }

    /// <summary>Alanları LayoutControl gruplarına yerleştirir.</summary>
    private void YerlesimiOlustur()
    {
        _yerlesim.BeginUpdate();
        var hesap = _yerlesim.Root.AddGroup("Hesap");
        Oge(hesap, "Ara toplam", _araToplam);
        Oge(hesap, "Genel toplam", _genelToplam);
        Oge(hesap, "Ödenen", _odenen);
        Oge(hesap, "Kalan", _kalan);

        var indirim = _yerlesim.Root.AddGroup("İndirim (%0-50)");
        var oranOgesi = Oge(indirim, "İndirim oranı (%)", _indirimOrani);
        var dugmeOgesi = indirim.AddItem(string.Empty, _btnIndirim);
        dugmeOgesi.TextVisible = false;
        dugmeOgesi.Move(oranOgesi, InsertType.Right);

        var odeme = _yerlesim.Root.AddGroup("Ödeme");
        Oge(odeme, "Ödeme türü", _odemeTuru);
        Oge(odeme, "Tutar", _tutar);
        _alinanOgesi = Oge(odeme, "Alınan para", _alinan);
        _paraUstuOgesi = Oge(odeme, "Para üstü", _paraUstu);
        _kartOgesi = Oge(odeme, "Kartın son 4 hanesi", _sonDortHane);
        _taksitOgesi = Oge(odeme, "Taksit sayısı", _taksit);

        var gecmis = _yerlesim.Root.AddGroup("Alınan ödemeler");
        var listeOgesi = gecmis.AddItem(string.Empty, _odemeler);
        listeOgesi.TextVisible = false;
        listeOgesi.SizeConstraintsType = SizeConstraintsType.Custom;
        listeOgesi.MinSize = new Size(100, 70);
        listeOgesi.MaxSize = new Size(0, 70);

        _kartOgesi.Visibility = _taksitOgesi.Visibility = LayoutVisibility.Never;
        _yerlesim.EndUpdate();
    }

    private static LayoutControlItem Oge(LayoutControlGroup grup, string etiket, Control kontrol)
    {
        var oge = grup.AddItem(etiket, kontrol);
        oge.TextAlignMode = TextAlignModeItem.CustomSize;
        oge.TextSize = new Size(140, 0);
        return oge;
    }
}
