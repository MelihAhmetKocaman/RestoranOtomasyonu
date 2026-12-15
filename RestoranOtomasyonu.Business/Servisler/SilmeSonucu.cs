namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// Silme isteğinin nasıl sonuçlandığı. Başka kayıtlarda kullanılan kayıtlar silinmez,
/// pasif yapılır; arayüz kullanıcıya hangisinin olduğunu bu değere göre söyler.
/// </summary>
public enum SilmeSonucu
{
    /// <summary>Kayıt veritabanından tamamen silindi.</summary>
    Silindi = 0,

    /// <summary>Kayıt kullanımda olduğu için silinmedi, pasif yapıldı.</summary>
    PasifYapildi = 1
}
