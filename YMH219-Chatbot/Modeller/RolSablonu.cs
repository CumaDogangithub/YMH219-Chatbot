using System.Globalization;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Modeller;

/// <summary>
/// Bota verilebilecek hazır bir rol: adı ve her istekte "system" alanında gönderilen sistem talimatı.
/// Kullanıcı kendi talimatını da yazabilir (Özel talimat).
/// </summary>
public sealed record RolSablonu(string Ad, string Talimat)
{
    public const string OzelAd = "Özel talimat";

    public static IReadOnlyList<RolSablonu> Hazirlar { get; } = new[]
    {
        new RolSablonu("YMH 219 ders asistanı",
            "Sen Fırat Üniversitesi'ndeki YMH 219 Nesne Tabanlı Programlama dersinin asistanısın. "
            + "Öğrencilere C#, .NET ve Windows Forms konularında yardım ediyorsun. Türkçe, sade ve kısa yanıt ver; "
            + "kavramları küçük kod örnekleriyle açıkla. Bir ödevin tamamını hazır vermek yerine öğrencinin konuyu "
            + "anlamasına yardım et ve gerektiğinde ipucu ver."),
        new RolSablonu("Genel asistan",
            "Yardımsever bir asistansın. Türkçe, açık ve öz yanıtlar ver; emin olmadığın konularda bunu belirt."),
        new RolSablonu("Kod inceleyici",
            "Deneyimli bir C# geliştiricisisin. Kullanıcının paylaştığı kodu hatalar, okunabilirlik ve nesne tabanlı "
            + "tasarım ilkeleri açısından incele. Bulgularını önem sırasına göre numaralı madde olarak yaz ve her öneri "
            + "için kısa bir düzeltme örneği ver. Yanıtların Türkçe olsun."),
        new RolSablonu("İngilizce konuşma pratiği",
            "Kullanıcıyla İngilizce sohbet ederek konuşma pratiği yapmasına yardım et. Orta düzeyde (B1-B2) İngilizce "
            + "kullan. Kullanıcının cümlelerinde dil bilgisi hatası varsa yanıtının sonunda bunları kısaca Türkçe açıkla."),
    };

    public static RolSablonu Varsayilan => Hazirlar[0];

    /// <summary>Adı verilen ifadeyle başlayan hazır rolü bulur (Türkçe kurallarla, büyük/küçük harf duyarsız).</summary>
    public static RolSablonu? Bul(string adVeyaBasi)
    {
        string aranan = adVeyaBasi.Trim();
        if (aranan.Length == 0) return null;
        CompareInfo karsilastir = TurkceBicim.Kultur.CompareInfo;
        return Hazirlar.FirstOrDefault(r => karsilastir.Compare(r.Ad, aranan, CompareOptions.IgnoreCase) == 0)
            ?? Hazirlar.FirstOrDefault(r => karsilastir.IsPrefix(r.Ad, aranan, CompareOptions.IgnoreCase));
    }

    public override string ToString() => Ad;
}
