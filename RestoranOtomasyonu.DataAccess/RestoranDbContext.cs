using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.DataAccess.BaslangicVerisi;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess;

/// <summary>
/// Uygulamanın veritabanı oturumu. Her DbSet bir tabloya karşılık gelir (Code First).
/// </summary>
public class RestoranDbContext : DbContext
{
    /// <summary>appsettings.json'daki bağlantı dizesiyle bağlam oluşturur.</summary>
    public RestoranDbContext()
    {
    }

    /// <summary>Hazır ayarlarla bağlam oluşturur (testlerde ve araçlarda kullanılır).</summary>
    public RestoranDbContext(DbContextOptions<RestoranDbContext> secenekler) : base(secenekler)
    {
    }

    public DbSet<Kategori> Kategoriler => Set<Kategori>();
    public DbSet<Urun> Urunler => Set<Urun>();
    public DbSet<Masa> Masalar => Set<Masa>();
    public DbSet<Personel> Personeller => Set<Personel>();
    public DbSet<Siparis> Siparisler => Set<Siparis>();
    public DbSet<SiparisKalemi> SiparisKalemleri => Set<SiparisKalemi>();
    public DbSet<Odeme> Odemeler => Set<Odeme>();

    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlServer(BaglantiAyarlari.BaglantiDizesi);
    }

    /// <summary>
    /// Tablo, sütun ve ilişki ayarları Yapilandirmalar klasöründeki
    /// IEntityTypeConfiguration sınıflarından otomatik olarak yüklenir.
    /// </summary>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestoranDbContext).Assembly);
        BaslangicVerileri.Uygula(modelBuilder);
    }
}
