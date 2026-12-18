namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Yapay zekâ servisine ulaşılamadığında ya da cevabı kullanılamadığında fırlatılır.
/// Örnek: API anahtarı tanımlı değil, internet bağlantısı yok, kota doldu, cevap anlaşılamadı.
/// Uygulamanın geri kalanı bu hatadan etkilenmez; yalnızca yapay zekâ özelliği çalışmaz.
/// </summary>
public class YapayZekaException : RestoranException
{
    /// <summary>Kullanıcıya gösterilecek mesajla istisna oluşturur.</summary>
    public YapayZekaException(string mesaj) : base(mesaj)
    {
    }

    /// <summary>Asıl hatayı saklayarak istisna oluşturur.</summary>
    public YapayZekaException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna)
    {
    }

    /// <inheritdoc />
    public override string Baslik => "Yapay zekâ asistanı";
}
