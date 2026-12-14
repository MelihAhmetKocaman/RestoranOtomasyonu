namespace RestoranOtomasyonu.Entities;

/// <summary>Siparişin yaşam döngüsündeki aşaması.</summary>
public enum SiparisDurumu
{
    /// <summary>Sipariş açık, kalem eklenip çıkarılabilir.</summary>
    Acik = 0,

    /// <summary>Hesap kapatıldı, ödeme alındı.</summary>
    Odendi = 1,

    /// <summary>Sipariş iptal edildi, ciroya dahil edilmez.</summary>
    Iptal = 2
}
