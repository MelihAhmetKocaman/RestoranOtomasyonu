namespace RestoranOtomasyonu.Entities;

/// <summary>Masanın anlık durumu. Masa planında renklendirme bu değere göre yapılır.</summary>
public enum MasaDurumu
{
    /// <summary>Masada açık sipariş yok.</summary>
    Bos = 0,

    /// <summary>Masada açık bir sipariş var.</summary>
    Dolu = 1,

    /// <summary>Masa önceden ayrılmış.</summary>
    Rezerve = 2
}
