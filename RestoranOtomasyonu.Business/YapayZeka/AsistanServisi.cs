using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using RestoranOtomasyonu.Business.Istisnalar;
using RestoranOtomasyonu.Business.Servisler;
using RestoranOtomasyonu.DataAccess;
using RestoranOtomasyonu.Entities;

namespace RestoranOtomasyonu.Business.YapayZeka;

/// <summary>
/// Restoranın yapay zekâ asistanı. Doğal dille yazılan siparişi ("masa 3'e 2 adana 1 ayran")
/// menüdeki ürünlere eşler ve onaylanınca siparişe ekler. Model yalnızca öneri üretir;
/// ürün kimlikleri, masa ve adetler uygulamada tekrar doğrulanır, kayıt SiparisServisi ile yapılır.
/// </summary>
public partial class AsistanServisi
{
    /// <summary>Doğal dille yazılabilecek en uzun sipariş metni.</summary>
    public const int EnUzunMetin = 500;

    private readonly IYapayZekaServisi _yapayZeka;
    private readonly MenuServisi _menuServisi;
    private readonly MasaServisi _masaServisi;
    private readonly SiparisServisi _siparisServisi;

    /// <summary>
    /// Asistanı oluşturur. Yapay zekâ servisi verilmezse Gemini kullanılır; testlerde sahte bir
    /// IYapayZekaServisi ve farklı bir veritabanı verilebilir.
    /// </summary>
    public AsistanServisi(IYapayZekaServisi? yapayZeka = null, Func<RestoranDbContext>? baglamUretici = null)
    {
        _yapayZeka = yapayZeka ?? new GeminiServisi();
        _menuServisi = new MenuServisi(baglamUretici);
        _masaServisi = new MasaServisi(baglamUretici);
        _siparisServisi = new SiparisServisi(baglamUretici);
    }

    /// <summary>Yapay zekâ kullanıma hazır mı (API anahtarı tanımlı mı).</summary>
    public bool HazirMi => _yapayZeka.HazirMi;

    /// <summary>Kullanılan modelin adı.</summary>
    public string ModelAdi => _yapayZeka.ModelAdi;

    private const string SiparisTalimati =
        "Sen bir Türk restoranının sipariş asistanısın. Garsonun serbestçe yazdığı Türkçe sipariş metnini " +
        "sana verilen menüdeki ürünlere eşlersin.\n" +
        "Kurallar:\n" +
        "- Yalnızca menü listesindeki urunId değerlerini kullan; menüde olmayan bir ürün uydurma.\n" +
        "- Yazım hatalarını, kısaltmaları, ekleri ve günlük adları anla (ör. 'adana' → Adana Kebap, " +
        "'2 çay' → Çay, 'kola' → Kola). Sayıları rakam ya da yazı olarak anla ('iki', 'bir buçuk' değil 1).\n" +
        "- Adet belirtilmemişse 1 kabul et.\n" +
        "- 'acısız', 'buzsuz', 'az pişmiş' gibi açıklamaları ilgili ürünün notuna yaz; not yoksa null.\n" +
        "- Menüde karşılığı olmayan ya da birden fazla ürüne aynı derecede uyan istekleri eslesmeyenler listesine " +
        "metindeki hâliyle yaz.\n" +
        "- Metinde masa numarası geçiyorsa (ör. 'masa 3', '3 numaraya', '5. masa') masaNo alanına yaz; yoksa null.\n" +
        "- istenen alanına metinde o ürüne karşılık gelen kısa ifadeyi yaz.";

    /// <summary>
    /// Doğal dille yazılmış siparişi yapay zekâ ile çözümler ve menüye eşlenmiş bir öneri döndürür.
    /// Veritabanına hiçbir şey yazmaz.
    /// </summary>
    /// <exception cref="DogrulamaException">Metin boş ya da çok uzunsa.</exception>
    /// <exception cref="YapayZekaException">Yapay zekâya ulaşılamazsa ya da cevap kullanılamazsa.</exception>
    public async Task<SiparisOnerisi> SiparisCozumleAsync(string metin, CancellationToken iptal = default)
    {
        var temiz = metin?.Trim() ?? string.Empty;
        if (temiz.Length == 0)
            throw new DogrulamaException("Sipariş metni boş olamaz. Örnek: masa 3'e 2 adana 1 ayran");
        if (temiz.Length > EnUzunMetin)
            throw new DogrulamaException($"Sipariş metni en fazla {EnUzunMetin} karakter olabilir.");

        var menu = _menuServisi.UrunleriListele(sadeceAktifler: true);
        if (menu.Count == 0)
            throw new IsKuraliException("Menüde satışta ürün yok; önce menüye ürün ekleyin.");
        var masalar = _masaServisi.Listele(sadeceAktifler: true);

        var istem = new StringBuilder()
            .AppendLine("MENÜ (urunId | ürün | kategori | fiyat TL):")
            .AppendJoin(Environment.NewLine, menu.Select(u =>
                $"{u.Id} | {u.Ad} | {u.Kategori?.Ad} | {u.Fiyat.ToString("0.00", CultureInfo.InvariantCulture)}"))
            .AppendLine().AppendLine()
            .AppendLine("MASA NUMARALARI: " + string.Join(", ", masalar.Select(m => m.MasaNo)))
            .AppendLine()
            .AppendLine("SİPARİŞ METNİ:")
            .Append(temiz)
            .ToString();

        var cevap = await _yapayZeka.JsonUretAsync(SiparisTalimati, istem, SiparisSemasi(), iptal).ConfigureAwait(false);
        return CevabiDogrula(temiz, cevap, menu, masalar);
    }

    /// <summary>
    /// Modelin cevabını uygulamanın kurallarıyla tekrar kontrol eder: menüde olmayan ürün kimliği
    /// anlaşılmayanlara aktarılır, adetler 1-99 arasına çekilir, aynı ürün ve not birleştirilir.
    /// </summary>
    internal static SiparisOnerisi CevabiDogrula(string metin, JsonNode cevap, IReadOnlyList<Urun> menu,
        IReadOnlyList<Masa> masalar)
    {
        var urunler = menu.ToDictionary(u => u.Id);
        var kalemler = new List<OneriKalemi>();
        var anlasilmayanlar = new List<string>();

        try
        {
            foreach (var oge in cevap["kalemler"]?.AsArray() ?? new JsonArray())
            {
                var istenen = oge?["istenen"]?.GetValue<string>()?.Trim() ?? "?";
                var urunId = oge?["urunId"]?.GetValue<int>() ?? 0;
                if (!urunler.TryGetValue(urunId, out var urun))
                {
                    anlasilmayanlar.Add(istenen);
                    continue;
                }

                var adet = Math.Clamp(oge?["adet"]?.GetValue<int>() ?? 1, 1, SiparisKalemi.EnFazlaAdet);
                var not = NotuTemizle(oge?["not"]?.GetValue<string>());
                var ayni = kalemler.FindIndex(k => k.UrunId == urunId && k.Not == not);
                if (ayni >= 0)
                {
                    var eski = kalemler[ayni];
                    kalemler[ayni] = eski with
                    {
                        Adet = Math.Min(eski.Adet + adet, SiparisKalemi.EnFazlaAdet),
                        Istenen = $"{eski.Istenen}, {istenen}"
                    };
                }
                else
                {
                    kalemler.Add(new OneriKalemi(urun.Id, urun.Ad, urun.Kategori?.Ad ?? "-", adet, urun.Fiyat, not, istenen));
                }
            }

            foreach (var oge in cevap["eslesmeyenler"]?.AsArray() ?? new JsonArray())
            {
                var ifade = oge?.GetValue<string>()?.Trim();
                if (!string.IsNullOrEmpty(ifade) && !anlasilmayanlar.Contains(ifade))
                    anlasilmayanlar.Add(ifade);
            }

            var masaNo = cevap["masaNo"]?.GetValue<int>();
            return new SiparisOnerisi
            {
                Metin = metin,
                IstenenMasaNo = masaNo,
                Masa = masaNo is null ? null : masalar.FirstOrDefault(m => m.MasaNo == masaNo),
                Kalemler = kalemler,
                Anlasilmayanlar = anlasilmayanlar
            };
        }
        catch (Exception ex) when (ex is InvalidOperationException or FormatException or JsonException)
        {
            throw new YapayZekaException("Yapay zekânın cevabı beklenen biçimde değil. Lütfen tekrar deneyin.", ex);
        }
    }

    /// <summary>
    /// Onaylanan öneriyi masaya ekler: masada açık sipariş varsa ona eklenir, yoksa seçilen garsonla açılır.
    /// </summary>
    /// <returns>Güncel sipariş.</returns>
    public Siparis OneriyiUygula(SiparisOnerisi oneri, int masaId, int personelId)
    {
        ArgumentNullException.ThrowIfNull(oneri);
        if (oneri.Kalemler.Count == 0)
            throw new IsKuraliException("Öneride menüye eşlenmiş ürün yok; eklenecek bir şey bulunamadı.");
        return _siparisServisi.KalemleriEkle(masaId, personelId,
            oneri.Kalemler.Select(k => new YeniKalem(k.UrunId, k.Adet, k.Not)).ToList());
    }

    /// <summary>Not alanını 150 karaktere kırpar; boşsa null döndürür.</summary>
    private static string? NotuTemizle(string? not)
    {
        var temiz = not?.Trim();
        if (string.IsNullOrEmpty(temiz) || temiz.Equals("null", StringComparison.OrdinalIgnoreCase))
            return null;
        return temiz.Length <= 150 ? temiz : temiz[..150];
    }

    /// <summary>Modelden istenen JSON cevabının şeması.</summary>
    private static JsonObject SiparisSemasi() => new()
    {
        ["type"] = "OBJECT",
        ["properties"] = new JsonObject
        {
            ["masaNo"] = new JsonObject { ["type"] = "INTEGER", ["nullable"] = true },
            ["kalemler"] = new JsonObject
            {
                ["type"] = "ARRAY",
                ["items"] = new JsonObject
                {
                    ["type"] = "OBJECT",
                    ["properties"] = new JsonObject
                    {
                        ["urunId"] = new JsonObject { ["type"] = "INTEGER" },
                        ["adet"] = new JsonObject { ["type"] = "INTEGER" },
                        ["not"] = new JsonObject { ["type"] = "STRING", ["nullable"] = true },
                        ["istenen"] = new JsonObject { ["type"] = "STRING" }
                    },
                    ["required"] = new JsonArray("urunId", "adet", "istenen")
                }
            },
            ["eslesmeyenler"] = new JsonObject
            {
                ["type"] = "ARRAY",
                ["items"] = new JsonObject { ["type"] = "STRING" }
            }
        },
        ["required"] = new JsonArray("kalemler", "eslesmeyenler")
    };
}
