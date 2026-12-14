using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>SiparisKalemleri tablosunun Fluent API ayarları.</summary>
public class SiparisKalemiYapilandirmasi : IEntityTypeConfiguration<SiparisKalemi>
{
    public void Configure(EntityTypeBuilder<SiparisKalemi> builder)
    {
        builder.ToTable("SiparisKalemleri");
        builder.Property(k => k.BirimFiyat).HasPrecision(10, 2);
        builder.Property(k => k.Not).HasMaxLength(150);

        // Ürün 1 - N Kalem. Siparişlerde geçen ürün silinemez, yalnızca pasif yapılır.
        builder.HasOne(k => k.Urun)
               .WithMany(u => u.SiparisKalemleri)
               .HasForeignKey(k => k.UrunId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
