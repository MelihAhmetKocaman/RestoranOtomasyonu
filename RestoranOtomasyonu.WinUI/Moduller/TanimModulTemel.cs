using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Tanım ekranlarında (kategori, ürün, masa, personel) grid'in bir satırı. Ortak alanlar burada,
/// ekrana özgü sütunlar alt kayıtlarda (record kalıtımı) tanımlanır.
/// </summary>
/// <param name="Id">Kaydın kimliği.</param>
/// <param name="Ad">Onay ve bilgi mesajlarında kullanılan kısa ad.</param>
/// <param name="AktifMi">Kayıt aktif mi (pasif satırlar gri gösterilir).</param>
public abstract record ListeSatiri(int Id, string Ad, bool AktifMi);

/// <summary>
/// Kayıt listeleyen ve ekleme/düzenleme/silme/pasif yapma işlemlerini sunan tüm tanım
/// ekranlarının soyut taban sınıfı. Araç çubuğu, arama kutusu, grid ayarları, onay soruları ve
/// hata yönetimi burada bir kez yazılır; alt sınıflar yalnızca servise ne yapılacağını söyler.
/// </summary>
/// <typeparam name="TSatir">Grid'de gösterilen satır türü.</typeparam>
public abstract class TanimModulTemel<TSatir> : ModulTemel where TSatir : ListeSatiri
{
    private readonly FlowLayoutPanel _aracCubugu;
    private readonly SimpleButton _btnDuzenle;
    private readonly SimpleButton _btnSil;
    private readonly SimpleButton _btnAktiflik;
    private readonly CheckEdit _pasifleriGoster;

    /// <summary>Kayıtların gösterildiği DevExpress tablosu.</summary>
    protected GridControl Grid { get; } = new() { Dock = DockStyle.Fill };

    /// <summary>Tablonun görünümü (sütunlar, gruplama, arama).</summary>
    protected GridView Gorunum { get; }

    /// <summary>Ekranı oluşturur.</summary>
    /// <param name="aramaIpucu">Arama kutusunda görünen ipucu metni.</param>
    protected TanimModulTemel(string aramaIpucu)
    {
        Gorunum = new GridView(Grid);
        Grid.MainView = Gorunum;
        Grid.ViewCollection.Add(Gorunum);
        GorunumuAyarla(aramaIpucu);

        _aracCubugu = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 46,
            Padding = new Padding(0, 0, 0, 8),
            BackColor = Color.Transparent,
            WrapContents = false
        };
        Dugme("Yeni", Ikonlar.Ekle, YeniTiklandi);
        _btnDuzenle = Dugme("Düzenle", Ikonlar.Duzenle, DuzenleTiklandi);
        _btnSil = Dugme("Sil", Ikonlar.Sil, SilTiklandi);
        _btnAktiflik = Dugme("Pasif yap", Ikonlar.PasifYap, AktiflikTiklandi);
        _btnAktiflik.Width = 120;

        _pasifleriGoster = new CheckEdit
        {
            Text = "Pasif kayıtları göster",
            Checked = true,
            Width = 170,
            Margin = new Padding(16, 9, 0, 0)
        };
        _pasifleriGoster.CheckedChanged += (_, _) => PasifFiltresiniUygula();

        var baslik = new LabelControl
        {
            Text = Baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 12)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        Controls.Add(Grid);
        Controls.Add(_aracCubugu);
        Controls.Add(baslik);

        // Alt sınıfların ek düğmeleri (ör. rezervasyon) onay kutusundan önce görünsün diye en sona eklenir.
        HandleCreated += (_, _) => _aracCubugu.Controls.Add(_pasifleriGoster);
        DugmeleriGuncelle();
    }

    /// <summary>Silme/pasif yapma mesajlarında kullanılan kayıt türü (ör. "Kategori").</summary>
    protected abstract string KayitTuru { get; }

    /// <summary>
    /// Kayıt silinmeyip pasif yapıldığında kullanıcıya söylenecek neden
    /// (ör. "içinde ürün bulunduğu"). Alt sınıflar kendi kuralına göre değiştirir.
    /// </summary>
    protected virtual string KullanimNedeni => "başka kayıtlarda kullanıldığı";

    /// <summary>Silme onayında gösterilen, hangi durumda silmek yerine pasif yapılacağını anlatan not.</summary>
    protected virtual string SilmeNotu => "Başka kayıtlarda kullanılan kayıt silinmez, pasif yapılır.";

    /// <summary>Gösterilecek satırları servisten getirir.</summary>
    protected abstract IEnumerable<TSatir> SatirlariGetir();

    /// <summary>Yeni kayıt penceresini açar.</summary>
    /// <returns>Kaydedildiyse yeni kaydın Id'si, vazgeçildiyse null.</returns>
    protected abstract int? YeniKayitAc();

    /// <summary>Seçili kaydın düzenleme penceresini açar.</summary>
    /// <returns>Kayıt değiştirildiyse true.</returns>
    protected abstract bool KayitDuzenle(int id);

    /// <summary>Kaydı servis üzerinden siler (kullanımdaysa servis pasif yapar).</summary>
    protected abstract SilmeSonucu KayitSil(int id);

    /// <summary>Kaydı aktif ya da pasif yapar.</summary>
    protected abstract void KayitAktiflikAyarla(int id, bool aktif);

    /// <summary>Grid'de seçili satır; yoksa null.</summary>
    protected TSatir? SeciliSatir => Gorunum.GetFocusedRow() as TSatir;

    /// <inheritdoc />
    public sealed override void Yenile()
    {
        var seciliId = SeciliSatir?.Id;
        Grid.DataSource = SatirlariGetir().ToList();
        Gorunum.ExpandAllGroups();
        if (seciliId is int id)
            SatiraGit(id);
        DugmeleriGuncelle();
    }

    /// <summary>Verilen Id'li satırı seçer ve görünür yapar.</summary>
    protected void SatiraGit(int id)
    {
        for (var i = 0; i < Gorunum.DataRowCount; i++)
        {
            if (Gorunum.GetRow(i) is TSatir satir && satir.Id == id)
            {
                Gorunum.FocusedRowHandle = i;
                Gorunum.MakeRowVisible(i);
                return;
            }
        }
    }

    /// <summary>Görünür bir sütun ekler.</summary>
    protected GridColumn Sutun(string alan, string baslik, int genislik = 0)
    {
        var sutun = Gorunum.Columns.AddVisible(alan, baslik);
        if (genislik > 0)
            sutun.Width = genislik;
        return sutun;
    }

    /// <summary>Araç çubuğuna ikonlu bir düğme ekler. Tıklama hataları mesaj olarak gösterilir.</summary>
    protected SimpleButton Dugme(string metin, string ikon, Action islem)
    {
        var dugme = new SimpleButton { Text = metin, Width = 100, Height = 32, Margin = new Padding(0, 0, 8, 0) };
        dugme.ImageOptions.SvgImage = Ikonlar.Getir(ikon);
        dugme.ImageOptions.SvgImageSize = new Size(18, 18);
        dugme.Click += (_, _) => Mesaj.Dene(islem);
        _aracCubugu.Controls.Add(dugme);
        return dugme;
    }

    /// <summary>Durum çubuğuna mesaj yazar.</summary>
    protected void DurumYaz(string mesaj) => (FindForm() as AnaForm)?.DurumYaz(mesaj);

    /// <summary>Seçili satıra göre düğmelerin etkinliğini ve metnini günceller.</summary>
    protected virtual void DugmeleriGuncelle()
    {
        var satir = SeciliSatir;
        _btnDuzenle.Enabled = _btnSil.Enabled = _btnAktiflik.Enabled = satir is not null;
        var aktif = satir?.AktifMi ?? true;
        _btnAktiflik.Text = aktif ? "Pasif yap" : "Aktif yap";
        _btnAktiflik.ImageOptions.SvgImage = Ikonlar.Getir(aktif ? Ikonlar.PasifYap : Ikonlar.AktifYap);
    }

    private void YeniTiklandi()
    {
        if (YeniKayitAc() is not int yeniId)
            return;
        Yenile();
        SatiraGit(yeniId);
        DurumYaz($"Yeni {KayitTuru.ToLower()} eklendi.");
    }

    private void DuzenleTiklandi()
    {
        if (SeciliSatir is not { } satir)
            return;
        if (!KayitDuzenle(satir.Id))
            return;
        Yenile();
        DurumYaz($"'{satir.Ad}' güncellendi.");
    }

    private void SilTiklandi()
    {
        if (SeciliSatir is not { } satir)
            return;
        if (!Mesaj.Onay($"'{satir.Ad}' silinsin mi?{Environment.NewLine}{Environment.NewLine}{SilmeNotu}",
                $"{KayitTuru} sil"))
            return;

        var sonuc = KayitSil(satir.Id);
        Yenile();
        if (sonuc == SilmeSonucu.PasifYapildi)
            Mesaj.Bilgi($"'{satir.Ad}' {KullanimNedeni} için silinmedi, pasif yapıldı.", $"{KayitTuru} pasif yapıldı");
        DurumYaz(sonuc == SilmeSonucu.Silindi ? $"'{satir.Ad}' silindi." : $"'{satir.Ad}' pasif yapıldı.");
    }

    private void AktiflikTiklandi()
    {
        if (SeciliSatir is not { } satir)
            return;
        KayitAktiflikAyarla(satir.Id, !satir.AktifMi);
        Yenile();
        DurumYaz($"'{satir.Ad}' {(satir.AktifMi ? "pasif" : "aktif")} yapıldı.");
    }

    private void PasifFiltresiniUygula()
    {
        Gorunum.ActiveFilterString = _pasifleriGoster.Checked ? string.Empty : "[AktifMi] = True";
        DugmeleriGuncelle();
    }

    /// <summary>Grid'in ortak davranışı: salt okunur, aramalı, çift tıkla düzenleme, pasif satırlar gri.</summary>
    private void GorunumuAyarla(string aramaIpucu)
    {
        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsView.ShowIndicator = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = aramaIpucu;
        Gorunum.OptionsFind.FindMode = FindMode.Always;
        Gorunum.OptionsFind.ShowFindButton = false;
        Gorunum.OptionsFind.ShowClearButton = false;
        Gorunum.OptionsFind.ShowCloseButton = false;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;

        Gorunum.FocusedRowChanged += (_, _) => DugmeleriGuncelle();
        Gorunum.RowStyle += (_, e) =>
        {
            if (Gorunum.GetRow(e.RowHandle) is TSatir { AktifMi: false })
                e.Appearance.ForeColor = Color.Gray;
        };
        Gorunum.DoubleClick += (_, _) =>
        {
            var tiklanan = Gorunum.CalcHitInfo(Grid.PointToClient(MousePosition));
            if (tiklanan.InRow)
                Mesaj.Dene(DuzenleTiklandi);
        };
        Gorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
                Mesaj.Dene(DuzenleTiklandi);
            else if (e.KeyCode == Keys.Delete)
                Mesaj.Dene(SilTiklandi);
        };
    }
}
