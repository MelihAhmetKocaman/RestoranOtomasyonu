using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>Urunler tablosunun Fluent API ayarları.</summary>
public class UrunYapilandirmasi : IEntityTypeConfiguration<Urun>
{
    public void Configure(EntityTypeBuilder<Urun> builder)
    {
        builder.ToTable("Urunler");
        builder.Property(u => u.Ad).IsRequired().HasMaxLength(100);
        builder.Property(u => u.Aciklama).HasMaxLength(250);
        builder.Property(u => u.Fiyat).HasPrecision(10, 2);

        // Aynı kategoride aynı adla iki ürün olamaz.
        builder.HasIndex(u => new { u.KategoriId, u.Ad }).IsUnique();
    }
}
