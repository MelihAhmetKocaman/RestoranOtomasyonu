namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Bir siparişe yapılan ödemenin soyut taban sınıfı. Nakit ve kart ödemeleri bu sınıftan türer;
/// veritabanında tek "Odemeler" tablosunda tutulur ve hangi türde olduğu bir ayırıcı sütunla anlaşılır (TPH).
/// </summary>
public abstract class Odeme : VarlikTemel
{
    private decimal _tutar;

    /// <summary>Ödemenin yapıldığı sipariş (yabancı anahtar).</summary>
    public int SiparisId { get; set; }

    /// <summary>Ödemenin yapıldığı sipariş.</summary>
    public Siparis? Siparis { get; set; }

    /// <summary>Hesaptan düşülen tutar (TL). Sıfırdan büyük olmalıdır.</summary>
    public decimal Tutar
    {
        get => _tutar;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Ödeme tutarı sıfırdan büyük olmalıdır.");
            _tutar = Math.Round(value, 2);
        }
    }

    /// <summary>Ödeme türünün okunur adı ("Nakit", "Kredi Kartı").</summary>
    public abstract string OdemeTuruAdi { get; }

    /// <summary>
    /// Fişe yazılacak satır. Alt sınıflar kendi bilgilerini ekleyerek bu metni değiştirir (override).
    /// </summary>
    public virtual string FisSatiri() => $"{OdemeTuruAdi,-12} {Tutar,10:N2} TL";

    /// <inheritdoc />
    public override string GorunenAd => $"{OdemeTuruAdi} - {Tutar:N2} TL";
}
