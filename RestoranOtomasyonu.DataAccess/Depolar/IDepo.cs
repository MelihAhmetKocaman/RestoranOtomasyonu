using System.Linq.Expressions;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Depolar;

/// <summary>
/// Her tablo için ortak veri erişim işlemlerini tanımlayan generic arayüz (Repository deseni).
/// T yalnızca VarlikTemel'den türeyen bir sınıf olabilir (generic kısıt).
/// İş katmanı veritabanını doğrudan değil bu arayüz üzerinden kullanır.
/// </summary>
/// <typeparam name="T">Kategori, Urun, Masa gibi bir varlık sınıfı.</typeparam>
public interface IDepo<T> where T : VarlikTemel
{
    /// <summary>Birincil anahtara göre kaydı getirir; yoksa null döner.</summary>
    T? Getir(int id);

    /// <summary>İsteğe bağlı bir koşula uyan kayıtları liste olarak getirir.</summary>
    List<T> Listele(Expression<Func<T, bool>>? filtre = null);

    /// <summary>
    /// İlişkili tabloları eklemek (Include) ya da sıralamak gibi özel sorgular için
    /// sorgulanabilir kaynağı döndürür.
    /// </summary>
    IQueryable<T> Sorgu();

    /// <summary>Koşula uyan en az bir kayıt var mı?</summary>
    bool VarMi(Expression<Func<T, bool>> kosul);

    /// <summary>Yeni kaydı eklenecek olarak işaretler (Kaydet çağrılınca yazılır).</summary>
    void Ekle(T varlik);

    /// <summary>Kaydı güncellenecek olarak işaretler.</summary>
    void Guncelle(T varlik);

    /// <summary>Kaydı silinecek olarak işaretler.</summary>
    void Sil(T varlik);

    /// <summary>Bekleyen tüm değişiklikleri veritabanına yazar, etkilenen satır sayısını döndürür.</summary>
    int Kaydet();
}
