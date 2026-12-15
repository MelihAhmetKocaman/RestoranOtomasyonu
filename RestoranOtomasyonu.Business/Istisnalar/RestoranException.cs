namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Uygulamanın kendi istisnalarının soyut taban sınıfı. Mesajı doğrudan kullanıcıya gösterilebilecek
/// Türkçe bir metindir; arayüz katmanı bu türden bir istisnayı yakaladığında mesajı olduğu gibi gösterir.
/// </summary>
public abstract class RestoranException : Exception
{
    /// <summary>Kullanıcıya gösterilecek mesajla istisna oluşturur.</summary>
    protected RestoranException(string mesaj) : base(mesaj)
    {
    }

    /// <summary>Asıl hatayı (iç istisna) saklayarak istisna oluşturur.</summary>
    protected RestoranException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna)
    {
    }

    /// <summary>Mesaj kutusunun başlığında kullanılacak kısa açıklama.</summary>
    public abstract string Baslik { get; }
}
