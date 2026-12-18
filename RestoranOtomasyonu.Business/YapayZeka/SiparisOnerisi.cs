using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.YapayZeka;

/// <summary>Yapay zekânın menüdeki bir ürüne eşlediği sipariş satırı.</summary>
/// <param name="UrunId">Menüdeki ürünün kimliği (her zaman veritabanında var olan bir ürün).</param>
/// <param name="UrunAdi">Ürünün menüdeki adı.</param>
/// <param name="Kategori">Ürünün kategorisi.</param>
/// <param name="Adet">Adet (1-99).</param>
/// <param name="BirimFiyat">Menüdeki güncel fiyat.</param>
/// <param name="Not">Mutfak notu ("acısız" gibi), yoksa null.</param>
/// <param name="Istenen">Garsonun metninde bu ürüne karşılık gelen ifade ("2 adana").</param>
public sealed record OneriKalemi(int UrunId, string UrunAdi, string Kategori, int Adet, decimal BirimFiyat,
    string? Not, string Istenen)
{
    /// <summary>Satır tutarı.</summary>
    public decimal Tutar => Adet * BirimFiyat;
}

/// <summary>
/// Doğal dille yazılmış bir siparişin yapay zekâ tarafından çözümlenmiş hâli. Kullanıcı onaylamadan
/// hiçbir şey veritabanına yazılmaz; onay ekranı bu nesneyi gösterir.
/// </summary>
public sealed class SiparisOnerisi
{
    /// <summary>Garsonun yazdığı asıl metin.</summary>
    public required string Metin { get; init; }

    /// <summary>Metinde geçen ve sistemde bulunan aktif masa; masa yazılmadıysa ya da bulunamadıysa null.</summary>
    public Masa? Masa { get; init; }

    /// <summary>Metinde geçen masa numarası (bulunamasa da saklanır, kullanıcıya bildirmek için).</summary>
    public int? IstenenMasaNo { get; init; }

    /// <summary>Menüye eşlenen kalemler.</summary>
    public required IReadOnlyList<OneriKalemi> Kalemler { get; init; }

    /// <summary>Menüde karşılığı bulunamayan ya da anlaşılamayan istekler.</summary>
    public required IReadOnlyList<string> Anlasilmayanlar { get; init; }

    /// <summary>Önerinin toplam tutarı.</summary>
    public decimal Toplam => Kalemler.Sum(k => k.Tutar);

    /// <summary>Metinde masa numarası var ama böyle bir aktif masa yoksa true.</summary>
    public bool MasaBulunamadi => IstenenMasaNo is not null && Masa is null;
}
