namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Veritabanına ulaşılamadığında ya da beklenmeyen bir kayıt hatası oluştuğunda fırlatılır.
/// Teknik ayrıntı iç istisnada saklanır, kullanıcıya sade bir mesaj gösterilir.
/// </summary>
public class VeritabaniException : RestoranException
{
    /// <summary>Asıl hatayı saklayarak istisna oluşturur.</summary>
    public VeritabaniException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna)
    {
    }

    /// <inheritdoc />
    public override string Baslik => "Veritabanı hatası";
}
