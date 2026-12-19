using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler;

/// <summary>Kullanıcı tercihlerinin saklandığı yer.</summary>
public interface IAyarDeposu
{
    /// <summary>Kayıtlı ayarlar; dosya yoksa ya da bozuksa varsayılan ayarlar.</summary>
    SohbetAyarlari Yukle();

    void Kaydet(SohbetAyarlari ayarlar);
}
