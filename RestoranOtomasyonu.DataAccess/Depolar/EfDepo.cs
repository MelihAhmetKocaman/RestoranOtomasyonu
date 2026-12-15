using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Depolar;

/// <summary>
/// IDepo&lt;T&gt; arayüzünün Entity Framework Core ile yazılmış genel uygulaması.
/// Tek bir sınıf, generic parametre sayesinde tüm tablolar için çalışır.
/// </summary>
/// <typeparam name="T">Varlık sınıfı.</typeparam>
public class EfDepo<T> : IDepo<T> where T : VarlikTemel
{
    private readonly RestoranDbContext _baglam;
    private readonly DbSet<T> _tablo;

    /// <summary>Depoyu verilen veritabanı oturumuna bağlar.</summary>
    public EfDepo(RestoranDbContext baglam)
    {
        _baglam = baglam ?? throw new ArgumentNullException(nameof(baglam));
        _tablo = baglam.Set<T>();
    }

    /// <inheritdoc />
    public T? Getir(int id) => _tablo.Find(id);

    /// <inheritdoc />
    public List<T> Listele(Expression<Func<T, bool>>? filtre = null) =>
        filtre is null ? _tablo.ToList() : _tablo.Where(filtre).ToList();

    /// <inheritdoc />
    public IQueryable<T> Sorgu() => _tablo;

    /// <inheritdoc />
    public bool VarMi(Expression<Func<T, bool>> kosul) => _tablo.Any(kosul);

    /// <inheritdoc />
    public void Ekle(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        _tablo.Add(varlik);
    }

    /// <inheritdoc />
    public void Guncelle(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        // Bağlam kaydı zaten izliyorsa değişiklikler otomatik algılanır; izlemiyorsa eklenir.
        if (_baglam.Entry(varlik).State == EntityState.Detached)
            _tablo.Update(varlik);
    }

    /// <inheritdoc />
    public void Sil(T varlik)
    {
        ArgumentNullException.ThrowIfNull(varlik);
        _tablo.Remove(varlik);
    }

    /// <inheritdoc />
    public int Kaydet() => _baglam.SaveChanges();
}
