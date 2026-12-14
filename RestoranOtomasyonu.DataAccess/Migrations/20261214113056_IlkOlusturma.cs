using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace RestoranOtomasyonu.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    SiraNo = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Masalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasaNo = table.Column<int>(type: "int", nullable: false),
                    Kapasite = table.Column<int>(type: "int", nullable: false),
                    Bolum = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: true),
                    Rol = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Urunler_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Siparisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MasaId = table.Column<int>(type: "int", nullable: false),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    IndirimOrani = table.Column<decimal>(type: "decimal(5,2)", precision: 5, scale: 2, nullable: false),
                    Not = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    KapanisTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Siparisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Siparisler_Masalar_MasaId",
                        column: x => x.MasaId,
                        principalTable: "Masalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Siparisler_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Odemeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    OdemeTuru = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    SonDortHane = table.Column<string>(type: "nchar(4)", fixedLength: true, maxLength: 4, nullable: true),
                    TaksitSayisi = table.Column<int>(type: "int", nullable: true),
                    AlinanTutar = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Odemeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Odemeler_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "SiparisKalemleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiparisId = table.Column<int>(type: "int", nullable: false),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    BirimFiyat = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false),
                    Not = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiparisKalemleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Siparisler_SiparisId",
                        column: x => x.SiparisId,
                        principalTable: "Siparisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SiparisKalemleri_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "OlusturmaTarihi", "SiraNo" },
                values: new object[,]
                {
                    { 1, "Günün sıcak çorbaları", "Çorbalar", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 1 },
                    { 2, "Közde pişen kebaplar", "Kebap ve Izgaralar", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 2 },
                    { 3, "Pide, lahmacun ve börekler", "Ara Sıcaklar", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 3 },
                    { 4, "Geleneksel tatlılar", "Tatlılar", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 4 },
                    { 5, "Soğuk ve sıcak içecekler", "İçecekler", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), 5 }
                });

            migrationBuilder.InsertData(
                table: "Masalar",
                columns: new[] { "Id", "AktifMi", "Bolum", "Durum", "Kapasite", "MasaNo", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, true, "Salon", "Bos", 4, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, true, "Salon", "Bos", 4, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, true, "Salon", "Bos", 4, 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, true, "Salon", "Bos", 4, 4, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, true, "Salon", "Bos", 4, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, true, "Salon", "Bos", 4, 6, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, true, "Bahçe", "Bos", 6, 7, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, true, "Bahçe", "Bos", 6, 8, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, true, "Bahçe", "Bos", 6, 9, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, true, "Teras", "Bos", 2, 10, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, true, "Teras", "Bos", 2, 11, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, true, "Teras", "Bos", 2, 12, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Personeller",
                columns: new[] { "Id", "Ad", "AktifMi", "OlusturmaTarihi", "Rol", "Soyad", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ahmet", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), "Garson", "Yılmaz", "05321112233" },
                    { 2, "Zeynep", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), "Garson", "Kaya", "05334445566" },
                    { 3, "Mehmet", true, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified), "Yonetici", "Demir", "05357778899" }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "Aciklama", "Ad", "AktifMi", "Fiyat", "KategoriId", "OlusturmaTarihi" },
                values: new object[,]
                {
                    { 1, "Limon ve kıtır ekmekle", "Mercimek Çorbası", true, 120m, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, null, "Ezogelin Çorbası", true, 120m, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Sarımsaklı sirke ile", "İşkembe Çorbası", true, 180m, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 4, null, "Tavuk Suyu Çorba", true, 130m, 1, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 5, "Acılı, közlenmiş biber ve domatesle", "Adana Kebap", true, 420m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 6, "Acısız", "Urfa Kebap", true, 420m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 7, "Tereyağı ve yoğurtla", "İskender", true, 480m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 8, null, "Tavuk Şiş", true, 340m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 9, "Piyaz ile", "Izgara Köfte", true, 360m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 10, null, "Kuzu Şiş", true, 520m, 2, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 11, "Adet fiyatı", "İçli Köfte", true, 90m, 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 12, "4 adet", "Sigara Böreği", true, 150m, 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 13, null, "Lahmacun", true, 140m, 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 14, null, "Kaşarlı Pide", true, 260m, 3, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 15, "Antep fıstıklı", "Künefe", true, 250m, 4, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 16, "4 dilim", "Baklava", true, 280m, 4, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 17, "Fırında", "Sütlaç", true, 140m, 4, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 18, null, "Kazandibi", true, 150m, 4, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 19, null, "Ayran", true, 50m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 20, null, "Şalgam", true, 60m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 21, null, "Türk Kahvesi", true, 90m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 22, "İnce belli bardak", "Çay", true, 30m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 23, "33 cl", "Kola", true, 70m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 24, "50 cl", "Su", true, 20m, 5, new DateTime(2026, 12, 14, 9, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_Ad",
                table: "Kategoriler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Masalar_MasaNo",
                table: "Masalar",
                column: "MasaNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Odemeler_SiparisId",
                table: "Odemeler",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_SiparisId",
                table: "SiparisKalemleri",
                column: "SiparisId");

            migrationBuilder.CreateIndex(
                name: "IX_SiparisKalemleri_UrunId",
                table: "SiparisKalemleri",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_Durum",
                table: "Siparisler",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_MasaId",
                table: "Siparisler",
                column: "MasaId");

            migrationBuilder.CreateIndex(
                name: "IX_Siparisler_PersonelId",
                table: "Siparisler",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_KategoriId_Ad",
                table: "Urunler",
                columns: new[] { "KategoriId", "Ad" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Odemeler");

            migrationBuilder.DropTable(
                name: "SiparisKalemleri");

            migrationBuilder.DropTable(
                name: "Siparisler");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Masalar");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Kategoriler");
        }
    }
}
