namespace RestoranOtomasyonu.Business.Istisnalar;

/// <summary>
/// Bir iş kuralı ihlal edildiğinde fırlatılır. Örnek: dolu masaya ikinci sipariş açmak,
/// boş siparişin hesabını kapatmak, siparişte geçen ürünü silmek.
/// </summary>
public class IsKuraliException : RestoranException
{
    /// <summary>Kural ihlalini anlatan mesajla istisna oluşturur.</summary>
    public IsKuraliException(string mesaj) : base(mesaj)
    {
    }

    /// <summary>Asıl hatayı saklayarak istisna oluşturur.</summary>
    public IsKuraliException(string mesaj, Exception icIstisna) : base(mesaj, icIstisna)
    {
    }

    /// <inheritdoc />
    public override string Baslik => "İşlem yapılamadı";
}
