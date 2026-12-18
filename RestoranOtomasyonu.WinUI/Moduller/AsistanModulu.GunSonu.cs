using DevExpress.XtraEditors;
using DevExpress.XtraTab;
using RestoranOtomasyonu.Business.Raporlar;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.WinUI.Yardimcilar;

namespace RestoranOtomasyonu.WinUI.Moduller;

/// <summary>
/// Asistan ekranının "Gün sonu özeti" sekmesi (partial sınıfın ikinci dosyası): seçilen günün
/// satış raporu yapay zekâya gönderilir; genel durum, öne çıkanlar ve öneriler metin olarak gelir.
/// </summary>
public partial class AsistanModulu
{
    private readonly RaporServisi _raporServisi = new();
    private readonly DateEdit _gun = new() { Width = 130, Margin = new Padding(0, 4, 12, 0) };
    private readonly SimpleButton _btnOzet = new() { Text = "Özet hazırla", Size = new Size(140, 32) };
    private readonly SimpleButton _btnKopyala = new() { Text = "Panoya kopyala", Size = new Size(140, 32) };
    private readonly LabelControl _gunBilgisi = new() { Margin = new Padding(12, 8, 0, 0) };
    private readonly MemoEdit _ozet = new() { Dock = DockStyle.Fill };
    private RaporOzeti? _gunRaporu;

    /// <summary>Gün seçimi, özet düğmesi ve sonucun yazılacağı metin alanı.</summary>
    private void GunSonuSekmesiniOlustur(XtraTabPage sayfa)
    {
        var satir = Satir(46);
        _gun.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        _gun.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        _gun.Properties.MaskSettings.UseMaskAsDisplayFormat = true;
        _gun.Properties.MaxValue = DateTime.Today;
        _gun.DateTime = DateTime.Today;
        _gun.EditValueChanged += (_, _) => Mesaj.Dene(GunSonuYenile);

        _btnOzet.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Asistan);
        _btnOzet.ImageOptions.SvgImageSize = new Size(18, 18);
        _btnOzet.Click += async (_, _) => await GunSonuOzetiAsync();
        _btnKopyala.ImageOptions.SvgImage = Ikonlar.Getir(Ikonlar.Kaydet);
        _btnKopyala.ImageOptions.SvgImageSize = new Size(16, 16);
        _btnKopyala.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_ozet.Text))
                return;
            Clipboard.SetText(_ozet.Text);
            DurumYaz("Gün sonu özeti panoya kopyalandı.");
        };
        _gunBilgisi.Appearance.ForeColor = Color.Gray;
        satir.Controls.AddRange(new Control[] { Etiket("Gün:"), _gun, _btnOzet, _btnKopyala, _gunBilgisi });

        _ozet.Properties.ReadOnly = true;
        _ozet.Properties.ScrollBars = ScrollBars.Vertical;
        _ozet.Properties.Appearance.Font = new Font("Segoe UI", 11f);
        _ozet.Properties.NullValuePrompt = "Gün sonunda \"Özet hazırla\" düğmesine basın; asistan satışları yorumlayıp öneriler verir.";
        _ozet.Properties.ShowNullValuePromptWhenFocused = true;

        var kenar = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 6, 0, 0) };
        kenar.Controls.Add(_ozet);
        sayfa.Controls.Add(kenar);
        sayfa.Controls.Add(satir);
    }

    /// <summary>Seçili günün rakamlarını sekmenin üst satırında gösterir.</summary>
    private void GunSonuYenile()
    {
        _gunRaporu = _raporServisi.GunlukRapor(_gun.DateTime);
        _gunBilgisi.Text = _gunRaporu.BosMu
            ? $"{_gunRaporu.DonemMetni}: kapanmış satış yok."
            : $"{_gunRaporu.DonemMetni}: {_gunRaporu.SiparisSayisi} sipariş, {_gunRaporu.Ciro:N2} ₺ ciro";
        _btnOzet.Enabled = !_calisiyor && !_gunRaporu.BosMu;
    }

    /// <summary>Raporu yapay zekâya gönderir ve gelen özeti metin alanına yazar.</summary>
    private async Task GunSonuOzetiAsync()
    {
        if (_calisiyor)
            return;
        Mesgul(true);
        try
        {
            GunSonuYenile();
            var rapor = _gunRaporu!;
            _ozet.Text = string.Empty;
            var metin = await _asistan.GunSonuOzetiAsync(rapor);
            _ozet.Text = $"Gün sonu özeti - {rapor.DonemMetni}{Environment.NewLine}{Environment.NewLine}{metin}";
            DurumYaz($"{rapor.DonemMetni} için gün sonu özeti hazırlandı.");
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

    /// <summary>İstek sürerken gün sonu düğmelerini kilitler.</summary>
    private void GunSonuMesgul(bool mesgul)
    {
        _btnOzet.Enabled = !mesgul && _gunRaporu is { BosMu: false };
        _btnKopyala.Enabled = !mesgul;
        _gun.Properties.ReadOnly = mesgul;
    }
}
