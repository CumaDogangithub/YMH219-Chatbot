using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler;

/// <summary>API anahtarının güvenli biçimde saklandığı yer.</summary>
public interface IKimlikDeposu
{
    /// <summary>Kayıtlı anahtar; yoksa ANTHROPIC_API_KEY ortam değişkeni; o da yoksa null.</summary>
    ApiKimlikBilgisi? Oku();

    void Kaydet(string anahtar, string? calismaAlani);

    void Sil();
}
