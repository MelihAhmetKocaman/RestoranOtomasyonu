namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Menüdeki ürün grubu (Çorbalar, Ana Yemekler, İçecekler...). Bir kategoride birden çok ürün bulunur.
/// </summary>
public class Kategori : VarlikTemel, IPasifYapilabilir
{
    private string _ad = string.Empty;
    private string? _aciklama;
    private int _siraNo;

    /// <summary>Kategori adı (2-50 karakter, benzersiz).</summary>
    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.ZorunluMetin(value, "Kategori adı", 2, 50);
    }

    /// <summary>İsteğe bağlı kısa açıklama (en fazla 200 karakter).</summary>
    public string? Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrula.IstegeBagliMetin(value, "Açıklama", 200);
    }

    /// <summary>Menüde gösterilme sırası (0-999).</summary>
    public int SiraNo
    {
        get => _siraNo;
        set => _siraNo = Dogrula.Aralik(value, "Sıra numarası", 0, 999);
    }

    /// <inheritdoc />
    public bool AktifMi { get; set; } = true;

    /// <summary>Bu kategoriye bağlı ürünler (1-N ilişki).</summary>
    public ICollection<Urun> Urunler { get; set; } = new List<Urun>();

    /// <inheritdoc />
    public override string GorunenAd => Ad;
}
