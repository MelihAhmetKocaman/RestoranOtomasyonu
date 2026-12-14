namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Siparişteki tek bir satır: hangi üründen kaç adet, hangi fiyattan.
/// Birim fiyat sipariş anında üründen kopyalanır; böylece menü fiyatı sonradan değişse de
/// eski siparişlerin tutarı bozulmaz.
/// </summary>
public class SiparisKalemi : VarlikTemel
{
    /// <summary>Bir kalemde girilebilecek en yüksek adet.</summary>
    public const int EnFazlaAdet = 99;

    private int _urunId;
    private int _adet = 1;
    private decimal _birimFiyat;
    private string? _not;

    /// <summary>Kalemin ait olduğu sipariş (yabancı anahtar).</summary>
    public int SiparisId { get; set; }

    /// <summary>Kalemin ait olduğu sipariş.</summary>
    public Siparis? Siparis { get; set; }

    /// <summary>Sipariş edilen ürünün kimliği (yabancı anahtar).</summary>
    public int UrunId
    {
        get => _urunId;
        set => _urunId = Dogrula.PozitifId(value, "ürün");
    }

    /// <summary>Sipariş edilen ürün.</summary>
    public Urun? Urun { get; set; }

    /// <summary>Adet (1-99).</summary>
    public int Adet
    {
        get => _adet;
        set => _adet = Dogrula.Aralik(value, "Adet", 1, EnFazlaAdet);
    }

    /// <summary>Sipariş anındaki birim fiyat (TL).</summary>
    public decimal BirimFiyat
    {
        get => _birimFiyat;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Birim fiyat sıfırdan büyük olmalıdır.");
            _birimFiyat = Math.Round(value, 2);
        }
    }

    /// <summary>Mutfağa iletilecek not ("acısız", "az pişmiş" gibi, en fazla 150 karakter).</summary>
    public string? Not
    {
        get => _not;
        set => _not = Dogrula.IstegeBagliMetin(value, "Not", 150);
    }

    /// <summary>Satır tutarı = adet × birim fiyat (veritabanına yazılmaz).</summary>
    public decimal Tutar => Adet * BirimFiyat;

    /// <inheritdoc />
    public override string GorunenAd => $"{Adet} x {Urun?.Ad ?? "Ürün #" + UrunId}";
}
