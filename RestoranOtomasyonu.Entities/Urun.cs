namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Menüde satılan ürün. Her ürün bir kategoriye bağlıdır ve sipariş kalemlerinde kullanılır.
/// </summary>
public class Urun : VarlikTemel, IPasifYapilabilir
{
    /// <summary>Bir ürün için girilebilecek en yüksek fiyat.</summary>
    public const decimal EnYuksekFiyat = 100_000m;

    private string _ad = string.Empty;
    private string? _aciklama;
    private decimal _fiyat;
    private int _kategoriId;

    /// <summary>Ürün adı (2-100 karakter). Aynı kategoride tekrar edemez.</summary>
    public string Ad
    {
        get => _ad;
        set => _ad = Dogrula.ZorunluMetin(value, "Ürün adı", 2, 100);
    }

    /// <summary>Menüde görünen kısa açıklama (en fazla 250 karakter).</summary>
    public string? Aciklama
    {
        get => _aciklama;
        set => _aciklama = Dogrula.IstegeBagliMetin(value, "Açıklama", 250);
    }

    /// <summary>Satış fiyatı (TL). Sıfırdan büyük olmalı, kuruş hassasiyetine yuvarlanır.</summary>
    public decimal Fiyat
    {
        get => _fiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Fiyat sıfırdan büyük olmalıdır.");
            if (value > EnYuksekFiyat)
                throw new ArgumentException($"Fiyat {EnYuksekFiyat:N0} TL'den büyük olamaz.");
            _fiyat = Math.Round(value, 2);
        }
    }

    /// <summary>Ürünün bağlı olduğu kategorinin kimliği (yabancı anahtar).</summary>
    public int KategoriId
    {
        get => _kategoriId;
        set => _kategoriId = Dogrula.PozitifId(value, "kategori");
    }

    /// <summary>Ürünün kategorisi (gezinti özelliği).</summary>
    public Kategori? Kategori { get; set; }

    /// <inheritdoc />
    public bool AktifMi { get; set; } = true;

    /// <summary>Bu ürünün geçtiği sipariş kalemleri.</summary>
    public ICollection<SiparisKalemi> SiparisKalemleri { get; set; } = new List<SiparisKalemi>();

    /// <inheritdoc />
    public override string GorunenAd => $"{Ad} ({Fiyat:N2} TL)";
}
