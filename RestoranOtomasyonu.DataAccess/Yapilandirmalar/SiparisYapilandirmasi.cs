using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>Siparisler tablosunun Fluent API ayarları.</summary>
public class SiparisYapilandirmasi : IEntityTypeConfiguration<Siparis>
{
    public void Configure(EntityTypeBuilder<Siparis> builder)
    {
        builder.ToTable("Siparisler");
        builder.Property(s => s.Durum).HasConversion<string>().HasMaxLength(10);
        builder.Property(s => s.IndirimOrani).HasPrecision(5, 2);
        builder.Property(s => s.Not).HasMaxLength(250);
        builder.HasIndex(s => s.Durum);

        // Sipariş 1 - N Kalem. Sipariş silinirse kalemleri de silinir (Cascade).
        builder.HasMany(s => s.Kalemler)
               .WithOne(k => k.Siparis)
               .HasForeignKey(k => k.SiparisId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}
