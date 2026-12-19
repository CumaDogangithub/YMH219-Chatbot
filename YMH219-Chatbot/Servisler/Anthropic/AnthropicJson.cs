using System.Text.Json.Serialization;

namespace YMH219_Chatbot.Servisler.Anthropic;

// Claude Messages API'nin JSON biçimine karşılık gelen veri sınıfları. [JsonPropertyName] öznitelikleri
// C# özellik adlarını API'deki alan adlarına (snake_case) bağlar. Yalnızca bu klasördeki kod tarafından kullanılır.

/// <summary>POST /v1/messages isteğinin gövdesi.</summary>
internal sealed class MesajIstegiJson
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("max_tokens")]
    public int MaksimumToken { get; set; }

    [JsonPropertyName("system")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Sistem { get; set; }

    [JsonPropertyName("messages")]
    public List<ApiMesajiJson> Mesajlar { get; set; } = new();

    [JsonPropertyName("stream")]
    public bool Akis { get; set; }
}

internal sealed class ApiMesajiJson
{
    [JsonPropertyName("role")]
    public string Rol { get; set; } = "";

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = "";
}

/// <summary>
/// Akıştaki bir olayın "data:" satırı. Olay türüne göre (type) alanların yalnızca bir kısmı doludur:
/// message_start → message, content_block_start → content_block, content_block_delta → delta,
/// message_delta → delta + usage, error → error.
/// </summary>
internal sealed class AkisOlayiJson
{
    [JsonPropertyName("type")]
    public string Tur { get; set; } = "";

    [JsonPropertyName("message")]
    public MesajBilgisiJson? Mesaj { get; set; }

    [JsonPropertyName("content_block")]
    public IcerikBloguJson? IcerikBlogu { get; set; }

    [JsonPropertyName("delta")]
    public DegisiklikJson? Degisiklik { get; set; }

    [JsonPropertyName("usage")]
    public KullanimJson? Kullanim { get; set; }

    [JsonPropertyName("error")]
    public HataBilgisiJson? Hata { get; set; }
}

internal sealed class MesajBilgisiJson
{
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    [JsonPropertyName("usage")]
    public KullanimJson? Kullanim { get; set; }
}

internal sealed class IcerikBloguJson
{
    [JsonPropertyName("type")]
    public string? Tur { get; set; }
}

internal sealed class DegisiklikJson
{
    [JsonPropertyName("type")]
    public string? Tur { get; set; }

    [JsonPropertyName("text")]
    public string? Metin { get; set; }

    [JsonPropertyName("stop_reason")]
    public string? DurmaNedeni { get; set; }
}

internal sealed class KullanimJson
{
    [JsonPropertyName("input_tokens")]
    public int? Girdi { get; set; }

    [JsonPropertyName("output_tokens")]
    public int? Cikti { get; set; }
}

/// <summary>Hata yanıtı: {"type":"error","error":{"type":…,"message":…},"request_id":…}</summary>
internal sealed class HataYanitiJson
{
    [JsonPropertyName("error")]
    public HataBilgisiJson? Hata { get; set; }

    [JsonPropertyName("request_id")]
    public string? IstekKimligi { get; set; }
}

internal sealed class HataBilgisiJson
{
    [JsonPropertyName("type")]
    public string Tur { get; set; } = "";

    [JsonPropertyName("message")]
    public string Mesaj { get; set; } = "";
}

/// <summary>GET /v1/models yanıtı.</summary>
internal sealed class ModelListesiJson
{
    [JsonPropertyName("data")]
    public List<ModelJson>? Veriler { get; set; }
}

internal sealed class ModelJson
{
    [JsonPropertyName("id")]
    public string Kimlik { get; set; } = "";

    [JsonPropertyName("display_name")]
    public string? GorunenAd { get; set; }
}
