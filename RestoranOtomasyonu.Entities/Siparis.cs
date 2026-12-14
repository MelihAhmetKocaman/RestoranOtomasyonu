namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Bir masada açılan adisyon. Bir masaya ve onu açan personele bağlıdır,
/// içinde birden çok sipariş kalemi bulunur.
/// </summary>
public class Siparis : VarlikTemel
{
    /// <summary>Uygulanabilecek en yüksek indirim yüzdesi.</summary>
    public const decimal EnFazlaIndirimOrani = 50m;

    private int _masaId;
    private int _personelId;
    private decimal _indirimOrani;
    private string? _not;
    private DateTime? _kapanisTarihi;

    /// <summary>Siparişin açıldığı masa (yabancı anahtar).</summary>
    public int MasaId
    {
        get => _masaId;
        set => _masaId = Dogrula.PozitifId(value, "masa");
    }

    /// <summary>Siparişin açıldığı masa.</summary>
    public Masa? Masa { get; set; }

    /// <summary>Siparişi açan garson (yabancı anahtar).</summary>
    public int PersonelId
    {
        get => _personelId;
        set => _personelId = Dogrula.PozitifId(value, "garson");
    }

    /// <summary>Siparişi açan garson.</summary>
    public Personel? Personel { get; set; }

    /// <summary>Siparişin durumu (açık, ödendi, iptal).</summary>
    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Acik;

    /// <summary>Hesaba uygulanan indirim yüzdesi (0-50).</summary>
    public decimal IndirimOrani
    {
        get => _indirimOrani;
        set => _indirimOrani = Dogrula.Aralik(value, "İndirim oranı", 0m, EnFazlaIndirimOrani);
    }

    /// <summary>Siparişe genel not (en fazla 250 karakter).</summary>
    public string? Not
    {
        get => _not;
        set => _not = Dogrula.IstegeBagliMetin(value, "Sipariş notu", 250);
    }

    /// <summary>Hesabın kapatıldığı an; açık siparişte boştur.</summary>
    public DateTime? KapanisTarihi
    {
        get => _kapanisTarihi;
        set
        {
            if (value.HasValue && value.Value < OlusturmaTarihi)
                throw new ArgumentException("Kapanış tarihi açılış tarihinden önce olamaz.");
            _kapanisTarihi = value;
        }
    }

    /// <summary>Siparişteki kalemler (1-N ilişki).</summary>
    public ICollection<SiparisKalemi> Kalemler { get; set; } = new List<SiparisKalemi>();

    /// <inheritdoc />
    public override string GorunenAd => $"Sipariş #{Id} - {Masa?.GorunenAd ?? "Masa ?"}";
}
