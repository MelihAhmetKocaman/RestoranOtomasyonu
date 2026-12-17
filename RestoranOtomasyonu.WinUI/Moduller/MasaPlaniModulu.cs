using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Formlar;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Masa planı: aktif masalar bölümlerine göre gruplanmış kutucuklar (DevExpress TileControl) olarak
/// gösterilir. Kutucuğun rengi masanın durumunu (boş yeşil, dolu kırmızı, rezerve sarı) belirtir;
/// dolu masalarda hesap tutarı, garson ve masanın ne kadar süredir açık olduğu yazılır.
/// Bir masaya tıklanınca o masanın sipariş ekranı açılır.
/// </summary>
public class MasaPlaniModulu : ModulTemel
{
    private readonly MasaServisi _masaServisi = new();
    private readonly SiparisServisi _siparisServisi = new();

    private readonly TileControl _plan = new() { Dock = DockStyle.Fill };
    private readonly LabelControl _ozet = new() { AutoSizeMode = LabelAutoSizeMode.Horizontal };

    /// <summary>Başlığı, renk açıklamasını ve masa kutucuklarının alanını oluşturur.</summary>
    public MasaPlaniModulu()
    {
        var baslik = new LabelControl
        {
            Text = Baslik,
            Dock = DockStyle.Top,
            AutoSizeMode = LabelAutoSizeMode.Vertical,
            Padding = new Padding(4, 0, 0, 8)
        };
        baslik.Appearance.Font = new Font("Segoe UI Semibold", 20f);

        var aciklama = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 34,
            BackColor = Color.Transparent,
            WrapContents = false,
            Padding = new Padding(4, 0, 0, 6)
        };
        foreach (var (durum, renk) in MasaModulu.DurumRenkleri)
            aciklama.Controls.Add(RenkEtiketi(Metinler.DurumAdi(durum), renk));
        _ozet.Margin = new Padding(24, 6, 0, 0);
        _ozet.Appearance.ForeColor = Color.Gray;
        aciklama.Controls.Add(_ozet);

        PlaniAyarla();

        Controls.Add(_plan);
        Controls.Add(aciklama);
        Controls.Add(baslik);
    }

    /// <inheritdoc />
    public override string Baslik => "Masa Planı";

    /// <inheritdoc />
    public override void Yenile()
    {
        var masalar = _masaServisi.Listele(sadeceAktifler: true);
        var siparisler = _siparisServisi.AcikSiparisleriListele().ToDictionary(s => s.MasaId);

        _plan.BeginUpdate();
        try
        {
            _plan.Groups.Clear();
            foreach (var bolum in masalar.GroupBy(m => m.Bolum).OrderBy(g => g.Min(m => m.MasaNo)))
            {
                var grup = new TileGroup { Text = bolum.Key };
                foreach (var masa in bolum.OrderBy(m => m.MasaNo))
                    grup.Items.Add(Kutucuk(masa, siparisler.GetValueOrDefault(masa.Id)));
                _plan.Groups.Add(grup);
            }
        }
        finally
        {
            _plan.EndUpdate();
        }

        var dolu = masalar.Count(m => m.Durum == MasaDurumu.Dolu);
        _ozet.Text = $"{masalar.Count} masa, {dolu} dolu  •  Açık hesaplar: {siparisler.Values.Sum(s => s.GenelToplam):N2} ₺" +
                     "  •  Siparişi açmak için masaya tıklayın.";
    }

    /// <summary>TileControl'ün görünüm ayarları ve tıklama olayı.</summary>
    private void PlaniAyarla()
    {
        _plan.AllowDrag = false;
        _plan.AllowItemHover = true;
        _plan.ShowGroupText = true;
        _plan.Orientation = Orientation.Vertical;
        _plan.VerticalContentAlignment = DevExpress.Utils.VertAlignment.Top;
        _plan.HorizontalContentAlignment = DevExpress.Utils.HorzAlignment.Near;
        _plan.ItemSize = 150;
        _plan.IndentBetweenItems = 12;
        _plan.IndentBetweenGroups = 36;
        _plan.Padding = new Padding(8);
        _plan.AppearanceGroupText.Font = new Font("Segoe UI Semibold", 13f);
        _plan.AppearanceItem.Normal.ForeColor = Color.White;
        _plan.AppearanceItem.Normal.Font = new Font("Segoe UI", 10f);

        _plan.ItemClick += (_, e) =>
        {
            if (e.Item.Tag is Masa masa)
                Mesaj.Dene(() => SiparisEkraniniAc(masa));
        };
    }

    /// <summary>Bir masa için durumuna göre renklendirilmiş kutucuk oluşturur.</summary>
    private static TileItem Kutucuk(Masa masa, Siparis? siparis)
    {
        var kutucuk = new TileItem { ItemSize = TileItemSize.Wide, Tag = masa };
        var renk = MasaModulu.DurumRenkleri[masa.Durum];
        kutucuk.AppearanceItem.Normal.BackColor = renk;
        kutucuk.AppearanceItem.Normal.BorderColor = renk;
        kutucuk.AppearanceItem.Hovered.BackColor = ControlPaint.Dark(renk, 0.1f);
        kutucuk.AppearanceItem.Hovered.BorderColor = Color.White;

        var no = new TileItemElement
        {
            Text = masa.GorunenAd,
            TextAlignment = TileItemContentAlignment.TopLeft
        };
        no.Appearance.Normal.Font = new Font("Segoe UI Semibold", 18f);
        no.Appearance.Hovered.Font = no.Appearance.Normal.Font;
        kutucuk.Elements.Add(no);

        kutucuk.Elements.Add(new TileItemElement
        {
            Text = $"{Metinler.DurumAdi(masa.Durum)} • {masa.Kapasite} kişilik",
            TextAlignment = TileItemContentAlignment.TopRight
        });

        if (siparis is not null)
        {
            var sure = DateTime.Now - siparis.OlusturmaTarihi;
            var tutar = new TileItemElement
            {
                Text = $"{siparis.GenelToplam:N2} ₺",
                TextAlignment = TileItemContentAlignment.BottomLeft
            };
            tutar.Appearance.Normal.Font = new Font("Segoe UI Semibold", 14f);
            tutar.Appearance.Hovered.Font = tutar.Appearance.Normal.Font;
            kutucuk.Elements.Add(tutar);
            kutucuk.Elements.Add(new TileItemElement
            {
                Text = $"{siparis.Personel?.Ad} • {(int)sure.TotalMinutes} dk",
                TextAlignment = TileItemContentAlignment.BottomRight
            });
        }
        else
        {
            kutucuk.Elements.Add(new TileItemElement
            {
                Text = masa.Durum == MasaDurumu.Rezerve ? "Rezervasyonlu" : "Sipariş almak için tıklayın",
                TextAlignment = TileItemContentAlignment.BottomLeft
            });
        }
        return kutucuk;
    }

    /// <summary>Masanın sipariş ekranını açar; ekran kapanınca plan yenilenir.</summary>
    private void SiparisEkraniniAc(Masa masa)
    {
        using (var form = new SiparisFormu(masa))
            form.ShowDialog(FindForm());
        Yenile();
        DurumYaz($"{masa.GorunenAd} güncellendi.");
    }

    /// <summary>Renk açıklamasındaki tek bir "■ Boş" etiketi.</summary>
    private static Control RenkEtiketi(string metin, Color renk)
    {
        var etiket = new LabelControl { Text = "■ " + metin, Margin = new Padding(0, 4, 16, 0) };
        etiket.Appearance.ForeColor = renk;
        etiket.Appearance.Font = new Font("Segoe UI Semibold", 10.5f);
        return etiket;
    }
}
