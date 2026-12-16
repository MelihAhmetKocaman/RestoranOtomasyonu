using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraLayout;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;
using HataSaglayici = DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// Kategori, ürün, masa ve personel ekleme/düzenleme pencerelerinin ortak soyut taban sınıfı.
/// Alanlar DevExpress LayoutControl ile hizalanır; hatalı girilen alan DXErrorProvider ile
/// kırmızı simgeyle işaretlenir ve mesajı alanın yanında gösterilir.
/// Alt sınıflar yalnızca alanlarını, kaydı forma yüklemeyi, formdan okumayı ve kaydetmeyi
/// tanımlar; pencere düzeni ve kaydetme akışı burada bir kez yazılır (şablon metot).
/// </summary>
/// <typeparam name="T">Düzenlenen varlık türü.</typeparam>
public abstract class DuzenlemeFormuTemel<T> : XtraForm where T : VarlikTemel
{
    private readonly LayoutControl _yerlesim = new() { Dock = DockStyle.Fill };
    private readonly HataSaglayici _hataSaglayici;
    private readonly List<(Control Alan, string Mesaj)> _hatalar = new();
    private readonly SimpleButton _btnKaydet = new() { Text = "Kaydet", Width = 110 };
    private readonly SimpleButton _btnIptal = new() { Text = "Vazgeç", Width = 110 };
    private bool _hazirlandi;

    /// <summary>Pencereyi oluşturur.</summary>
    /// <param name="kayit">Düzenlenecek kayıt; null ise yeni kayıt açılır.</param>
    /// <param name="kayitTuru">Pencere başlığında görünen kayıt türü (ör. "Kategori").</param>
    /// <param name="yukseklik">Pencerenin iç yüksekliği (alan sayısına göre).</param>
    protected DuzenlemeFormuTemel(T? kayit, string kayitTuru, int yukseklik = 300)
    {
        Kayit = kayit;
        Text = kayit is null ? $"Yeni {kayitTuru.ToLower()}" : $"{kayitTuru} düzenle - {kayit.GorunenAd}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        ClientSize = new Size(500, yukseklik);

        _hataSaglayici = new HataSaglayici(this);

        _btnKaydet.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kaydet);
        _btnKaydet.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnIptal.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Iptal);
        _btnIptal.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnIptal.DialogResult = DialogResult.Cancel;
        _btnKaydet.Click += (_, _) => KaydetTiklandi();
        AcceptButton = _btnKaydet;
        CancelButton = _btnIptal;

        var dugmeler = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(8),
            BackColor = Color.Transparent
        };
        dugmeler.Controls.Add(_btnIptal);
        dugmeler.Controls.Add(_btnKaydet);

        Controls.Add(_yerlesim);
        Controls.Add(dugmeler);
    }

    /// <summary>
    /// Düzenlenen kayıt. Yeni kayıtta açılışta null'dır; başarılı kaydetmeden sonra
    /// veritabanındaki güncel kaydı (yeni Id'siyle) içerir.
    /// </summary>
    public T? Kayit { get; private set; }

    /// <summary>Düzenlenen kaydın Id'si; yeni kayıtta 0.</summary>
    protected int KayitId => Kayit?.Id ?? 0;

    /// <summary>Formdaki giriş alanlarını oluşturur (Alan metoduyla eklenir).</summary>
    protected abstract void AlanlariOlustur();

    /// <summary>Mevcut kaydın değerlerini alanlara yazar.</summary>
    protected abstract void Doldur(T kayit);

    /// <summary>
    /// Alanlardaki değerlerden yeni bir varlık nesnesi oluşturur. Her atama Aktar metoduyla
    /// yapılmalıdır ki hatalı alan işaretlenebilsin.
    /// </summary>
    protected abstract T FormdanOku();

    /// <summary>Doğrulanmış kaydı ilgili servis üzerinden veritabanına yazar.</summary>
    /// <returns>Veritabanındaki güncel kayıt.</returns>
    protected abstract T ServiseKaydet(T kayit);

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        if (!_hazirlandi)
        {
            _hazirlandi = true;
            _yerlesim.BeginUpdate();
            AlanlariOlustur();
            _yerlesim.Root.AddItem(new EmptySpaceItem());
            _yerlesim.EndUpdate();
            if (Kayit is not null)
                Doldur(Kayit);
        }
        base.OnLoad(e);
    }

    /// <summary>
    /// Forma etiketli bir giriş alanı ekler. Zorunlu alanların etiketine * eklenir.
    /// </summary>
    /// <param name="yukseklik">Verilirse alan bu yükseklikte sabitlenir (çok satırlı metin için).</param>
    protected TKontrol Alan<TKontrol>(string etiket, TKontrol kontrol, bool zorunlu = false, int yukseklik = 0)
        where TKontrol : Control
    {
        var oge = _yerlesim.Root.AddItem(zorunlu ? etiket + " *" : etiket, kontrol);
        oge.TextAlignMode = TextAlignModeItem.CustomSize;
        oge.TextSize = new Size(110, 0);
        if (yukseklik > 0)
        {
            oge.SizeConstraintsType = SizeConstraintsType.Custom;
            oge.MinSize = new Size(200, yukseklik);
            oge.MaxSize = new Size(0, yukseklik);
        }
        return kontrol;
    }

    /// <summary>
    /// Bir alandaki değeri varlığa aktarır. Varlığın property'si değeri ArgumentException ile
    /// reddederse mesaj o alanın yanında gösterilir ve kaydetme durdurulur.
    /// </summary>
    /// <param name="alan">Hata durumunda işaretlenecek kontrol.</param>
    /// <param name="atama">Değeri property'ye yazan işlem.</param>
    protected void Aktar(Control alan, Action atama)
    {
        try
        {
            atama();
        }
        catch (ArgumentException ex)
        {
            _hataSaglayici.SetError(alan, ex.Message, ErrorType.Critical);
            _hatalar.Add((alan, ex.Message));
        }
    }

    /// <summary>Kaydet düğmesi: alanları doğrular, geçerliyse servise kaydeder ve pencereyi kapatır.</summary>
    private void KaydetTiklandi()
    {
        _hataSaglayici.ClearErrors();
        _hatalar.Clear();

        T yeniDeger;
        try
        {
            yeniDeger = FormdanOku();
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
            return;
        }

        if (_hatalar.Count > 0)
        {
            var liste = string.Join(Environment.NewLine, _hatalar.Select(h => "• " + h.Mesaj));
            Mesaj.Uyari($"Lütfen işaretli alanları düzeltin:{Environment.NewLine}{Environment.NewLine}{liste}",
                "Eksik ya da hatalı bilgi");
            _hatalar[0].Alan.Focus();
            return;
        }

        if (Mesaj.Dene(() => Kayit = ServiseKaydet(yeniDeger)))
            DialogResult = DialogResult.OK;
    }
}
