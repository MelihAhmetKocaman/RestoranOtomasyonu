using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>Kategoriler tablosunun Fluent API ayarları.</summary>
public class KategoriYapilandirmasi : IEntityTypeConfiguration<Kategori>
{
    public void Configure(EntityTypeBuilder<Kategori> builder)
    {
        builder.ToTable("Kategoriler");
        builder.Property(k => k.Ad).IsRequired().HasMaxLength(50);
        builder.Property(k => k.Aciklama).HasMaxLength(200);
        builder.HasIndex(k => k.Ad).IsUnique();

        // Kategori 1 - N Ürün. İçinde ürün olan kategori silinemez (Restrict).
        builder.HasMany(k => k.Urunler)
               .WithOne(u => u.Kategori)
               .HasForeignKey(u => u.KategoriId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
