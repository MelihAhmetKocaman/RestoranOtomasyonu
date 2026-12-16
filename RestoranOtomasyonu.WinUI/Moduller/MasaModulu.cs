using DevExpress.Data;
using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Formlar;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Masa tanımları ekranı: masa ekleme, düzenleme, silme/pasif yapma ve rezervasyon.
/// Durum sütunu masa planındaki renklerle (boş yeşil, dolu kırmızı, rezerve sarı) gösterilir.
/// </summary>
public class MasaModulu : TanimModulTemel<MasaModulu.MasaSatiri>
{
    /// <summary>Durumlara göre renkler; Gün 4'teki masa planında da aynı renkler kullanılır.</summary>
    internal static readonly IReadOnlyDictionary<MasaDurumu, Color> DurumRenkleri = new Dictionary<MasaDurumu, Color>
    {
        [MasaDurumu.Bos] = Color.FromArgb(46, 160, 67),
        [MasaDurumu.Dolu] = Color.FromArgb(215, 58, 73),
        [MasaDurumu.Rezerve] = Color.FromArgb(191, 135, 0)
    };

    private readonly MasaServisi _masaServisi = new();
    private readonly SimpleButton? _btnRezervasyon;

    /// <summary>Grid satırı.</summary>
    public sealed record MasaSatiri(int Id, string Ad, bool AktifMi, int MasaNo, string Bolum, int Kapasite,
        MasaDurumu DurumDegeri, string Durum) : ListeSatiri(Id, Ad, AktifMi);

    /// <summary>Sütunları ve rezervasyon düğmesini oluşturur.</summary>
    public MasaModulu() : base("Masa ara...")
    {
        var no = Sutun("MasaNo", "Masa no", 80);
        no.SortOrder = ColumnSortOrder.Ascending;
        Sutun("Bolum", "Bölüm", 140);
        Sutun("Kapasite", "Kapasite", 90);
        var durum = Sutun("Durum", "Durum", 110);
        Sutun("AktifMi", "Aktif", 60);

        Gorunum.RowCellStyle += (_, e) =>
        {
            if (e.Column == durum && Gorunum.GetRow(e.RowHandle) is MasaSatiri { AktifMi: true } satir)
                e.Appearance.ForeColor = DurumRenkleri[satir.DurumDegeri];
        };

        _btnRezervasyon = Dugme("Rezerve et", Ikonlar.Rezervasyon, RezervasyonTiklandi);
        _btnRezervasyon.Width = 160;
        DugmeleriGuncelle();
    }

    /// <inheritdoc />
    public override string Baslik => "Masalar";

    /// <inheritdoc />
    protected override string KayitTuru => "Masa";

    /// <inheritdoc />
    protected override string KullanimNedeni => "geçmiş siparişleri bulunduğu";

    /// <inheritdoc />
    protected override string SilmeNotu => "Dolu masa silinemez. Geçmiş siparişi olan masa silinmez, pasif yapılır.";

    /// <inheritdoc />
    protected override IEnumerable<MasaSatiri> SatirlariGetir() =>
        _masaServisi.Listele()
            .Select(m => new MasaSatiri(m.Id, m.GorunenAd, m.AktifMi, m.MasaNo, m.Bolum, m.Kapasite,
                m.Durum, Metinler.DurumAdi(m.Durum)));

    /// <inheritdoc />
    protected override int? YeniKayitAc()
    {
        // Yeni masaya ilk boş numara ve mevcut bölümler önerilir.
        var masalar = _masaServisi.Listele();
        var numaralar = masalar.Select(m => m.MasaNo).ToHashSet();
        var onerilenNo = Enumerable.Range(1, 999).First(n => !numaralar.Contains(n));
        using var form = new MasaFormu(null, onerilenNo, masalar.Select(m => m.Bolum));
        return form.ShowDialog(FindForm()) == DialogResult.OK ? form.Kayit?.Id : null;
    }

    /// <inheritdoc />
    protected override bool KayitDuzenle(int id)
    {
        var bolumler = _masaServisi.Listele().Select(m => m.Bolum);
        using var form = new MasaFormu(_masaServisi.Getir(id), bolumler: bolumler);
        return form.ShowDialog(FindForm()) == DialogResult.OK;
    }

    /// <inheritdoc />
    protected override SilmeSonucu KayitSil(int id) => _masaServisi.Sil(id);

    /// <inheritdoc />
    protected override void KayitAktiflikAyarla(int id, bool aktif) => _masaServisi.AktiflikAyarla(id, aktif);

    /// <inheritdoc />
    protected override void DugmeleriGuncelle()
    {
        base.DugmeleriGuncelle();
        // Taban sınıfın yapıcısı da bu metodu çağırır; o anda düğme henüz oluşturulmamıştır.
        if (_btnRezervasyon is null)
            return;
        var satir = SeciliSatir;
        _btnRezervasyon.Enabled = satir is { AktifMi: true } && satir.DurumDegeri != MasaDurumu.Dolu;
        _btnRezervasyon.Text = satir?.DurumDegeri == MasaDurumu.Rezerve ? "Rezervasyonu kaldır" : "Rezerve et";
    }

    /// <summary>Seçili masayı rezerve eder ya da rezervasyonunu kaldırır.</summary>
    private void RezervasyonTiklandi()
    {
        if (SeciliSatir is not { } satir)
            return;
        var rezerveEt = satir.DurumDegeri != MasaDurumu.Rezerve;
        _masaServisi.RezervasyonAyarla(satir.Id, rezerveEt);
        Yenile();
        DurumYaz(rezerveEt ? $"{satir.Ad} rezerve edildi." : $"{satir.Ad} rezervasyonu kaldırıldı.");
    }
}
