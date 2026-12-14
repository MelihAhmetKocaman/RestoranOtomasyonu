using Microsoft.EntityFrameworkCore;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.DataAccess.BaslangicVerisi;

/// <summary>
/// Veritabanı ilk oluşturulduğunda eklenen örnek veriler (seed): Türk mutfağından bir menü,
/// 12 masa ve 3 personel. Migration'a sabit değerlerle yazıldığı için tarih sabittir.
/// </summary>
public static class BaslangicVerileri
{
    private static readonly DateTime Tarih = new(2026, 12, 14, 9, 0, 0);

    /// <summary>Tüm başlangıç verilerini modele ekler.</summary>
    public static void Uygula(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Kategori>().HasData(Kategoriler());
        modelBuilder.Entity<Urun>().HasData(Urunler());
        modelBuilder.Entity<Masa>().HasData(Masalar());
        modelBuilder.Entity<Personel>().HasData(Personeller());
    }

    private static Kategori[] Kategoriler() =>
    [
        new() { Id = 1, Ad = "Çorbalar", SiraNo = 1, Aciklama = "Günün sıcak çorbaları", OlusturmaTarihi = Tarih },
        new() { Id = 2, Ad = "Kebap ve Izgaralar", SiraNo = 2, Aciklama = "Közde pişen kebaplar", OlusturmaTarihi = Tarih },
        new() { Id = 3, Ad = "Ara Sıcaklar", SiraNo = 3, Aciklama = "Pide, lahmacun ve börekler", OlusturmaTarihi = Tarih },
        new() { Id = 4, Ad = "Tatlılar", SiraNo = 4, Aciklama = "Geleneksel tatlılar", OlusturmaTarihi = Tarih },
        new() { Id = 5, Ad = "İçecekler", SiraNo = 5, Aciklama = "Soğuk ve sıcak içecekler", OlusturmaTarihi = Tarih },
    ];

    private static Urun[] Urunler()
    {
        // (Id, Ad, Fiyat, KategoriId, Açıklama)
        var liste = new (int Id, string Ad, decimal Fiyat, int KategoriId, string? Aciklama)[]
        {
            (1, "Mercimek Çorbası", 120m, 1, "Limon ve kıtır ekmekle"),
            (2, "Ezogelin Çorbası", 120m, 1, null),
            (3, "İşkembe Çorbası", 180m, 1, "Sarımsaklı sirke ile"),
            (4, "Tavuk Suyu Çorba", 130m, 1, null),
            (5, "Adana Kebap", 420m, 2, "Acılı, közlenmiş biber ve domatesle"),
            (6, "Urfa Kebap", 420m, 2, "Acısız"),
            (7, "İskender", 480m, 2, "Tereyağı ve yoğurtla"),
            (8, "Tavuk Şiş", 340m, 2, null),
            (9, "Izgara Köfte", 360m, 2, "Piyaz ile"),
            (10, "Kuzu Şiş", 520m, 2, null),
            (11, "İçli Köfte", 90m, 3, "Adet fiyatı"),
            (12, "Sigara Böreği", 150m, 3, "4 adet"),
            (13, "Lahmacun", 140m, 3, null),
            (14, "Kaşarlı Pide", 260m, 3, null),
            (15, "Künefe", 250m, 4, "Antep fıstıklı"),
            (16, "Baklava", 280m, 4, "4 dilim"),
            (17, "Sütlaç", 140m, 4, "Fırında"),
            (18, "Kazandibi", 150m, 4, null),
            (19, "Ayran", 50m, 5, null),
            (20, "Şalgam", 60m, 5, null),
            (21, "Türk Kahvesi", 90m, 5, null),
            (22, "Çay", 30m, 5, "İnce belli bardak"),
            (23, "Kola", 70m, 5, "33 cl"),
            (24, "Su", 20m, 5, "50 cl"),
        };

        return liste.Select(u => new Urun
        {
            Id = u.Id,
            Ad = u.Ad,
            Fiyat = u.Fiyat,
            KategoriId = u.KategoriId,
            Aciklama = u.Aciklama,
            OlusturmaTarihi = Tarih
        }).ToArray();
    }

    private static Masa[] Masalar() =>
        Enumerable.Range(1, 12).Select(no => new Masa
        {
            Id = no,
            MasaNo = no,
            Bolum = no <= 6 ? "Salon" : no <= 9 ? "Bahçe" : "Teras",
            Kapasite = no <= 6 ? 4 : no <= 9 ? 6 : 2,
            OlusturmaTarihi = Tarih
        }).ToArray();

    private static Personel[] Personeller() =>
    [
        new() { Id = 1, Ad = "Ahmet", Soyad = "Yılmaz", Telefon = "05321112233", Rol = PersonelRolu.Garson, OlusturmaTarihi = Tarih },
        new() { Id = 2, Ad = "Zeynep", Soyad = "Kaya", Telefon = "05334445566", Rol = PersonelRolu.Garson, OlusturmaTarihi = Tarih },
        new() { Id = 3, Ad = "Mehmet", Soyad = "Demir", Telefon = "05357778899", Rol = PersonelRolu.Yonetici, OlusturmaTarihi = Tarih },
    ];
}
