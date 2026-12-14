namespace RestoranOtomasyonu.Entities;

/// <summary>
/// Property'lerde tekrar eden doğrulama kontrollerini tek yerde toplayan yardımcı sınıf.
/// Hatalı değerde, kullanıcıya gösterilebilecek Türkçe mesajlı ArgumentException fırlatır.
/// </summary>
internal static class Dogrula
{
    /// <summary>Boş olamayan ve uzunluğu sınırlı bir metni kırparak döndürür.</summary>
    public static string ZorunluMetin(string? deger, string alanAdi, int enAz, int enFazla)
    {
        var temiz = deger?.Trim() ?? string.Empty;
        if (temiz.Length == 0)
            throw new ArgumentException($"{alanAdi} boş bırakılamaz.");
        if (temiz.Length < enAz || temiz.Length > enFazla)
            throw new ArgumentException($"{alanAdi} {enAz}-{enFazla} karakter arasında olmalıdır.");
        return temiz;
    }

    /// <summary>Boş bırakılabilen metni kırpar; boşsa null döndürür, uzunsa hata verir.</summary>
    public static string? IstegeBagliMetin(string? deger, string alanAdi, int enFazla)
    {
        var temiz = deger?.Trim();
        if (string.IsNullOrEmpty(temiz))
            return null;
        if (temiz.Length > enFazla)
            throw new ArgumentException($"{alanAdi} en fazla {enFazla} karakter olabilir.");
        return temiz;
    }

    /// <summary>Sayının verilen aralıkta olduğunu kontrol eder.</summary>
    public static T Aralik<T>(T deger, string alanAdi, T enAz, T enFazla) where T : IComparable<T>
    {
        if (deger.CompareTo(enAz) < 0 || deger.CompareTo(enFazla) > 0)
            throw new ArgumentException($"{alanAdi} {enAz} ile {enFazla} arasında olmalıdır.");
        return deger;
    }

    /// <summary>Yabancı anahtar gibi pozitif olması gereken kimlik değerlerini kontrol eder.</summary>
    public static int PozitifId(int deger, string alanAdi)
    {
        if (deger <= 0)
            throw new ArgumentException($"Geçerli bir {alanAdi} seçilmelidir.");
        return deger;
    }
}
