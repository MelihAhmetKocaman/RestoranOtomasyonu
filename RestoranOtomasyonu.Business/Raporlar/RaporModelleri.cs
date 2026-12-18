namespace RestoranOtomasyonu.Business.Raporlar;

/// <summary>Bir günün satış özeti (rapor tablosunun ve ciro grafiğinin bir satırı).</summary>
/// <param name="Tarih">Gün (saat bilgisi yok).</param>
/// <param name="SiparisSayisi">O gün kapanan (ödenen) sipariş sayısı.</param>
/// <param name="Ciro">İndirim düşülmüş toplam satış (TL).</param>
/// <param name="Nakit">Nakit alınan tutar.</param>
/// <param name="Kart">Kartla alınan tutar.</param>
/// <param name="Indirim">Yapılan toplam indirim.</param>
public sealed record GunlukCiro(DateTime Tarih, int SiparisSayisi, decimal Ciro, decimal Nakit, decimal Kart, decimal Indirim)
{
    /// <summary>Ortalama hesap tutarı; sipariş yoksa 0.</summary>
    public decimal OrtalamaHesap => SiparisSayisi == 0 ? 0 : Math.Round(Ciro / SiparisSayisi, 2);
}

/// <summary>Bir ürünün dönem içindeki satışı (en çok satanlar listesi).</summary>
/// <param name="Urun">Ürün adı.</param>
/// <param name="Kategori">Ürünün kategorisi.</param>
/// <param name="Adet">Satılan toplam adet.</param>
/// <param name="Tutar">İndirim öncesi satış tutarı (adet × sipariş anındaki birim fiyat).</param>
public sealed record UrunSatisi(string Urun, string Kategori, int Adet, decimal Tutar);

/// <summary>Bir ödeme türüyle (Nakit, Kredi Kartı) alınan toplam tutar.</summary>
public sealed record OdemeTuruToplami(string OdemeTuru, int IslemSayisi, decimal Tutar);

/// <summary>Bir garsonun dönem içinde kapattığı siparişler.</summary>
public sealed record GarsonSatisi(string Garson, int SiparisSayisi, decimal Ciro);

/// <summary>Günün bir saatinde (ör. 19:00-19:59) kapanan siparişler; yoğun saatleri gösterir.</summary>
public sealed record SaatlikSatis(int Saat, int SiparisSayisi, decimal Ciro)
{
    /// <summary>Grafikte ve tabloda görünen saat, ör. "19:00".</summary>
    public string SaatAraligi => $"{Saat:00}:00";
}

/// <summary>
/// Seçilen tarih aralığının tüm satış raporu. Rapor ekranı, dışa aktarma ve yapay zekâ
/// gün sonu özeti aynı nesneyi kullanır.
/// </summary>
public sealed class RaporOzeti
{
    /// <summary>Raporun ilk günü.</summary>
    public required DateTime Baslangic { get; init; }

    /// <summary>Raporun son günü (dahil).</summary>
    public required DateTime Bitis { get; init; }

    /// <summary>Gün gün ciro; satış olmayan günler de 0 ile listelenir.</summary>
    public required IReadOnlyList<GunlukCiro> Gunler { get; init; }

    /// <summary>Ürünler, satılan adede göre çoktan aza.</summary>
    public required IReadOnlyList<UrunSatisi> Urunler { get; init; }

    /// <summary>Ödeme türlerine göre tahsilat.</summary>
    public required IReadOnlyList<OdemeTuruToplami> OdemeTurleri { get; init; }

    /// <summary>Garsonlara göre satış.</summary>
    public required IReadOnlyList<GarsonSatisi> Garsonlar { get; init; }

    /// <summary>Saatlere göre satış (yalnızca satış olan saatler).</summary>
    public required IReadOnlyList<SaatlikSatis> Saatler { get; init; }

    /// <summary>Dönemde iptal edilen sipariş sayısı.</summary>
    public required int IptalSayisi { get; init; }

    /// <summary>Kapanan sipariş sayısı.</summary>
    public int SiparisSayisi => Gunler.Sum(g => g.SiparisSayisi);

    /// <summary>Dönemin toplam cirosu.</summary>
    public decimal Ciro => Gunler.Sum(g => g.Ciro);

    /// <summary>Dönemde yapılan toplam indirim.</summary>
    public decimal Indirim => Gunler.Sum(g => g.Indirim);

    /// <summary>Ortalama hesap tutarı.</summary>
    public decimal OrtalamaHesap => SiparisSayisi == 0 ? 0 : Math.Round(Ciro / SiparisSayisi, 2);

    /// <summary>Dönemde hiç satış yapılmadıysa true.</summary>
    public bool BosMu => SiparisSayisi == 0;

    /// <summary>Ekranda ve dosya adlarında kullanılan dönem metni, ör. "18.12.2026" ya da "14.12.2026 - 18.12.2026".</summary>
    public string DonemMetni => Baslangic.Date == Bitis.Date
        ? $"{Baslangic:dd.MM.yyyy}"
        : $"{Baslangic:dd.MM.yyyy} - {Bitis:dd.MM.yyyy}";
}
