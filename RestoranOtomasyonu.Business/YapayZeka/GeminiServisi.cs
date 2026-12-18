using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using RestoranOtomasyonu.Business.Istisnalar;

namespace RestoranOtomasyonu.Business.YapayZeka;

/// <summary>
/// Google Gemini API istemcisi. İstekler HttpClient ile REST üzerinden gönderilir, cevaplar
/// System.Text.Json ile çözülür. API anahtarı koda yazılmaz; GEMINI_API_KEY ortam değişkeninden okunur.
/// Tüm ağ ve API hataları anlamlı Türkçe mesajlı YapayZekaException'a çevrilir.
/// </summary>
public class GeminiServisi : IYapayZekaServisi
{
    /// <summary>API anahtarının okunduğu ortam değişkeni.</summary>
    public const string AnahtarDegiskeni = "GEMINI_API_KEY";

    /// <summary>İsteğe bağlı: farklı bir model kullanmak için ortam değişkeni.</summary>
    public const string ModelDegiskeni = "GEMINI_MODEL";

    /// <summary>Ortam değişkeni verilmezse kullanılan model (Google'ın güncel Flash modeline yönlenir).</summary>
    public const string VarsayilanModel = "gemini-flash-latest";

    private const string ApiAdresi = "https://generativelanguage.googleapis.com/v1beta/models/";

    /// <summary>Uygulama boyunca tek HttpClient kullanılır (her istekte yenisini açmak soket tüketir).</summary>
    private static readonly HttpClient Istemci = new() { Timeout = TimeSpan.FromSeconds(60) };

    private readonly string? _anahtar;

    /// <summary>Anahtarı ve modeli ortam değişkenlerinden okuyarak servisi oluşturur.</summary>
    public GeminiServisi() : this(OrtamDegiskeni(AnahtarDegiskeni), OrtamDegiskeni(ModelDegiskeni))
    {
    }

    /// <summary>Anahtar ve model doğrudan verilerek servis oluşturur (test için).</summary>
    public GeminiServisi(string? anahtar, string? model)
    {
        _anahtar = string.IsNullOrWhiteSpace(anahtar) ? null : anahtar.Trim();
        ModelAdi = string.IsNullOrWhiteSpace(model) ? VarsayilanModel : model.Trim();
    }

    /// <inheritdoc />
    public bool HazirMi => _anahtar is not null;

    /// <inheritdoc />
    public string ModelAdi { get; }

    /// <summary>Anahtar tanımlı değilken kullanıcıya gösterilen açıklama.</summary>
    public static string AnahtarYokMesaji =>
        "Gemini API anahtarı tanımlı değil, yapay zekâ özellikleri kullanılamıyor." + Environment.NewLine +
        "1) aistudio.google.com/apikey adresinden ücretsiz bir anahtar alın." + Environment.NewLine +
        $"2) Komut isteminde setx {AnahtarDegiskeni} \"anahtarınız\" komutunu çalıştırın." + Environment.NewLine +
        "3) Uygulamayı kapatıp yeniden açın.";

    /// <inheritdoc />
    public async Task<string> MetinUretAsync(string sistemTalimati, string istem, CancellationToken iptal = default)
    {
        var govde = IstekGovdesi(sistemTalimati, istem, new JsonObject { ["temperature"] = 0.6 });
        return await GonderAsync(govde, iptal).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async Task<JsonNode> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema,
        CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(sema);
        var ayarlar = new JsonObject
        {
            ["temperature"] = 0.1,
            ["responseMimeType"] = "application/json",
            ["responseSchema"] = sema.DeepClone()
        };
        var metin = await GonderAsync(IstekGovdesi(sistemTalimati, istem, ayarlar), iptal).ConfigureAwait(false);
        try
        {
            return JsonNode.Parse(JsonBloguAyikla(metin))
                   ?? throw new YapayZekaException("Yapay zekâ boş bir cevap döndürdü. Lütfen tekrar deneyin.");
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException("Yapay zekânın cevabı anlaşılamadı. Lütfen isteği farklı yazıp tekrar deneyin.", ex);
        }
    }

    /// <summary>generateContent isteğinin JSON gövdesini oluşturur.</summary>
    private static JsonObject IstekGovdesi(string sistemTalimati, string istem, JsonObject uretimAyarlari) => new()
    {
        ["systemInstruction"] = new JsonObject
        {
            ["parts"] = new JsonArray(new JsonObject { ["text"] = sistemTalimati })
        },
        ["contents"] = new JsonArray(new JsonObject
        {
            ["role"] = "user",
            ["parts"] = new JsonArray(new JsonObject { ["text"] = istem })
        }),
        ["generationConfig"] = uretimAyarlari
    };

    /// <summary>İsteği gönderir, HTTP ve ağ hatalarını anlamlı mesajlara çevirir, cevap metnini döndürür.</summary>
    private async Task<string> GonderAsync(JsonObject govde, CancellationToken iptal)
    {
        if (_anahtar is null)
            throw new YapayZekaException(AnahtarYokMesaji);

        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{ApiAdresi}{ModelAdi}:generateContent");
        // Anahtar adres satırına değil başlığa yazılır; böylece hata mesajlarında ve kayıtlarda görünmez.
        istek.Headers.Add("x-goog-api-key", _anahtar);
        istek.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        istek.Content = new StringContent(govde.ToJsonString(), Encoding.UTF8, "application/json");

        HttpResponseMessage cevap;
        try
        {
            cevap = await Istemci.SendAsync(istek, iptal).ConfigureAwait(false);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new YapayZekaException("Yapay zekâ servisi zamanında cevap vermedi. Biraz sonra tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new YapayZekaException(
                "Yapay zekâ servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }

        using (cevap)
        {
            var icerik = await cevap.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            if (!cevap.IsSuccessStatusCode)
                throw HttpHatasi(cevap.StatusCode, icerik);
            return CevapMetni(icerik);
        }
    }

    /// <summary>API'nin hata kodunu kullanıcıya anlatılabilir bir mesaja çevirir.</summary>
    private YapayZekaException HttpHatasi(HttpStatusCode kod, string icerik)
    {
        string? apiMesaji = null;
        try
        {
            apiMesaji = JsonNode.Parse(icerik)?["error"]?["message"]?.GetValue<string>();
        }
        catch (JsonException)
        {
            // Hata gövdesi JSON değilse yalnızca durum koduna göre mesaj verilir.
        }

        var anahtarHatali = apiMesaji?.Contains("API key", StringComparison.OrdinalIgnoreCase) == true;
        var faturaGerekli = apiMesaji?.Contains("billing", StringComparison.OrdinalIgnoreCase) == true;
        var mesaj = kod switch
        {
            HttpStatusCode.Forbidden when faturaGerekli =>
                "Gemini API bu anahtarın Google projesinde kullanıma açık değil (ücretsiz kullanım bu proje için kapalı)." +
                Environment.NewLine + "aistudio.google.com adresinden projede faturalandırmayı açın ya da başka bir " +
                $"Google hesabıyla yeni bir anahtar alıp {AnahtarDegiskeni} ortam değişkenine yazın.",
            HttpStatusCode.BadRequest when anahtarHatali =>
                $"Gemini API anahtarı geçersiz. {AnahtarDegiskeni} ortam değişkenindeki anahtarı kontrol edin.",
            HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden =>
                $"Gemini API anahtarının bu işleme izni yok. {AnahtarDegiskeni} ortam değişkenindeki anahtarı kontrol edin.",
            HttpStatusCode.NotFound =>
                $"'{ModelAdi}' modeli bulunamadı. {ModelDegiskeni} ortam değişkenini silin ya da geçerli bir model adı yazın.",
            HttpStatusCode.TooManyRequests =>
                "Yapay zekâ kullanım kotası doldu. Bir dakika bekleyip tekrar deneyin.",
            >= HttpStatusCode.InternalServerError =>
                "Yapay zekâ servisi şu anda yanıt veremiyor. Biraz sonra tekrar deneyin.",
            _ => "Yapay zekâ isteği kabul edilmedi" + (apiMesaji is null ? "." : $": {apiMesaji}")
        };
        return new YapayZekaException(mesaj);
    }

    /// <summary>generateContent cevabından üretilen metni çıkarır; engellenen ya da boş cevapta hata verir.</summary>
    private static string CevapMetni(string icerik)
    {
        JsonNode? kok;
        try
        {
            kok = JsonNode.Parse(icerik);
        }
        catch (JsonException ex)
        {
            throw new YapayZekaException("Yapay zekâ servisinden beklenmeyen bir cevap geldi.", ex);
        }

        if (kok?["promptFeedback"]?["blockReason"] is not null)
            throw new YapayZekaException("İstek yapay zekâ güvenlik filtresine takıldı. Lütfen farklı ifadelerle yazın.");

        var parcalar = kok?["candidates"]?[0]?["content"]?["parts"]?.AsArray();
        var metin = new StringBuilder();
        foreach (var parca in parcalar ?? new JsonArray())
        {
            // Düşünme (thought) parçaları cevaba dahil edilmez.
            if (parca?["thought"]?.GetValue<bool>() == true)
                continue;
            metin.Append(parca?["text"]?.GetValue<string>());
        }

        if (metin.Length == 0)
            throw new YapayZekaException("Yapay zekâ bu istek için cevap üretemedi. Lütfen tekrar deneyin.");
        return metin.ToString().Trim();
    }

    /// <summary>Cevap ```json ... ``` bloğu içinde gelirse yalnızca JSON kısmını alır.</summary>
    private static string JsonBloguAyikla(string metin)
    {
        var bas = metin.IndexOf('{');
        var son = metin.LastIndexOf('}');
        return bas >= 0 && son > bas ? metin[bas..(son + 1)] : metin;
    }

    /// <summary>
    /// Ortam değişkenini önce işlemden, yoksa kullanıcı ayarlarından okur. setx ile tanımlanan değişken,
    /// Visual Studio yeniden başlatılmadan da bu sayede görülür.
    /// </summary>
    private static string? OrtamDegiskeni(string ad) =>
        Environment.GetEnvironmentVariable(ad) ??
        (OperatingSystem.IsWindows() ? Environment.GetEnvironmentVariable(ad, EnvironmentVariableTarget.User) : null);
}
