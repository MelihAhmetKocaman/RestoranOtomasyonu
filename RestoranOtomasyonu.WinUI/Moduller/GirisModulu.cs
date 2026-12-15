using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Açılışta gösterilen özet ekranı: masa doluluğu, açık siparişler ve satıştaki ürün sayısı.
/// </summary>
public class GirisModulu : ModulTemel
{
    private readonly MasaServisi _masaServisi = new();
    private readonly SiparisServisi _siparisServisi = new();
    private readonly MenuServisi _menuServisi = new();

    private readonly LabelControl _bosMasa;
    private readonly LabelControl _doluMasa;
    private readonly LabelControl _rezerveMasa;
    private readonly LabelControl _acikSiparis;
    private readonly LabelControl _acikTutar;
    private readonly LabelControl _urunSayisi;

    /// <summary>Özet kartlarını oluşturur.</summary>
    public GirisModulu()
    {
        var baslik = new LabelControl
        {
            Text = "Hoş geldiniz",
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 12)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        var kartlar = new FlowLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        _bosMasa = Kart(kartlar, "Boş masa", Color.FromArgb(46, 160, 67));
        _doluMasa = Kart(kartlar, "Dolu masa", Color.FromArgb(215, 58, 73));
        _rezerveMasa = Kart(kartlar, "Rezerve masa", Color.FromArgb(219, 171, 9));
        _acikSiparis = Kart(kartlar, "Açık sipariş", Color.FromArgb(9, 105, 218));
        _acikTutar = Kart(kartlar, "Açık hesapların toplamı", Color.FromArgb(130, 80, 223));
        _urunSayisi = Kart(kartlar, "Satıştaki ürün", Color.FromArgb(87, 96, 106));

        Controls.Add(kartlar);
        Controls.Add(baslik);
    }

    /// <inheritdoc />
    public override string Baslik => "Ana Sayfa";

    /// <inheritdoc />
    public override void Yenile()
    {
        var masalar = _masaServisi.Listele(sadeceAktifler: true);
        var acikSiparisler = _siparisServisi.AcikSiparisleriListele();

        _bosMasa.Text = masalar.Count(m => m.Durum == MasaDurumu.Bos).ToString();
        _doluMasa.Text = masalar.Count(m => m.Durum == MasaDurumu.Dolu).ToString();
        _rezerveMasa.Text = masalar.Count(m => m.Durum == MasaDurumu.Rezerve).ToString();
        _acikSiparis.Text = acikSiparisler.Count.ToString();
        _acikTutar.Text = $"{acikSiparisler.Sum(s => s.GenelToplam):N2} ₺";
        _urunSayisi.Text = _menuServisi.UrunleriListele(sadeceAktifler: true).Count.ToString();
    }

    /// <summary>Sol kenarı renkli bir özet kartı ekler ve değerin yazılacağı etiketi döndürür.</summary>
    private static LabelControl Kart(FlowLayoutPanel kap, string baslik, Color renk)
    {
        var kart = new PanelControl { Size = new Size(260, 120), Margin = new Padding(0, 0, 16, 16) };
        var serit = new Panel { Dock = DockStyle.Left, Width = 6, BackColor = renk };

        var deger = new LabelControl { Text = "-", Location = new Point(22, 18), AutoSizeMode = LabelAutoSizeMode.None, Size = new Size(225, 50) };
        deger.Appearance.Font = new Font("Segoe UI Semibold", 26f);

        var etiket = new LabelControl { Text = baslik, Location = new Point(24, 78) };
        etiket.Appearance.Font = new Font("Segoe UI", 11f);
        etiket.Appearance.ForeColor = Color.Gray;

        kart.Controls.AddRange(new Control[] { deger, etiket, serit });
        kap.Controls.Add(kart);
        return deger;
    }
}
