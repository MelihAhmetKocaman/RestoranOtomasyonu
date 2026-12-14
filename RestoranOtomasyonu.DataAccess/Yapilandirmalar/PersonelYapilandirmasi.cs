using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>Personeller tablosunun Fluent API ayarları.</summary>
public class PersonelYapilandirmasi : IEntityTypeConfiguration<Personel>
{
    public void Configure(EntityTypeBuilder<Personel> builder)
    {
        builder.ToTable("Personeller");
        builder.Property(p => p.Ad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Soyad).IsRequired().HasMaxLength(50);
        builder.Property(p => p.Telefon).HasMaxLength(11);
        builder.Property(p => p.Rol).HasConversion<string>().HasMaxLength(15);

        // Personel 1 - N Sipariş (siparişi açan garson).
        builder.HasMany(p => p.Siparisler)
               .WithOne(s => s.Personel)
               .HasForeignKey(s => s.PersonelId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
