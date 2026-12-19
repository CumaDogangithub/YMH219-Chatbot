using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler;

/// <summary>Sohbetlerin dosyaya kaydedilip yeniden açılması.</summary>
public interface ISohbetDeposu
{
    void Kaydet(KonusmaKaydi kayit, string dosyaYolu);

    KonusmaKaydi Yukle(string dosyaYolu);
}
