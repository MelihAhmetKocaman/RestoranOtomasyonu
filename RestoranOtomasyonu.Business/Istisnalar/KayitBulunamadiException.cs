namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// İstenen kayıt veritabanında yoksa fırlatılır (başka bir kullanıcı silmiş olabilir).
/// </summary>
public class KayitBulunamadiException : RestoranException
{
    /// <summary>Bulunamayan kaydın türünü ve kimliğini mesaja ekleyerek istisna oluşturur.</summary>
    /// <param name="kayitTuru">Okunur tür adı: "Ürün", "Masa"...</param>
    /// <param name="id">Aranan kimlik.</param>
    public KayitBulunamadiException(string kayitTuru, int id)
        : base($"{kayitTuru} bulunamadı (No: {id}). Kayıt silinmiş olabilir, listeyi yenileyin.")
    {
        KayitTuru = kayitTuru;
        Id = id;
    }

    /// <summary>Bulunamayan kaydın türü.</summary>
    public string KayitTuru { get; }

    /// <summary>Aranan kimlik.</summary>
    public int Id { get; }

    /// <inheritdoc />
    public override string Baslik => "Kayıt bulunamadı";
}
