using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraTab;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Business.YapayZeka;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Yapay zekâ asistanı ekranı. "Doğal dille sipariş" sekmesinde garson siparişi konuşur gibi yazar
/// ("masa 3'e 2 adana 1 ayran"), Gemini bunu menüdeki ürünlere eşler; kullanıcı öneriyi tabloda
/// görür, gerekirse masa/garson değiştirir ya da satır çıkarır ve onaylayınca siparişe eklenir.
/// "Gün sonu özeti" sekmesi ayrı dosyadadır (AsistanModulu.GunSonu.cs).
/// </summary>
public partial class AsistanModulu : ModulTemel
{
    private readonly AsistanServisi _asistan = new();
    private readonly MasaServisi _masaServisi = new();
    private readonly PersonelServisi _personelServisi = new();
    private readonly SiparisServisi _siparisServisi = new();

    private readonly XtraTabControl _sekmeler = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _durum = new() { Dock = DockStyle.Top, AutoSizeMode = LabelAutoSizeMode.Vertical };
    private readonly MemoEdit _metin = new() { Dock = DockStyle.Top, Height = 72 };
    private readonly SimpleButton _btnCozumle = new() { Text = "Çözümle (Ctrl+Enter)", Size = new Size(200, 32) };
    private readonly MarqueeProgressBarControl _bekleme = new() { Size = new Size(160, 18), Visible = false };
    private readonly LookUpEdit _masa = new() { Width = 160 };
    private readonly LookUpEdit _garson = new() { Width = 200 };
    private readonly GridControl _grid = new() { Dock = DockStyle.Fill };
    private readonly GridView _gorunum;
    private readonly LabelControl _anlasilmayan = new() { Dock = DockStyle.Bottom, AutoSizeMode = LabelAutoSizeMode.Vertical };
    private readonly SimpleButton _btnCikar = new() { Text = "Satırı çıkar", Size = new Size(120, 32) };
    private readonly SimpleButton _btnEkle = new() { Text = "Siparişe ekle", Size = new Size(150, 36) };

    private SiparisOnerisi? _oneri;
    private List<OneriKalemi> _kalemler = new();
    private bool _calisiyor;

    /// <summary>Sekmeleri ve doğal dille sipariş bölümünü oluşturur.</summary>
    public AsistanModulu()
    {
        var baslik = new LabelControl
        {
            Text = Baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 4)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);
        _durum.Padding = new Padding(4, 0, 0, 10);

        _gorunum = new GridView(_grid);
        _grid.MainView = _gorunum;

        var siparisSayfasi = new XtraTabPage { Text = "Doğal dille sipariş", Padding = new Padding(12) };
        SiparisSekmesiniOlustur(siparisSayfasi);
        _sekmeler.TabPages.Add(siparisSayfasi);

        var ozetSayfasi = new XtraTabPage { Text = "Gün sonu özeti", Padding = new Padding(12) };
        GunSonuSekmesiniOlustur(ozetSayfasi);
        _sekmeler.TabPages.Add(ozetSayfasi);

        Controls.Add(_sekmeler);
        Controls.Add(_durum);
        Controls.Add(baslik);
        OneriyiGoster(null);
    }

    /// <inheritdoc />
    public override string Baslik => "Yapay Zekâ Asistanı";

    /// <inheritdoc />
    public override void Yenile()
    {
        if (_asistan.HazirMi)
        {
            _durum.Text = $"Model: {_asistan.ModelAdi} (Google Gemini). Asistan yalnızca öneri yapar; siz onaylamadan hiçbir şey kaydedilmez.";
            _durum.Appearance.ForeColor = Color.Gray;
        }
        else
        {
            _durum.Text = GeminiServisi.AnahtarYokMesaji;
            _durum.Appearance.ForeColor = Color.FromArgb(191, 135, 0);
        }

        var seciliMasa = _masa.EditValue;
        var seciliGarson = _garson.EditValue;
        _masa.Properties.DataSource = _masaServisi.Listele(sadeceAktifler: true)
            .Select(m => new { m.Id, Ad = $"{m.GorunenAd} ({m.Bolum})" }).ToList();
        _garson.Properties.DataSource = _personelServisi.Listele(sadeceAktifler: true);
        _masa.EditValue = seciliMasa;
        _garson.EditValue = seciliGarson;
        GunSonuYenile();
    }

    /// <summary>Doğal dille sipariş sekmesinin denetimlerini yerleştirir.</summary>
    private void SiparisSekmesiniOlustur(XtraTabPage sayfa)
    {
        var aciklama = new LabelControl
        {
            Text = "Siparişi konuşur gibi yazın. Masa numarası, adet ve notlar (acısız, buzsuz...) anlaşılır.",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(0, 0, 0, 6)
        };
        _metin.Properties.NullValuePrompt = "Örnek: masa 3'e 2 adana 1 ayran, adanalardan biri acısız olsun";
        _metin.Properties.MaxLength = AsistanServisi.EnUzunMetin;
        _metin.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        _metin.KeyDown += (_, e) =>
        {
            if (e.Control && e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _ = CozumleAsync();
            }
        };

        var cozumSatiri = Satir(46);
        _btnCozumle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Asistan);
        _btnCozumle.ImageOptions.SvgImageSize = new Size(18, 18);
        _btnCozumle.Click += async (_, _) => await CozumleAsync();
        _bekleme.Margin = new Padding(12, 8, 0, 0);
        _bekleme.Properties.ShowTitle = true;
        _bekleme.Text = "Yapay zekâ düşünüyor...";
        cozumSatiri.Controls.AddRange(new Control[] { _btnCozumle, _bekleme });

        var secimSatiri = Satir(44);
        _masa.Properties.DisplayMember = "Ad";
        _masa.Properties.ValueMember = "Id";
        _masa.Properties.ShowHeader = _masa.Properties.ShowFooter = false;
        _masa.Properties.NullText = "Masa seçin";
        _masa.Properties.Columns.Add(new LookUpColumnInfo("Ad", "Masa"));
        _masa.EditValueChanged += (_, _) => Mesaj.Dene(MasaDegisti);
        _garson.Properties.DisplayMember = "AdSoyad";
        _garson.Properties.ValueMember = "Id";
        _garson.Properties.ShowHeader = _garson.Properties.ShowFooter = false;
        _garson.Properties.NullText = "Garson seçin";
        _garson.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Garson"));
        _garson.EditValueChanged += (_, _) => DugmeleriGuncelle();
        secimSatiri.Controls.AddRange(new Control[]
        {
            Etiket("Masa:"), _masa, Etiket("Garson:"), _garson
        });

        GorunumuAyarla();

        var altSatir = Satir(50);
        altSatir.Dock = DockStyle.Bottom;
        altSatir.FlowDirection = FlowDirection.RightToLeft;
        altSatir.Padding = new Padding(0, 10, 0, 0);
        _btnEkle.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Ekle);
        _btnEkle.ImageOptions.SvgImageSize = new Size(18, 18);
        _btnEkle.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        _btnEkle.Click += (_, _) => Mesaj.Dene(SipariseEkle);
        _btnCikar.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Sil);
        _btnCikar.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnCikar.Click += (_, _) => SatiriCikar();
        altSatir.Controls.AddRange(new Control[] { _btnEkle, _btnCikar });

        _anlasilmayan.Padding = new Padding(2, 6, 0, 0);
        _anlasilmayan.Appearance.ForeColor = Color.FromArgb(191, 135, 0);

        sayfa.Controls.Add(_grid);
        sayfa.Controls.Add(secimSatiri);
        sayfa.Controls.Add(cozumSatiri);
        sayfa.Controls.Add(_metin);
        sayfa.Controls.Add(aciklama);
        sayfa.Controls.Add(_anlasilmayan);
        sayfa.Controls.Add(altSatir);
    }

    /// <summary>
    /// Metni yapay zekâya gönderir ve önerisini gösterir. İstek sürerken arayüz donmaz (async/await),
    /// düğme pasif olur ve bekleme çubuğu görünür.
    /// </summary>
    private async Task CozumleAsync()
    {
        if (_calisiyor)
            return;
        Mesgul(true);
        try
        {
            var oneri = await _asistan.SiparisCozumleAsync(_metin.Text);
            OneriyiGoster(oneri);
            DurumYaz(oneri.Kalemler.Count == 0
                ? "Asistan menüde eşleşen ürün bulamadı."
                : $"Asistan {oneri.Kalemler.Count} kalem önerdi; kontrol edip onaylayın.");
        }
        catch (Exception ex)
        {
            Mesaj.Hata(ex);
        }
        finally
        {
            Mesgul(false);
        }
    }

    /// <summary>Öneriyi tabloya, masa ve garson kutularına yansıtır; null ise ekranı temizler.</summary>
    private void OneriyiGoster(SiparisOnerisi? oneri)
    {
        _oneri = oneri;
        _kalemler = oneri?.Kalemler.ToList() ?? new List<OneriKalemi>();
        _grid.DataSource = _kalemler;
        _gorunum.RefreshData();

        // Metinde masa yoksa önceki seçim bırakılmaz; ürünlerin yanlış masaya eklenmemesi için masa yeniden seçilmelidir.
        if (oneri is not null)
            _masa.EditValue = oneri.Masa?.Id;

        var notlar = new List<string>();
        if (oneri is { MasaBulunamadi: true })
            notlar.Add($"{oneri.IstenenMasaNo} numaralı aktif masa yok; listeden masa seçin.");
        else if (oneri is { Masa: null })
            notlar.Add("Metinde masa numarası yok; listeden masa seçin.");
        if (oneri is { Anlasilmayanlar.Count: > 0 })
            notlar.Add("Menüde karşılığı bulunamayan: " + string.Join(", ", oneri.Anlasilmayanlar));
        _anlasilmayan.Text = string.Join(Environment.NewLine, notlar);
        _anlasilmayan.Visible = notlar.Count > 0;
        DugmeleriGuncelle();
    }

    /// <summary>
    /// Masa değişince garsonu öner: masada açık sipariş varsa ürünler o siparişe eklenir ve garsonu
    /// gösterilir; yoksa seçili garson korunur, hiç seçilmemişse ilk garson önerilir.
    /// </summary>
    private void MasaDegisti()
    {
        if (_masa.EditValue is int masaId)
        {
            var acik = _siparisServisi.AcikSiparisGetir(masaId);
            if (acik is not null)
                _garson.EditValue = acik.PersonelId;
            else if (_garson.EditValue is not int)
                _garson.EditValue = _personelServisi.GarsonlariListele().FirstOrDefault()?.Id;
        }
        DugmeleriGuncelle();
    }

    /// <summary>Seçili öneri satırını listeden çıkarır (yanlış eşlenen ürün için).</summary>
    private void SatiriCikar()
    {
        if (_gorunum.GetFocusedRow() is not OneriKalemi kalem)
            return;
        _kalemler.Remove(kalem);
        _gorunum.RefreshData();
        DugmeleriGuncelle();
    }

    /// <summary>Onay alıp öneriyi seçilen masaya ekler.</summary>
    private void SipariseEkle()
    {
        if (_oneri is null || _kalemler.Count == 0)
            return;
        if (_masa.EditValue is not int masaId)
        {
            Mesaj.Uyari("Ürünlerin ekleneceği masayı seçin.", "Masa seçilmedi");
            _masa.Focus();
            return;
        }
        if (_garson.EditValue is not int garsonId)
        {
            Mesaj.Uyari("Siparişi açacak garsonu seçin.", "Garson seçilmedi");
            _garson.Focus();
            return;
        }

        var masaAdi = _masa.Text;
        var ozet = string.Join(Environment.NewLine, _kalemler.Select(k =>
            $"  {k.Adet} x {k.UrunAdi}{(k.Not is null ? "" : $" ({k.Not})")}  {k.Tutar:N2} ₺"));
        if (!Mesaj.Onay($"{masaAdi} için şu ürünler eklensin mi?{Environment.NewLine}{Environment.NewLine}{ozet}" +
                        $"{Environment.NewLine}{Environment.NewLine}Toplam: {_kalemler.Sum(k => k.Tutar):N2} ₺", "Siparişe ekle"))
            return;

        var uygulanacak = new SiparisOnerisi
        {
            Metin = _oneri.Metin,
            Masa = _oneri.Masa,
            IstenenMasaNo = _oneri.IstenenMasaNo,
            Kalemler = _kalemler,
            Anlasilmayanlar = _oneri.Anlasilmayanlar
        };
        var siparis = _asistan.OneriyiUygula(uygulanacak, masaId, garsonId);

        Mesaj.Bilgi($"{masaAdi}: {_kalemler.Sum(k => k.Adet)} ürün eklendi.{Environment.NewLine}" +
                    $"Sipariş #{siparis.Id} güncel toplamı: {siparis.GenelToplam:N2} ₺", "Sipariş eklendi");
        DurumYaz($"{masaAdi}: asistanın önerisi siparişe eklendi (Sipariş #{siparis.Id}).");
        _metin.Text = string.Empty;
        OneriyiGoster(null);
        _metin.Focus();
    }

    private void DugmeleriGuncelle()
    {
        _btnCikar.Enabled = !_calisiyor && _kalemler.Count > 0;
        _btnEkle.Enabled = !_calisiyor && _kalemler.Count > 0;
    }

    /// <summary>Yapay zekâ isteği sürerken düğmeleri kilitler ve bekleme çubuğunu gösterir.</summary>
    private void Mesgul(bool mesgul)
    {
        _calisiyor = mesgul;
        _bekleme.Visible = mesgul;
        _btnCozumle.Enabled = !mesgul;
        _metin.Properties.ReadOnly = mesgul;
        GunSonuMesgul(mesgul);
        DugmeleriGuncelle();
        Cursor = mesgul ? Cursors.AppStarting : Cursors.Default;
    }

    /// <summary>Öneri tablosunun sütunları ve toplam satırı.</summary>
    private void GorunumuAyarla()
    {
        _gorunum.OptionsBehavior.Editable = false;
        _gorunum.OptionsView.ShowGroupPanel = false;
        _gorunum.OptionsView.ShowIndicator = false;
        _gorunum.OptionsView.ShowFooter = true;
        _gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        _gorunum.RowHeight = 30;
        _gorunum.OptionsView.ShowViewCaption = true;
        _gorunum.ViewCaption = "Asistanın önerisi";
        _gorunum.OptionsFind.FindNullPrompt = string.Empty;

        _gorunum.Columns.AddVisible("UrunAdi", "Ürün").Width = 180;
        _gorunum.Columns.AddVisible("Kategori", "Kategori").Width = 140;
        var adet = _gorunum.Columns.AddVisible("Adet", "Adet");
        adet.Width = 60;
        adet.Summary.Add(SummaryItemType.Sum, "Adet", "{0} ürün");
        Para(_gorunum.Columns.AddVisible("BirimFiyat", "Birim fiyat"), false);
        Para(_gorunum.Columns.AddVisible("Tutar", "Tutar"), true);
        _gorunum.Columns.AddVisible("Not", "Not").Width = 140;
        var istenen = _gorunum.Columns.AddVisible("Istenen", "Metindeki ifade");
        istenen.Width = 200;
        istenen.AppearanceCell.ForeColor = Color.Gray;

        _gorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();
        _gorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete)
                SatiriCikar();
        };
    }

    private static void Para(DevExpress.XtraGrid.Columns.GridColumn sutun, bool toplam)
    {
        sutun.Width = 100;
        sutun.DisplayFormat.FormatType = FormatType.Numeric;
        sutun.DisplayFormat.FormatString = "N2";
        if (toplam)
            sutun.Summary.Add(SummaryItemType.Sum, sutun.FieldName, "{0:N2} ₺");
    }

    private static FlowLayoutPanel Satir(int yukseklik) => new()
    {
        Dock = DockStyle.Top,
        Height = yukseklik,
        Padding = new Padding(0, 8, 0, 4),
        BackColor = Color.Transparent,
        WrapContents = false
    };

    private static LabelControl Etiket(string metin) => new() { Text = metin, Margin = new Padding(0, 6, 6, 0) };
}
