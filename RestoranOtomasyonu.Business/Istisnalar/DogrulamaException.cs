namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Kullanıcının girdiği bir değer geçersiz olduğunda fırlatılır (boş ad, negatif fiyat...).
/// Varlık sınıflarındaki property doğrulamalarının ArgumentException'ı bu türe çevrilir.
/// </summary>
public class DogrulamaException : RestoranException
{
    /// <summary>Geçersiz değeri anlatan mesajla istisna oluşturur.</summary>
    public DogrulamaException(string mesaj) : base(mesaj)
    {
    }

    /// <summary>Asıl hatayı saklayarak istisna oluşturur.</summary>
    public DogrulamaException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna)
    {
    }

    /// <inheritdoc />
    public override string Baslik => "Geçersiz bilgi";
}
