using System.Text.Json.Nodes;

namespace RestoranOtomasyonu.Business.YapayZeka;

/// <summary>
/// Metin üreten bir yapay zekâ modeliyle konuşmanın ortak sözleşmesi. Asistan servisi yalnızca bu
/// arayüzü tanır; böylece Gemini yerine başka bir model ya da testlerde sahte bir servis kullanılabilir.
/// </summary>
public interface IYapayZekaServisi
{
    /// <summary>Servisin kullanıma hazır olup olmadığı (ör. API anahtarı tanımlı mı).</summary>
    bool HazirMi { get; }

    /// <summary>Kullanılan modelin adı (ekranda bilgi olarak gösterilir).</summary>
    string ModelAdi { get; }

    /// <summary>Verilen talimat ve istemle düz metin cevap üretir.</summary>
    /// <param name="sistemTalimati">Modelin nasıl davranacağını anlatan talimat.</param>
    /// <param name="istem">Kullanıcının isteği ve gerekli veriler.</param>
    /// <param name="iptal">İsteği yarıda kesmek için.</param>
    Task<string> MetinUretAsync(string sistemTalimati, string istem, CancellationToken iptal = default);

    /// <summary>
    /// Cevabı verilen JSON şemasına uygun bir JSON nesnesi olarak üretir.
    /// </summary>
    /// <param name="sistemTalimati">Modelin nasıl davranacağını anlatan talimat.</param>
    /// <param name="istem">Kullanıcının isteği ve gerekli veriler.</param>
    /// <param name="sema">Cevabın uyması gereken şema (OpenAPI biçiminde).</param>
    /// <param name="iptal">İsteği yarıda kesmek için.</param>
    Task<JsonNode> JsonUretAsync(string sistemTalimati, string istem, JsonObject sema, CancellationToken iptal = default);
}
