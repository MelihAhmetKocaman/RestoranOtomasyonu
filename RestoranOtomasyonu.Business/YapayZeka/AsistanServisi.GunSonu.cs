using System.Text;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.Business.Raporlar;

namespace RestoranOtomasyonu.Business.YapayZeka;

/// <summary>
/// AsistanServisi'nin gün sonu bölümü (partial sınıfın ikinci dosyası): satış raporunu yapay zekâya
/// özetletir ve işletme için öneriler alır.
/// </summary>
public partial class AsistanServisi
{
    private const string GunSonuTalimati =
        "Sen deneyimli bir restoran işletme danışmanısın. Sana bir Türk restoranının satış raporu verilecek. " +
        "Restoran sahibine Türkçe, sade ve samimi bir gün sonu değerlendirmesi yaz.\n" +
        "Biçim (markdown kullanma; yıldız, diyez, kalın yazı yok):\n" +
        "Genel durum: 2-3 cümle.\n" +
        "Öne çıkanlar:\n- en fazla 3 madde\n" +
        "Öneriler:\n- 3 somut, uygulanabilir öneri (menü, kampanya, personel, yoğun saatler gibi)\n" +
        "Yalnızca verilen rakamları kullan, rakam uydurma. Para birimi TL. En fazla 220 kelime.";

    /// <summary>
    /// Raporu yapay zekâya gönderip gün sonu özeti ve öneriler alır.
    /// </summary>
    /// <exception cref="IsKuraliException">Dönemde hiç satış yoksa.</exception>
    /// <exception cref="YapayZekaException">Yapay zekâya ulaşılamazsa.</exception>
    public async Task<string> GunSonuOzetiAsync(RaporOzeti rapor, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(rapor);
        if (rapor.BosMu)
            throw new IsKuraliException($"{rapor.DonemMetni} döneminde kapanmış satış yok; özetlenecek veri bulunamadı.");

        var satilanlar = rapor.Urunler.Select(u => u.Urun).ToHashSet();
        var satmayanlar = _menuServisi.UrunleriListele(sadeceAktifler: true)
            .Select(u => u.Ad)
            .Where(ad => !satilanlar.Contains(ad))
            .ToList();

        var metin = await _yapayZeka.MetinUretAsync(GunSonuTalimati, RaporMetni(rapor, satmayanlar), iptal)
            .ConfigureAwait(false);
        return MarkdownTemizle(metin);
    }

    /// <summary>Raporu yapay zekânın okuyacağı düz metne çevirir.</summary>
    public static string RaporMetni(RaporOzeti rapor, IReadOnlyCollection<string>? satmayanlar = null)
    {
        ArgumentNullException.ThrowIfNull(rapor);
        var m = new StringBuilder()
            .AppendLine($"Dönem: {rapor.DonemMetni} ({rapor.Gunler.Count} gün)")
            .AppendLine($"Kapanan sipariş: {rapor.SiparisSayisi}, iptal edilen: {rapor.IptalSayisi}")
            .AppendLine($"Ciro: {rapor.Ciro:N2} TL, ortalama hesap: {rapor.OrtalamaHesap:N2} TL, toplam indirim: {rapor.Indirim:N2} TL")
            .AppendLine("Ödeme türleri: " + string.Join(", ", rapor.OdemeTurleri.Select(o => $"{o.OdemeTuru} {o.Tutar:N2} TL ({o.IslemSayisi} işlem)")))
            .AppendLine("En çok satanlar: " + string.Join(", ", rapor.Urunler.Take(10).Select(u => $"{u.Urun} {u.Adet} adet ({u.Tutar:N2} TL)")))
            .AppendLine("Kategorilere göre: " + string.Join(", ", rapor.Urunler.GroupBy(u => u.Kategori)
                .Select(g => $"{g.Key} {g.Sum(u => u.Adet)} adet / {g.Sum(u => u.Tutar):N2} TL")))
            .AppendLine("Garsonlar: " + string.Join(", ", rapor.Garsonlar.Select(g => $"{g.Garson} {g.SiparisSayisi} sipariş, {g.Ciro:N2} TL")))
            .AppendLine("Saatlere göre: " + string.Join(", ", rapor.Saatler.Select(s => $"{s.SaatAraligi} {s.SiparisSayisi} sipariş/{s.Ciro:N2} TL")));
        if (rapor.Urunler.Count > 10)
            m.AppendLine("En az satanlar: " + string.Join(", ", rapor.Urunler.Skip(10).TakeLast(5).Select(u => $"{u.Urun} {u.Adet} adet")));
        if (rapor.Gunler.Count > 1)
            m.AppendLine("Günlük ciro: " + string.Join(", ", rapor.Gunler.Select(g => $"{g.Tarih:dd.MM ddd} {g.Ciro:N2} TL")));
        if (satmayanlar is { Count: > 0 })
            m.AppendLine("Menüde olup hiç satılmayanlar: " + string.Join(", ", satmayanlar));
        return m.ToString();
    }

    /// <summary>Model yine de markdown kullanırsa düz metin kutusunda çirkin görünmemesi için işaretleri temizler.</summary>
    private static string MarkdownTemizle(string metin) =>
        string.Join(Environment.NewLine, metin.Replace("**", "").Replace("__", "")
            .Replace("\r\n", "\n").Split('\n')
            .Select(satir => satir.TrimStart().StartsWith('#') ? satir.TrimStart('#', ' ') : satir)
            .Select(satir => satir.TrimStart().StartsWith("* ") ? "- " + satir.TrimStart()[2..] : satir))
            .Trim();
}
