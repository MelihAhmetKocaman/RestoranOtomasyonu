using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// Enum değerlerinin ekranda gösterilecek Türkçe karşılıkları. Enum adları kodda ASCII
/// (Yonetici, Bos) tutulur; kullanıcı her yerde doğru yazımı (Yönetici, Boş) görür.
/// </summary>
internal static class Metinler
{
    /// <summary>Personel görevinin Türkçe adı.</summary>
    public static string RolAdi(PersonelRolu rol) => rol switch
    {
        PersonelRolu.Garson => "Garson",
        PersonelRolu.Kasiyer => "Kasiyer",
        PersonelRolu.Yonetici => "Yönetici",
        _ => rol.ToString()
    };

    /// <summary>Masa durumunun Türkçe adı.</summary>
    public static string DurumAdi(MasaDurumu durum) => durum switch
    {
        MasaDurumu.Bos => "Boş",
        MasaDurumu.Dolu => "Dolu",
        MasaDurumu.Rezerve => "Rezerve",
        _ => durum.ToString()
    };
}
