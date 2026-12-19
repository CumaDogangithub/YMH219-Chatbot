using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler;

/// <summary>
/// Bir büyük dil modeli (LLM) servisine bağlanan istemcinin sözleşmesi. Sohbet servisi yalnızca bu arayüzü
/// tanır; böylece Claude yerine başka bir servis ya da testlerde sahte bir istemci kolayca kullanılabilir.
/// </summary>
public interface ISohbetIstemcisi
{
    /// <summary>İsteği gönderir ve yanıtı parça parça gelen olaylar (streaming) olarak döndürür.</summary>
    IAsyncEnumerable<YanitOlayi> YanitAkisiAsync(SohbetIstegi istek, CancellationToken iptal = default);

    /// <summary>
    /// Anahtarın kullanabildiği modelleri listeler. <paramref name="kimlik"/> verilmezse kayıtlı anahtar
    /// kullanılır (Ayarlar penceresindeki "Bağlantıyı Sına" düğmesi henüz kaydedilmemiş anahtarı sınar).
    /// </summary>
    Task<IReadOnlyList<ModelBilgisi>> ModelleriGetirAsync(ApiKimlikBilgisi? kimlik = null, CancellationToken iptal = default);
}
