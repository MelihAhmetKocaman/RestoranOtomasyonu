using DevExpress.XtraEditors;
using RestoranOtomasyonu.Entities;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Formlar;

/// <summary>
/// SiparisFormu'nun hesap kapatma bölümü (partial sınıfın ikinci dosyası).
/// "Hesap kapat" düğmesi ve F9 kısayolu hesap penceresini açar.
/// </summary>
public partial class SiparisFormu
{
    private readonly SimpleButton _btnHesap = new() { Text = "Hesap kapat (F9)" };

    /// <summary>Hesap düğmesini Kapat düğmesinin hemen soluna ekler ve F9 kısayolunu bağlar.</summary>
    partial void HesapDugmesiniEkle(FlowLayoutPanel panel)
    {
        KalemDugmesi(panel, _btnHesap, HesapKapat, 170);
        _btnHesap.Size = new Size(170, 36);
        _btnHesap.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Para);
        _btnHesap.ImageOptions.SvgImageSize = new Size(18, 18);
        _btnHesap.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        panel.Controls.SetChildIndex(_btnHesap, 1);

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.F9 && _btnHesap.Enabled)
                Mesaj.Dene(HesapKapat);
        };
    }

    /// <summary>Hesap düğmesi yalnızca ürün eklenmiş açık siparişte etkin olur.</summary>
    partial void SiparisDugmeleriniGuncelle()
    {
        _btnHesap.Enabled = _siparis is { AcikMi: true, Kalemler.Count: > 0 };
    }

    /// <summary>
    /// Hesap penceresini açar. Hesap tamamen ödenirse fiş gösterilir ve sipariş ekranı kapanır;
    /// parçalı ödeme yapılıp vazgeçilirse ekran güncel kalan tutarla yenilenir.
    /// </summary>
    private void HesapKapat()
    {
        if (_siparis is null)
            return;
        SiparisNotuDegisti();

        using var form = new HesapFormu(_siparisServisi.Getir(_siparis.Id));
        var sonuc = form.ShowDialog(this);
        if (sonuc == DialogResult.OK && form.KapananSiparis is { } kapanan)
        {
            HesapKapandi(kapanan, form.SonOdeme);
            _siparis = null;
            DialogResult = DialogResult.OK;
            return;
        }
        Goster(_siparisServisi.Getir(_siparis.Id));
    }

    /// <summary>Hesap kapandıktan sonra para üstünü söyler ve fiş penceresini açar.</summary>
    private void HesapKapandi(Siparis siparis, Odeme? sonOdeme)
    {
        var paraUstu = sonOdeme is NakitOdeme { ParaUstu: > 0 } nakit
            ? $"{Environment.NewLine}Para üstü: {nakit.ParaUstu:N2} ₺"
            : string.Empty;
        Mesaj.Bilgi($"{siparis.Masa?.GorunenAd} hesabı kapandı: {siparis.GenelToplam:N2} ₺{paraUstu}", "Hesap kapandı");

        using var fis = new FisFormu(siparis);
        fis.ShowDialog(this);
    }
}
