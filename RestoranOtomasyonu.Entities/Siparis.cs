namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Bir masada açılan adisyon. Bir masaya ve onu açan personele bağlıdır,
/// içinde birden çok sipariş kalemi bulunur.
/// </summary>
public class Siparis : VarlikTemel
{
    /// <summary>Uygulanabilecek en yüksek indirim yüzdesi.</summary>
    public const decimal EnFazlaIndirimOrani = 50m;

    private int _masaId;
    private int _personelId;
    private decimal _indirimOrani;
    private string? _not;
    private DateTime? _kapanisTarihi;

    /// <summary>Siparişin açıldığı masa (yabancı anahtar).</summary>
    public int MasaId
    {
        get => _masaId;
        set => _masaId = Dogrula.PozitifId(value, "masa");
    }

    /// <summary>Siparişin açıldığı masa.</summary>
    public Masa? Masa { get; set; }

    /// <summary>Siparişi açan garson (yabancı anahtar).</summary>
    public int PersonelId
    {
        get => _personelId;
        set => _personelId = Dogrula.PozitifId(value, "garson");
    }

    /// <summary>Siparişi açan garson.</summary>
    public Personel? Personel { get; set; }

    /// <summary>Siparişin durumu (açık, ödendi, iptal).</summary>
    public SiparisDurumu Durum { get; set; } = SiparisDurumu.Acik;

    /// <summary>Hesaba uygulanan indirim yüzdesi (0-50).</summary>
    public decimal IndirimOrani
    {
        get => _indirimOrani;
        set => _indirimOrani = Dogrula.Aralik(value, "İndirim oranı", 0m, EnFazlaIndirimOrani);
    }

    /// <summary>Siparişe genel not (en fazla 250 karakter).</summary>
    public string? Not
    {
        get => _not;
        set => _not = Dogrula.IstegeBagliMetin(value, "Sipariş notu", 250);
    }

    /// <summary>Hesabın kapatıldığı an; açık siparişte boştur.</summary>
    public DateTime? KapanisTarihi
    {
        get => _kapanisTarihi;
        set
        {
            if (value.HasValue && value.Value < OlusturmaTarihi)
                throw new ArgumentException("Kapanış tarihi açılış tarihinden önce olamaz.");
            _kapanisTarihi = value;
        }
    }

    /// <summary>Siparişteki kalemler (1-N ilişki).</summary>
    public ICollection<SiparisKalemi> Kalemler { get; set; } = new List<SiparisKalemi>();

    /// <summary>Sipariş hâlâ düzenlenebilir mi?</summary>
    public bool AcikMi => Durum == SiparisDurumu.Acik;

    /// <summary>İndirim öncesi toplam: tüm kalem tutarlarının toplamı.</summary>
    public decimal AraToplam => Kalemler.Sum(k => k.Tutar);

    /// <summary>Ara toplama uygulanan indirimin TL karşılığı.</summary>
    public decimal IndirimTutari => Math.Round(AraToplam * IndirimOrani / 100m, 2);

    /// <summary>Müşterinin ödeyeceği tutar.</summary>
    public decimal GenelToplam => AraToplam - IndirimTutari;

    /// <summary>Siparişe yapılan ödemeler; nakit ve kart karışık olabilir (parçalı ödeme).</summary>
    public ICollection<Odeme> Odemeler { get; set; } = new List<Odeme>();

    /// <summary>Şu ana kadar ödenen toplam tutar.</summary>
    public decimal OdenenTutar => Odemeler.Sum(o => o.Tutar);

    /// <summary>Hesabın kalan kısmı; tamamı ödendiyse 0.</summary>
    public decimal KalanTutar => Math.Max(0, GenelToplam - OdenenTutar);

    /// <summary>
    /// Siparişe ürün ekler. Aynı ürün aynı notla zaten varsa yeni satır açmak yerine adedini artırır.
    /// </summary>
    /// <returns>Eklenen ya da adedi artırılan kalem.</returns>
    public SiparisKalemi KalemEkle(Urun urun, int adet = 1, string? not = null)
    {
        ArgumentNullException.ThrowIfNull(urun);
        AcikOlmali();
        if (!urun.AktifMi)
            throw new InvalidOperationException($"'{urun.Ad}' satışta değil, siparişe eklenemez.");

        var temizNot = string.IsNullOrWhiteSpace(not) ? null : not.Trim();
        var mevcut = Kalemler.FirstOrDefault(k => k.UrunId == urun.Id && k.Not == temizNot);
        if (mevcut != null)
        {
            mevcut.Adet = mevcut.Adet + adet;
            return mevcut;
        }

        var kalem = new SiparisKalemi
        {
            UrunId = urun.Id,
            Urun = urun,
            Adet = adet,
            BirimFiyat = urun.Fiyat,
            Not = temizNot,
            Siparis = this
        };
        Kalemler.Add(kalem);
        return kalem;
    }

    /// <summary>Kalemin adedini azaltır; adet sıfıra inerse kalemi siparişten çıkarır.</summary>
    public void KalemCikar(SiparisKalemi kalem, int adet = 1)
    {
        ArgumentNullException.ThrowIfNull(kalem);
        AcikOlmali();
        if (!Kalemler.Contains(kalem))
            throw new InvalidOperationException("Bu kalem siparişe ait değil.");

        if (adet >= kalem.Adet)
            Kalemler.Remove(kalem);
        else
            kalem.Adet -= adet;
    }

    private void AcikOlmali()
    {
        if (!AcikMi)
            throw new InvalidOperationException("Kapalı ya da iptal edilmiş siparişte değişiklik yapılamaz.");
    }

    /// <inheritdoc />
    public override string GorunenAd => $"Sipariş #{Id} - {Masa?.GorunenAd ?? "Masa ?"}";
}
