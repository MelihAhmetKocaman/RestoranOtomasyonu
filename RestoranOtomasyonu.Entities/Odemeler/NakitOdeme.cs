namespace RestoranOtomasyonu.Entities;

/// <summary>Nakit ödeme. Müşteriden alınan para ve verilecek para üstünü tutar.</summary>
public class NakitOdeme : Odeme
{
    private decimal _alinanTutar;

    /// <summary>Müşteriden alınan para (TL).</summary>
    public decimal AlinanTutar
    {
        get => _alinanTutar;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Alınan tutar sıfırdan büyük olmalıdır.");
            _alinanTutar = Math.Round(value, 2);
        }
    }

    /// <summary>Müşteriye verilecek para üstü; alınan para yetmiyorsa 0.</summary>
    public decimal ParaUstu => Math.Max(0, AlinanTutar - Tutar);

    /// <inheritdoc />
    public override string OdemeTuruAdi => "Nakit";

    /// <inheritdoc />
    public override string FisSatiri() =>
        base.FisSatiri() + Environment.NewLine +
        $"  Alınan: {AlinanTutar:N2} TL  Para üstü: {ParaUstu:N2} TL";
}
