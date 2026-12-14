namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Restorandaki bir masa. Masa numarası benzersizdir; durumu masa planında renk olarak gösterilir.
/// </summary>
public class Masa : VarlikTemel, IPasifYapilabilir
{
    private int _masaNo;
    private int _kapasite = 4;
    private string _bolum = "Salon";

    /// <summary>Masanın üzerindeki numara (1-999).</summary>
    public int MasaNo
    {
        get => _masaNo;
        set => _masaNo = Dogrula.Aralik(value, "Masa numarası", 1, 999);
    }

    /// <summary>Kaç kişilik olduğu (1-20).</summary>
    public int Kapasite
    {
        get => _kapasite;
        set => _kapasite = Dogrula.Aralik(value, "Kapasite", 1, 20);
    }

    /// <summary>Masanın bulunduğu bölüm (Salon, Bahçe, Teras...).</summary>
    public string Bolum
    {
        get => _bolum;
        set => _bolum = Dogrula.ZorunluMetin(value, "Bölüm", 2, 30);
    }

    /// <summary>Masanın anlık durumu (boş, dolu, rezerve).</summary>
    public MasaDurumu Durum { get; set; } = MasaDurumu.Bos;

    /// <inheritdoc />
    public bool AktifMi { get; set; } = true;

    /// <summary>Bu masada açılmış siparişler (1-N ilişki).</summary>
    public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

    /// <inheritdoc />
    public override string GorunenAd => $"Masa {MasaNo}";
}
