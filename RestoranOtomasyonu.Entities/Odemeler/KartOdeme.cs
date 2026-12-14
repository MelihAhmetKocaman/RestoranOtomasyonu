namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Kredi/banka kartı ile ödeme. Güvenlik gereği kart numarasının yalnızca son 4 hanesi saklanır.
/// </summary>
public class KartOdeme : Odeme
{
    private string? _sonDortHane;
    private int _taksitSayisi = 1;

    /// <summary>Kartın son 4 hanesi (isteğe bağlı, yalnızca rakam).</summary>
    public string? SonDortHane
    {
        get => _sonDortHane;
        set
        {
            var temiz = value?.Trim();
            if (string.IsNullOrEmpty(temiz))
            {
                _sonDortHane = null;
                return;
            }
            if (temiz.Length != 4 || !temiz.All(char.IsDigit))
                throw new ArgumentException("Kartın son 4 hanesi 4 rakamdan oluşmalıdır.");
            _sonDortHane = temiz;
        }
    }

    /// <summary>Taksit sayısı (1 = tek çekim, en fazla 12).</summary>
    public int TaksitSayisi
    {
        get => _taksitSayisi;
        set => _taksitSayisi = Dogrula.Aralik(value, "Taksit sayısı", 1, 12);
    }

    /// <inheritdoc />
    public override string OdemeTuruAdi => "Kredi Kartı";

    /// <inheritdoc />
    public override string FisSatiri()
    {
        var kart = SonDortHane is null ? "" : $"**** {SonDortHane}";
        var taksit = TaksitSayisi > 1 ? $"{TaksitSayisi} taksit" : "Tek çekim";
        return base.FisSatiri() + Environment.NewLine + $"  {kart} {taksit}".TrimEnd();
    }
}
