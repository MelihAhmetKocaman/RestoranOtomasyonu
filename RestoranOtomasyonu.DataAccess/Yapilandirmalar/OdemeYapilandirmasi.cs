using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.Yapilandirmalar;

/// <summary>
/// Odemeler tablosunun ayarları. Kalıtım TPH (Table Per Hierarchy) ile eşlenir:
/// NakitOdeme ve KartOdeme tek tabloda tutulur, "OdemeTuru" sütunu satırın hangi sınıfa ait olduğunu söyler.
/// Alt sınıfa özel sütunlar (AlinanTutar, SonDortHane, TaksitSayisi) diğer türde NULL kalır.
/// </summary>
public class OdemeYapilandirmasi : IEntityTypeConfiguration<Odeme>
{
    public void Configure(EntityTypeBuilder<Odeme> builder)
    {
        builder.ToTable("Odemeler");
        builder.Property(o => o.Tutar).HasPrecision(10, 2);

        builder.HasDiscriminator<string>("OdemeTuru")
               .HasValue<NakitOdeme>("Nakit")
               .HasValue<KartOdeme>("Kart");
        builder.Property<string>("OdemeTuru").HasMaxLength(10);

        // Sipariş 1 - N Ödeme (parçalı ödeme mümkün).
        builder.HasOne(o => o.Siparis)
               .WithMany(s => s.Odemeler)
               .HasForeignKey(o => o.SiparisId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

/// <summary>Nakit ödemeye özel sütunlar.</summary>
public class NakitOdemeYapilandirmasi : IEntityTypeConfiguration<NakitOdeme>
{
    public void Configure(EntityTypeBuilder<NakitOdeme> builder)
    {
        builder.Property(n => n.AlinanTutar).HasPrecision(10, 2);
    }
}

/// <summary>Kart ödemesine özel sütunlar.</summary>
public class KartOdemeYapilandirmasi : IEntityTypeConfiguration<KartOdeme>
{
    public void Configure(EntityTypeBuilder<KartOdeme> builder)
    {
        builder.Property(k => k.SonDortHane).HasMaxLength(4).IsFixedLength();
    }
}
