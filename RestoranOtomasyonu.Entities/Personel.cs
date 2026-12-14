using System.Text.RegularExpressions;

namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Restoran çalışanı. Garsonlar sipariş açar; her sipariş onu açan personele bağlanır.
/// </summary>
public class Personel : VarlikTemel, IPasifYapilabilir
{
    private static readonly Regex HarfDeseni = new(@"^[\p{L} .'-]+$");
    private static readonly Regex TelefonDeseni = new(@"^0?5\d{9}$");

    private string _ad = string.Empty;
    private string _soyad = string.Empty;
    private string? _telefon;

    /// <summary>Personelin adı; yalnızca harf içerebilir.</summary>
    public string Ad
    {
        get => _ad;
        set => _ad = HarfKontrolu(Dogrula.ZorunluMetin(value, "Ad", 2, 50), "Ad");
    }

    /// <summary>Personelin soyadı; yalnızca harf içerebilir.</summary>
    public string Soyad
    {
        get => _soyad;
        set => _soyad = HarfKontrolu(Dogrula.ZorunluMetin(value, "Soyad", 2, 50), "Soyad");
    }

    /// <summary>Cep telefonu (5XXXXXXXXX biçiminde, isteğe bağlı). Boşluk ve tireler temizlenir.</summary>
    public string? Telefon
    {
        get => _telefon;
        set
        {
            var temiz = value?.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            if (string.IsNullOrEmpty(temiz))
            {
                _telefon = null;
                return;
            }
            if (!TelefonDeseni.IsMatch(temiz))
                throw new ArgumentException("Telefon 05XX XXX XX XX biçiminde olmalıdır.");
            _telefon = temiz.StartsWith('0') ? temiz : "0" + temiz;
        }
    }

    /// <summary>Personelin görevi.</summary>
    public PersonelRolu Rol { get; set; } = PersonelRolu.Garson;

    /// <inheritdoc />
    public bool AktifMi { get; set; } = true;

    /// <summary>Bu personelin açtığı siparişler (1-N ilişki).</summary>
    public ICollection<Siparis> Siparisler { get; set; } = new List<Siparis>();

    /// <summary>Ad ve soyadın birleşimi (veritabanına yazılmaz).</summary>
    public string AdSoyad => $"{Ad} {Soyad}";

    /// <inheritdoc />
    public override string GorunenAd => $"{AdSoyad} ({Rol})";

    private static string HarfKontrolu(string deger, string alanAdi)
    {
        if (!HarfDeseni.IsMatch(deger))
            throw new ArgumentException($"{alanAdi} yalnızca harflerden oluşmalıdır.");
        return deger;
    }
}
