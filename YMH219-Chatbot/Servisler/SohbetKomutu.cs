using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Servisler;

public enum KomutTuru
{
    Temizle,
    Yardim,
    Model,
    Rol,
}

/// <summary>Mesaj kutusuna "/" ile başlayarak yazılan komutlar (ör. /temizle). Komutlar Claude'a gönderilmez.</summary>
public sealed record SohbetKomutu(KomutTuru Tur, string Arguman)
{
    public const string YardimMetni =
        "Komutlar:\n" +
        "   /temizle — geçmişi temizler; Claude önceki mesajları unutur\n" +
        "   /model [kimlik] — modeli gösterir ya da değiştirir (ör. /model claude-haiku-5-5)\n" +
        "   /rol [ad] — rolü gösterir ya da hazır bir role geçer (ör. /rol kod)\n" +
        "   /yardim — bu listeyi gösterir\n" +
        "Kısayollar: Enter gönderir · Shift+Enter yeni satır · Esc yanıtı durdurur · Ctrl+N yeni sohbet · "
        + "Ctrl+O aç · Ctrl+S kaydet · Ctrl+L geçmişi temizle";

    private static readonly Dictionary<string, KomutTuru> Adlar = new()
    {
        ["temizle"] = KomutTuru.Temizle,
        ["clear"] = KomutTuru.Temizle,
        ["yardim"] = KomutTuru.Yardim,
        ["help"] = KomutTuru.Yardim,
        ["model"] = KomutTuru.Model,
        ["rol"] = KomutTuru.Rol,
    };

    /// <summary>Girdi bilinen bir komutsa onu, değilse null döndürür. Bilinmeyen "/…" metinleri normal mesajdır.</summary>
    public static SohbetKomutu? Coz(string girdi)
    {
        string metin = girdi.Trim();
        if (metin.Length < 2 || metin[0] != '/') return null;

        int bosluk = metin.IndexOf(' ');
        string ad = (bosluk < 0 ? metin.Substring(1) : metin.Substring(1, bosluk - 1))
            .ToLower(TurkceBicim.Kultur)
            .Replace('ı', 'i');   // "/yardım" da "/yardim" da çalışsın

        return Adlar.TryGetValue(ad, out KomutTuru tur)
            ? new SohbetKomutu(tur, bosluk < 0 ? "" : metin.Substring(bosluk + 1).Trim())
            : null;
    }
}
