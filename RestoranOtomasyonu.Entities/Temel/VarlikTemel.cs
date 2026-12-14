namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Tüm varlıkların ortak taban sınıfı. Soyut olduğu için doğrudan nesnesi oluşturulamaz;
/// her tabloda bulunan Id ve oluşturma tarihi burada bir kez tanımlanır (kalıtım).
/// </summary>
public abstract class VarlikTemel
{
    private DateTime _olusturmaTarihi = DateTime.Now;

    /// <summary>Birincil anahtar. Veritabanı tarafından otomatik verilir.</summary>
    public int Id { get; set; }

    /// <summary>Kaydın oluşturulduğu an. Gelecekte bir tarih olamaz.</summary>
    public DateTime OlusturmaTarihi
    {
        get => _olusturmaTarihi;
        set
        {
            if (value > DateTime.Now.AddMinutes(5))
                throw new ArgumentException("Oluşturma tarihi gelecekte bir zaman olamaz.");
            _olusturmaTarihi = value;
        }
    }

    /// <summary>
    /// Kaydın kullanıcıya gösterilecek kısa adı. Her alt sınıf kendine göre doldurur (çok biçimlilik).
    /// </summary>
    public abstract string GorunenAd { get; }

    /// <summary>Listelerde ve hata mesajlarında okunabilir bir metin döndürür.</summary>
    public override string ToString() => GorunenAd;
}
