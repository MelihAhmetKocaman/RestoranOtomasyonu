namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Silinmek yerine pasif yapılabilen kayıtlar için sözleşme.
/// Geçmiş siparişlerde kullanılan bir ürünü silmek raporları bozacağı için
/// kategori, ürün, masa ve personel kayıtları yalnızca pasife alınır.
/// </summary>
public interface IPasifYapilabilir
{
    /// <summary>Kayıt kullanımda mı? false ise yeni işlemlerde listelenmez.</summary>
    bool AktifMi { get; set; }
}
