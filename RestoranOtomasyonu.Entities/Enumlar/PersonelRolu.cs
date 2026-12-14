namespace RestoranOtomasyonu.Entities;

/// <summary>Personelin restorandaki görevi.</summary>
public enum PersonelRolu
{
    /// <summary>Sipariş alan personel.</summary>
    Garson = 0,

    /// <summary>Hesap kapatan personel.</summary>
    Kasiyer = 1,

    /// <summary>Menü, masa ve raporları yöneten personel.</summary>
    Yonetici = 2
}
