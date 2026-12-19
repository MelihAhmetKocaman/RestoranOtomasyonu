using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;
using HataSaglayici = DevExpress.XtraEditors.DXErrorProvider.DXErrorProvider;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// Bir masanın sipariş (adisyon) ekranı. Solda satıştaki ürünler kategorilerine göre gruplanmış
/// olarak, sağda siparişin kalemleri ve hesap özeti bulunur. Masa boşsa ilk ürün eklendiğinde
/// seçilen garson adına sipariş açılır. Her değişiklik anında veritabanına yazılır.
/// </summary>
public partial class SiparisFormu : XtraForm
{
    /// <summary>Ürün listesindeki satır.</summary>
    private sealed record UrunSatiri(int Id, string Kategori, int KategoriSira, string Ad, decimal Fiyat);

    /// <summary>Adisyon listesindeki satır.</summary>
    private sealed record KalemSatiri(int Id, string Urun, int Adet, decimal BirimFiyat, decimal Tutar, string? Not);

    private readonly SiparisServisi _siparisServisi = new();
    private readonly MenuServisi _menuServisi = new();
    private readonly PersonelServisi _personelServisi = new();
    private readonly MasaServisi _masaServisi = new();
    private readonly HataSaglayici _hataSaglayici;

    private Masa _masa;
    private Siparis? _siparis;
    private bool _yukleniyor;

    private readonly LabelControl _baslik = new() { AutoSizeMode = LabelAutoSizeMode.Horizontal };
    private readonly LookUpEdit _garson = new() { Width = 220 };
    private readonly TextEdit _siparisNotu = new() { Width = 300 };

    private readonly GridControl _urunGrid = new() { Dock = DockStyle.Fill };
    private readonly GridView _urunGorunum;
    private readonly SpinEdit _eklenecekAdet = new() { Width = 70 };
    private readonly TextEdit _kalemNotu = new() { Width = 190 };

    private readonly GridControl _kalemGrid = new() { Dock = DockStyle.Fill };
    private readonly GridView _kalemGorunum;
    private readonly SimpleButton _btnArttir = new() { Text = "+1" };
    private readonly SimpleButton _btnAzalt = new() { Text = "−1" };
    private readonly SimpleButton _btnNot = new() { Text = "Not yaz" };
    private readonly SimpleButton _btnCikar = new() { Text = "Çıkar" };

    private readonly LabelControl _araToplam = new();
    private readonly LabelControl _indirim = new();
    private readonly LabelControl _genelToplam = new();
    private readonly LabelControl _odenen = new();
    private readonly LabelControl _kalan = new();

    private readonly SimpleButton _btnMasaDegistir = new() { Text = "Masa değiştir" };
    private readonly SimpleButton _btnIptal = new() { Text = "Siparişi iptal et" };
    private readonly SimpleButton _btnKapat = new() { Text = "Kapat" };

    /// <summary>Verilen masanın sipariş ekranını oluşturur; masada açık sipariş varsa yüklenir.</summary>
    public SiparisFormu(Masa masa)
    {
        ArgumentNullException.ThrowIfNull(masa);
        _masa = masa;
        Text = $"{masa.GorunenAd} - Sipariş";
        StartPosition = FormStartPosition.CenterParent;
        IconOptions.Icon = Ikonlar.UygulamaSimgesi;
        Size = new Size(1240, 760);
        MinimumSize = new Size(1000, 620);
        ShowInTaskbar = false;
        KeyPreview = true;
        _hataSaglayici = new HataSaglayici(this);

        _urunGorunum = new GridView(_urunGrid);
        _kalemGorunum = new GridView(_kalemGrid);

        var bolme = new SplitContainerControl
        {
            Dock = DockStyle.Fill,
            SplitterPosition = 560,
            Padding = new Padding(12, 0, 12, 0)
        };
        bolme.Panel1.Controls.Add(MenuBolumuOlustur());
        bolme.Panel2.Controls.Add(AdisyonBolumuOlustur());

        Controls.Add(bolme);
        Controls.Add(UstBolumOlustur());
        Controls.Add(AltBolumOlustur());

        CancelButton = _btnKapat;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F2)
                _urunGorunum.ShowFindPanel();
        };
    }

    /// <inheritdoc />
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        Mesaj.Dene(Yukle);
    }

    /// <summary>Garsonları, menüyü ve masadaki açık siparişi veritabanından yükler.</summary>
    private void Yukle()
    {
        _yukleniyor = true;
        try
        {
            var siparis = _siparisServisi.AcikSiparisGetir(_masa.Id);
            var garsonlar = _personelServisi.GarsonlariListele();
            if (siparis?.Personel is { } acan && garsonlar.All(p => p.Id != acan.Id))
                garsonlar.Insert(0, acan);
            _garson.Properties.DataSource = garsonlar;
            _garson.EditValue = siparis?.PersonelId ?? garsonlar.FirstOrDefault()?.Id;
            _siparisNotu.EditValue = siparis?.Not;

            _urunGrid.DataSource = _menuServisi.UrunleriListele(sadeceAktifler: true)
                .Select(u => new UrunSatiri(u.Id, u.Kategori?.Ad ?? "-", u.Kategori?.SiraNo ?? 0, u.Ad, u.Fiyat))
                .ToList();
            _urunGorunum.ExpandAllGroups();
            Goster(siparis);
        }
        finally
        {
            _yukleniyor = false;
        }
    }

    /// <summary>Siparişin kalemlerini, toplamlarını ve düğmelerin durumunu ekrana yansıtır.</summary>
    private void Goster(Siparis? siparis)
    {
        _siparis = siparis;
        if (siparis?.Masa is { } masa)
            _masa = masa;

        var seciliKalem = SeciliKalem?.Id;
        _kalemGrid.DataSource = (siparis?.Kalemler ?? new List<SiparisKalemi>())
            .OrderBy(k => k.Id)
            .Select(k => new KalemSatiri(k.Id, k.Urun?.Ad ?? "-", k.Adet, k.BirimFiyat, k.Tutar, k.Not))
            .ToList();
        if (seciliKalem is int id)
            KalemeGit(id);

        Text = siparis is null ? $"{_masa.GorunenAd} - Yeni sipariş" : $"{_masa.GorunenAd} - Sipariş #{siparis.Id}";
        _baslik.Text = siparis is null
            ? $"{_masa.GorunenAd}  •  yeni sipariş (ilk ürün eklenince açılır)"
            : $"{_masa.GorunenAd}  •  Sipariş #{siparis.Id}  •  açılış {siparis.OlusturmaTarihi:HH:mm}";

        _araToplam.Text = $"{siparis?.AraToplam ?? 0:N2} ₺";
        _indirim.Text = siparis is { IndirimOrani: > 0 }
            ? $"-{siparis.IndirimTutari:N2} ₺ (%{siparis.IndirimOrani:0.##})"
            : "-";
        _genelToplam.Text = $"{siparis?.GenelToplam ?? 0:N2} ₺";
        _odenen.Text = $"{siparis?.OdenenTutar ?? 0:N2} ₺";
        _kalan.Text = $"{siparis?.KalanTutar ?? 0:N2} ₺";

        DugmeleriGuncelle();
    }

    /// <summary>Adisyonda seçili kalem; yoksa null.</summary>
    private KalemSatiri? SeciliKalem => _kalemGorunum.GetFocusedRow() as KalemSatiri;

    /// <summary>Seçime ve siparişin durumuna göre düğmeleri açar/kapatır.</summary>
    private void DugmeleriGuncelle()
    {
        var kalemVar = SeciliKalem is not null && _siparis is not null;
        _btnArttir.Enabled = _btnAzalt.Enabled = _btnNot.Enabled = _btnCikar.Enabled = kalemVar;
        _btnIptal.Enabled = _btnMasaDegistir.Enabled = _siparis is not null;
        SiparisDugmeleriniGuncelle();
    }

    /// <summary>
    /// Hesap kapatma düğmelerinin durumu. Partial metot: hesap bölümü (SiparisFormu.Hesap.cs)
    /// eklenmemişse derleyici bu çağrıyı tamamen kaldırır.
    /// </summary>
    partial void SiparisDugmeleriniGuncelle();

    /// <summary>Verilen kalemi adisyonda seçer.</summary>
    private void KalemeGit(int kalemId)
    {
        for (var i = 0; i < _kalemGorunum.DataRowCount; i++)
        {
            if (_kalemGorunum.GetRow(i) is KalemSatiri { } satir && satir.Id == kalemId)
            {
                _kalemGorunum.FocusedRowHandle = i;
                return;
            }
        }
    }

    #region İşlemler

    /// <summary>
    /// Seçili ürünü adet ve notuyla siparişe ekler. Masada sipariş yoksa önce seçili garson
    /// adına sipariş açılır.
    /// </summary>
    private void UrunEkle()
    {
        if (_urunGorunum.GetFocusedRow() is not UrunSatiri urun)
            return;

        _hataSaglayici.ClearErrors();
        if (_siparis is null)
        {
            if (_garson.EditValue is not int garsonId)
            {
                _hataSaglayici.SetError(_garson, "Siparişi açacak garsonu seçin.", ErrorType.Critical);
                Mesaj.Uyari("Sipariş açmak için önce garson seçmelisiniz.", "Garson seçilmedi");
                _garson.Focus();
                return;
            }
            Goster(_siparisServisi.SiparisAc(_masa.Id, garsonId, _siparisNotu.Text));
        }

        var adet = Convert.ToInt32(_eklenecekAdet.Value);
        var siparis = _siparisServisi.KalemEkle(_siparis!.Id, urun.Id, adet, _kalemNotu.Text);
        _eklenecekAdet.Value = 1;
        _kalemNotu.EditValue = null;
        Goster(siparis);
        var eklenen = siparis.Kalemler.OrderByDescending(k => k.Id).FirstOrDefault(k => k.UrunId == urun.Id);
        if (eklenen is not null)
            KalemeGit(eklenen.Id);
    }

    /// <summary>Seçili kalemin adedini verilen miktar kadar değiştirir (0'a inerse kalem çıkar).</summary>
    private void AdetDegistir(int fark)
    {
        if (_siparis is null || SeciliKalem is not { } kalem)
            return;
        var yeniAdet = kalem.Adet + fark;
        if (yeniAdet == 0 && !Mesaj.Onay($"'{kalem.Urun}' siparişten çıkarılsın mı?", "Kalem çıkar"))
            return;
        Goster(_siparisServisi.KalemAdediAyarla(_siparis.Id, kalem.Id, yeniAdet));
    }

    /// <summary>Seçili kalemi tamamen siparişten çıkarır.</summary>
    private void KalemiCikar()
    {
        if (_siparis is null || SeciliKalem is not { } kalem)
            return;
        if (!Mesaj.Onay($"{kalem.Adet} x '{kalem.Urun}' siparişten çıkarılsın mı?", "Kalem çıkar"))
            return;
        Goster(_siparisServisi.KalemAdediAyarla(_siparis.Id, kalem.Id, 0));
    }

    /// <summary>Seçili kaleme mutfak notu yazdırır ("acısız", "az pişmiş" gibi).</summary>
    private void KalemNotuYaz()
    {
        if (_siparis is null || SeciliKalem is not { } kalem)
            return;
        var not = XtraInputBox.Show($"'{kalem.Urun}' için mutfak notu (boş bırakılırsa not silinir):",
            "Kalem notu", kalem.Not ?? string.Empty);
        if (not is null)
            return;
        Goster(_siparisServisi.KalemNotuDegistir(_siparis.Id, kalem.Id, not));
    }

    /// <summary>Garson kutusu değişince açık siparişin garsonunu günceller.</summary>
    private void GarsonDegisti()
    {
        _hataSaglayici.SetError(_garson, null);
        if (_yukleniyor || _siparis is null || _garson.EditValue is not int garsonId || garsonId == _siparis.PersonelId)
            return;
        Goster(_siparisServisi.GarsonDegistir(_siparis.Id, garsonId));
    }

    /// <summary>Sipariş notu kutusundan çıkılınca notu kaydeder.</summary>
    private void SiparisNotuDegisti()
    {
        if (_siparis is null || (_siparis.Not ?? string.Empty) == _siparisNotu.Text.Trim())
            return;
        Goster(_siparisServisi.NotGuncelle(_siparis.Id, _siparisNotu.Text));
    }

    /// <summary>Siparişi boş ve aktif başka bir masaya taşır.</summary>
    private void MasaDegistir()
    {
        if (_siparis is null)
            return;
        var bosMasalar = _masaServisi.Listele(sadeceAktifler: true)
            .Where(m => m.Durum != MasaDurumu.Dolu)
            .ToList();
        if (bosMasalar.Count == 0)
        {
            Mesaj.Uyari("Siparişin taşınabileceği boş masa yok.");
            return;
        }

        var secim = new LookUpEdit();
        secim.Properties.DataSource = bosMasalar.Select(m => new { m.Id, Ad = $"{m.GorunenAd} ({m.Bolum}, {m.Kapasite} kişilik)" }).ToList();
        secim.Properties.DisplayMember = "Ad";
        secim.Properties.ValueMember = "Id";
        secim.Properties.ShowHeader = false;
        secim.Properties.NullText = "Masa seçin";
        var arguman = new XtraInputBoxArgs
        {
            Caption = "Masa değiştir",
            Prompt = $"Sipariş #{_siparis.Id} hangi masaya taşınsın?",
            Editor = secim,
            DefaultResponse = bosMasalar[0].Id
        };
        if (XtraInputBox.Show(arguman) is not int yeniMasaId)
            return;

        var eskiMasa = _masa.GorunenAd;
        Goster(_siparisServisi.MasaDegistir(_siparis.Id, yeniMasaId));
        Mesaj.Bilgi($"Sipariş {eskiMasa} masasından {_masa.GorunenAd} masasına taşındı.", "Masa değiştirildi");
    }

    /// <summary>Ödeme alınmamış siparişi onay alarak iptal eder ve ekranı kapatır.</summary>
    private void SiparisiIptalEt()
    {
        if (_siparis is null)
            return;
        if (!Mesaj.Onay($"Sipariş #{_siparis.Id} ({_siparis.GenelToplam:N2} ₺) iptal edilsin mi?{Environment.NewLine}" +
                        "Masa boşaltılır; bu işlem geri alınamaz.", "Siparişi iptal et"))
            return;
        _siparisServisi.Iptal(_siparis.Id);
        _siparis = null;
        DialogResult = DialogResult.OK;
    }

    /// <inheritdoc />
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Hiç ürün eklenmeden açık kalan sipariş masayı boş yere dolu göstermesin.
        if (_siparis is { AcikMi: true, Kalemler.Count: 0, Odemeler.Count: 0 })
            Mesaj.Dene(() => _siparisServisi.Iptal(_siparis.Id));
        base.OnFormClosing(e);
    }

    #endregion

    #region Ekran düzeni

    /// <summary>Üst bölüm: masa/sipariş başlığı, garson seçimi ve sipariş notu.</summary>
    private Control UstBolumOlustur()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 64,
            Padding = new Padding(12, 14, 12, 8),
            WrapContents = false,
            BackColor = Color.Transparent
        };
        _baslik.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        _baslik.Margin = new Padding(0, 2, 32, 0);

        _garson.Properties.DisplayMember = "AdSoyad";
        _garson.Properties.ValueMember = "Id";
        _garson.Properties.ShowHeader = false;
        _garson.Properties.ShowFooter = false;
        _garson.Properties.NullText = "Garson seçin";
        _garson.Properties.Columns.Add(new DevExpress.XtraEditors.Controls.LookUpColumnInfo("AdSoyad", "Garson"));
        _garson.EditValueChanged += (_, _) => Mesaj.Dene(GarsonDegisti);

        _siparisNotu.Properties.NullValuePrompt = "Sipariş notu (ör. doğum günü, alerji)";
        _siparisNotu.Properties.MaxLength = 250;
        _siparisNotu.Leave += (_, _) => Mesaj.Dene(SiparisNotuDegisti);

        panel.Controls.Add(_baslik);
        panel.Controls.Add(Etiket("Garson:"));
        panel.Controls.Add(_garson);
        panel.Controls.Add(Etiket("Not:"));
        panel.Controls.Add(_siparisNotu);
        return panel;
    }

    /// <summary>Sol bölüm: kategorilere göre gruplanmış, aranabilir ürün listesi ve ekleme çubuğu.</summary>
    private Control MenuBolumuOlustur()
    {
        _urunGrid.MainView = _urunGorunum;
        GorunumuAyarla(_urunGorunum);
        _urunGorunum.OptionsFind.AlwaysVisible = true;
        _urunGorunum.OptionsFind.FindNullPrompt = "Ürün ara... (F2)";
        _urunGorunum.OptionsFind.FindMode = FindMode.Always;
        _urunGorunum.OptionsFind.ShowFindButton = false;
        _urunGorunum.OptionsFind.ShowClearButton = false;
        _urunGorunum.OptionsFind.ShowCloseButton = false;

        var kategori = _urunGorunum.Columns.AddVisible("Kategori", "Kategori");
        kategori.GroupIndex = 0;
        kategori.SortMode = ColumnSortMode.Custom;
        _urunGorunum.CustomColumnSort += (_, e) =>
        {
            if (e.Column != kategori)
                return;
            var sira1 = (int)_urunGorunum.GetListSourceRowCellValue(e.ListSourceRowIndex1, "KategoriSira");
            var sira2 = (int)_urunGorunum.GetListSourceRowCellValue(e.ListSourceRowIndex2, "KategoriSira");
            e.Result = sira1.CompareTo(sira2);
            e.Handled = true;
        };
        _urunGorunum.Columns.AddVisible("Ad", "Ürün");
        Para(_urunGorunum.Columns.AddVisible("Fiyat", "Fiyat"), 90);

        _urunGorunum.DoubleClick += (_, _) =>
        {
            var tiklanan = _urunGorunum.CalcHitInfo(_urunGrid.PointToClient(MousePosition));
            if (tiklanan.InRow)
                Mesaj.Dene(UrunEkle);
        };
        _urunGorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                Mesaj.Dene(UrunEkle);
        };

        _eklenecekAdet.Properties.MinValue = 1;
        _eklenecekAdet.Properties.MaxValue = SiparisKalemi.EnFazlaAdet;
        _eklenecekAdet.Properties.IsFloatValue = false;
        _eklenecekAdet.Value = 1;
        _kalemNotu.Properties.NullValuePrompt = "Not (ör. acısız)";
        _kalemNotu.Properties.MaxLength = 150;
        var btnEkle = Dugme("Siparişe ekle", Ikonlar.Ekle, UrunEkle, 140);

        var cubuk = AracCubugu(DockStyle.Bottom);
        cubuk.Controls.Add(Etiket("Adet:"));
        cubuk.Controls.Add(_eklenecekAdet);
        cubuk.Controls.Add(_kalemNotu);
        cubuk.Controls.Add(btnEkle);

        var kap = new GroupControl { Text = "Menü (çift tıklayarak ekleyin)", Dock = DockStyle.Fill };
        kap.Controls.Add(_urunGrid);
        kap.Controls.Add(cubuk);
        return kap;
    }

    /// <summary>Sağ bölüm: adisyon kalemleri, kalem düğmeleri ve hesap özeti.</summary>
    private Control AdisyonBolumuOlustur()
    {
        _kalemGrid.MainView = _kalemGorunum;
        GorunumuAyarla(_kalemGorunum);
        _kalemGorunum.Columns.AddVisible("Urun", "Ürün").Width = 200;
        _kalemGorunum.Columns.AddVisible("Adet", "Adet").Width = 55;
        Para(_kalemGorunum.Columns.AddVisible("BirimFiyat", "Birim fiyat"), 90);
        Para(_kalemGorunum.Columns.AddVisible("Tutar", "Tutar"), 95);
        _kalemGorunum.Columns.AddVisible("Not", "Not").Width = 140;
        _kalemGorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();
        _kalemGorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Add or Keys.Oemplus)
                Mesaj.Dene(() => AdetDegistir(1));
            else if (e.KeyCode is Keys.Subtract or Keys.OemMinus)
                Mesaj.Dene(() => AdetDegistir(-1));
            else if (e.KeyCode == Keys.Delete)
                Mesaj.Dene(KalemiCikar);
        };

        var cubuk = AracCubugu(DockStyle.Bottom);
        KalemDugmesi(cubuk, _btnArttir, () => AdetDegistir(1), 60);
        KalemDugmesi(cubuk, _btnAzalt, () => AdetDegistir(-1), 60);
        KalemDugmesi(cubuk, _btnNot, KalemNotuYaz, 100);
        KalemDugmesi(cubuk, _btnCikar, KalemiCikar, 100);
        _btnNot.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Duzenle);
        _btnCikar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Sil);

        var ozet = new TableLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 180,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(8, 6, 12, 6),
            BackColor = Color.Transparent
        };
        ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        ozet.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        OzetSatiri(ozet, 0, "Ara toplam", _araToplam);
        OzetSatiri(ozet, 1, "İndirim", _indirim);
        OzetSatiri(ozet, 2, "Genel toplam", _genelToplam, vurgulu: true);
        OzetSatiri(ozet, 3, "Ödenen", _odenen);
        OzetSatiri(ozet, 4, "Kalan", _kalan, vurgulu: true);

        var kap = new GroupControl { Text = "Adisyon", Dock = DockStyle.Fill };
        kap.Controls.Add(_kalemGrid);
        kap.Controls.Add(cubuk);
        kap.Controls.Add(ozet);
        return kap;
    }

    /// <summary>Alt bölüm: siparişle ilgili genel düğmeler.</summary>
    private FlowLayoutPanel AltBolumOlustur()
    {
        var panel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 58,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(12, 10, 12, 8),
            BackColor = Color.Transparent,
            Name = "AltBolum"
        };
        _btnKapat.Size = new Size(110, 36);
        _btnKapat.DialogResult = DialogResult.OK;
        _btnKapat.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Cikis);
        _btnKapat.ImageOptions.SvgImageSize = new Size(18, 18);
        KalemDugmesi(panel, _btnIptal, SiparisiIptalEt, 160);
        _btnIptal.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Iptal);
        KalemDugmesi(panel, _btnMasaDegistir, MasaDegistir, 150);
        _btnMasaDegistir.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.MasaPlani);
        panel.Controls.Add(_btnKapat);
        panel.Controls.SetChildIndex(_btnKapat, 0);
        HesapDugmesiniEkle(panel);
        return panel;
    }

    /// <summary>Hesap kapatma düğmesini alt bölüme ekler (SiparisFormu.Hesap.cs).</summary>
    partial void HesapDugmesiniEkle(FlowLayoutPanel panel);

    /// <summary>İki listenin ortak görünüm ayarları: salt okunur, gösterge sütunu yok.</summary>
    private static void GorunumuAyarla(GridView gorunum)
    {
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.OptionsCustomization.AllowGroup = false;
        gorunum.RowHeight = 28;
    }

    /// <summary>Sütunu Türk lirası biçiminde gösterir.</summary>
    private static void Para(GridColumn sutun, int genislik)
    {
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "N2";
        sutun.Width = genislik;
    }

    private static FlowLayoutPanel AracCubugu(DockStyle yer) => new()
    {
        Dock = yer,
        Height = 46,
        Padding = new Padding(6, 8, 6, 4),
        WrapContents = false,
        BackColor = Color.Transparent
    };

    private static LabelControl Etiket(string metin) => new() { Text = metin, Margin = new Padding(8, 5, 6, 0) };

    private static SimpleButton Dugme(string metin, string ikon, Action islem, int genislik)
    {
        var dugme = new SimpleButton { Text = metin };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        KalemDugmesi(null, dugme, islem, genislik);
        return dugme;
    }

    private static void KalemDugmesi(Control? kap, SimpleButton dugme, Action islem, int genislik)
    {
        dugme.Size = new Size(genislik, 32);
        dugme.Margin = new Padding(0, 0, 8, 0);
        dugme.ImageOptions.SvgImageSize = new Size(16, 16);
        dugme.Click += (_, _) => Mesaj.Dene(islem);
        kap?.Controls.Add(dugme);
    }

    private static void OzetSatiri(TableLayoutPanel tablo, int satir, string baslik, LabelControl deger, bool vurgulu = false)
    {
        var etiket = new LabelControl { Text = baslik, Anchor = AnchorStyles.Left };
        deger.Anchor = AnchorStyles.Right;
        deger.Text = "0,00 ₺";
        var yazi = new Font("Segoe UI", vurgulu ? 13f : 10.5f, vurgulu ? FontStyle.Bold : FontStyle.Regular);
        etiket.Appearance.Font = deger.Appearance.Font = yazi;
        tablo.RowStyles.Add(new RowStyle(SizeType.Percent, 20));
        tablo.Controls.Add(etiket, 0, satir);
        tablo.Controls.Add(deger, 1, satir);
    }

    #endregion
}
