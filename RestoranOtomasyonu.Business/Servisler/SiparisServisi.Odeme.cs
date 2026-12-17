using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.Servisler;

/// <summary>
/// SiparisServisi'nin ödeme ve hesap kapatma bölümü (partial sınıfın ikinci dosyası).
/// </summary>
public partial class SiparisServisi
{
    /// <summary>
    /// Siparişe ödeme alır. Nakit ve kart ödemesi aynı metotla alınır (Odeme soyut tipi sayesinde).
    /// Kalan tutarın tamamı ödendiğinde sipariş kapanır ve masa boşalır. Parçalı ödeme desteklenir.
    /// </summary>
    /// <param name="siparisId">Hesabı kapatılacak sipariş.</param>
    /// <param name="odeme">NakitOdeme ya da KartOdeme nesnesi.</param>
    /// <returns>Güncel sipariş (kapandıysa Durum = Odendi).</returns>
    public Siparis OdemeAl(int siparisId, Odeme odeme)
    {
        ArgumentNullException.ThrowIfNull(odeme);
        return Calistir(baglam =>
        {
            var siparis = AcikSiparisiBul(baglam, siparisId);
            if (siparis.Kalemler.Count == 0)
                throw new IsKuraliException("Siparişte ürün yok; boş hesap kapatılamaz. Siparişi iptal edebilirsiniz.");

            var kalan = siparis.KalanTutar;
            if (odeme.Tutar > kalan)
                throw new IsKuraliException($"Ödeme tutarı ({odeme.Tutar:N2} TL) kalan tutardan ({kalan:N2} TL) fazla olamaz.");

            if (odeme is NakitOdeme nakit && nakit.AlinanTutar < nakit.Tutar)
                throw new IsKuraliException($"Alınan para ({nakit.AlinanTutar:N2} TL) ödeme tutarından az olamaz.");

            odeme.SiparisId = siparis.Id;
            siparis.Odemeler.Add(odeme);

            if (siparis.KalanTutar == 0)
                HesabiKapat(siparis);

            baglam.SaveChanges();
            return siparis;
        });
    }

    /// <summary>Tamamı ödenen siparişi kapatır ve masayı boşaltır.</summary>
    private static void HesabiKapat(Siparis siparis)
    {
        siparis.Durum = SiparisDurumu.Odendi;
        siparis.KapanisTarihi = DateTime.Now;
        MasayiBosalt(siparis);
    }

    /// <summary>
    /// Fiş metnini oluşturur. Ödeme satırları her ödeme türünün kendi FisSatiri() metoduyla
    /// yazılır (çok biçimlilik): nakitte para üstü, kartta son 4 hane görünür.
    /// </summary>
    public static string FisMetni(Siparis siparis)
    {
        ArgumentNullException.ThrowIfNull(siparis);
        var satirlar = new List<string>
        {
            "RESTORAN OTOMASYONU",
            $"{siparis.Masa?.GorunenAd}   Fiş No: {siparis.Id}",
            $"Tarih: {(siparis.KapanisTarihi ?? DateTime.Now):dd.MM.yyyy HH:mm}",
            $"Garson: {siparis.Personel?.AdSoyad}",
            new string('-', 40)
        };
        if (!string.IsNullOrWhiteSpace(siparis.Not))
            satirlar.Insert(satirlar.Count - 1, $"Not: {siparis.Not}");
        foreach (var kalem in siparis.Kalemler.OrderBy(k => k.Id))
        {
            satirlar.Add($"{kalem.Adet,2} x {Kisalt(kalem.Urun?.Ad, 22),-22} {kalem.Tutar,10:N2}");
            if (kalem.Adet > 1)
                satirlar.Add($"     ({kalem.BirimFiyat:N2} TL x {kalem.Adet})");
            if (kalem.Not is not null)
                satirlar.Add($"     * {kalem.Not}");
        }
        satirlar.Add(new string('-', 40));
        satirlar.Add($"{"Ara toplam",-27} {siparis.AraToplam,10:N2}");
        if (siparis.IndirimOrani > 0)
            satirlar.Add($"{$"İndirim (%{siparis.IndirimOrani:0.##})",-27} {-siparis.IndirimTutari,10:N2}");
        satirlar.Add($"{"GENEL TOPLAM",-27} {siparis.GenelToplam,10:N2}");
        satirlar.Add(new string('-', 40));
        foreach (var odeme in siparis.Odemeler)
            satirlar.Add(odeme.FisSatiri());
        satirlar.Add("Afiyet olsun!");
        return string.Join(Environment.NewLine, satirlar);
    }

    /// <summary>Uzun ürün adını fiş sütununa sığacak şekilde kısaltır.</summary>
    private static string Kisalt(string? metin, int uzunluk) =>
        metin is null ? string.Empty : metin.Length <= uzunluk ? metin : metin[..(uzunluk - 1)] + ".";
}
