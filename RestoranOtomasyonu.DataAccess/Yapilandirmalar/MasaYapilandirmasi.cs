using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>Masalar tablosunun Fluent API ayarları.</summary>
public class MasaYapilandirmasi : IEntityTypeConfiguration<Masa>
{
    public void Configure(EntityTypeBuilder<Masa> builder)
    {
        builder.ToTable("Masalar");
        builder.HasIndex(m => m.MasaNo).IsUnique();
        builder.Property(m => m.Bolum).IsRequired().HasMaxLength(30);

        // Enum veritabanında okunur metin olarak saklanır ("Bos", "Dolu"...).
        builder.Property(m => m.Durum).HasConversion<string>().HasMaxLength(10);

        // Masa 1 - N Sipariş. Geçmiş siparişi olan masa silinemez.
        builder.HasMany(m => m.Siparisler)
               .WithOne(s => s.Masa)
               .HasForeignKey(s => s.MasaId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
