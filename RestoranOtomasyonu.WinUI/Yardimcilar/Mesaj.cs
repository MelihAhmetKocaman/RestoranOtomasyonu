using DevExpress.XtraEditors;
using RestoranOtomasyonu.Business.Istisnalar;

namespace RestoranOtomasyonu.WinUI.Yardimcilar;

/// <summary>
/// Kullanıcıya gösterilen tüm mesaj kutularını (XtraMessageBox) tek yerden yönetir.
/// Hata türüne göre uygun başlık ve simge seçilir; teknik ayrıntı kullanıcıya gösterilmez.
/// </summary>
internal static class Mesaj
{
    /// <summary>Bilgi mesajı gösterir.</summary>
    public static void Bilgi(string metin, string baslik = "Bilgi") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    /// <summary>Uyarı mesajı gösterir.</summary>
    public static void Uyari(string metin, string baslik = "Uyarı") =>
        XtraMessageBox.Show(metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Evet/Hayır sorusu sorar; Evet seçilirse true döner.</summary>
    public static bool Onay(string soru, string baslik = "Onay") =>
        XtraMessageBox.Show(soru, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    /// <summary>
    /// Yakalanan istisnayı türüne göre gösterir: iş kuralı ve doğrulama hataları uyarı,
    /// veritabanı ve beklenmeyen hatalar hata simgesiyle. Teknik hatalar ayrıca günlüğe yazılır
    /// (HataGunlugu); kullanıcıya günlük dosyasının yeri söylenir.
    /// </summary>
    public static void Hata(Exception ex)
    {
        switch (ex)
        {
            case VeritabaniException veritabani:
                XtraMessageBox.Show(veritabani.Message + GunlugeYaz(veritabani), veritabani.Baslik,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
            case RestoranException restoran:
                XtraMessageBox.Show(restoran.Message, restoran.Baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            case ArgumentException arguman:
                // Varlık property'lerindeki doğrulama mesajları zaten Türkçe ve anlaşılırdır.
                XtraMessageBox.Show(arguman.Message, "Geçersiz bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                break;
            default:
                XtraMessageBox.Show($"Beklenmeyen bir hata oluştu:{Environment.NewLine}{ex.Message}{GunlugeYaz(ex)}",
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }
    }

    /// <summary>
    /// Hatanın ayrıntısını günlüğe yazar ve mesajın sonuna eklenecek kısa açıklamayı döndürür.
    /// Günlük yazılamazsa boş metin döner.
    /// </summary>
    private static string GunlugeYaz(Exception ex) =>
        HataGunlugu.Yaz(ex)
            ? $"{Environment.NewLine}{Environment.NewLine}Ayrıntılar hata günlüğüne yazıldı:{Environment.NewLine}{HataGunlugu.BugununDosyasi}"
            : string.Empty;

    /// <summary>
    /// Bir işlemi try/catch içinde çalıştırır; hata olursa mesaj gösterir.
    /// </summary>
    /// <returns>İşlem hatasız tamamlandıysa true.</returns>
    public static bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception ex)
        {
            Hata(ex);
            return false;
        }
    }
}
