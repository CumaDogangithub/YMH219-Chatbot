using System.Text.Encodings.Web;
using System.Text.Json;
using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Servisler;

/// <summary>Kullanıcı tercihlerini %LocalAppData%\YMH219-Chatbot\ayarlar.json dosyasında tutar.</summary>
public sealed class JsonAyarDeposu : IAyarDeposu
{
    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, // Türkçe karakterler \u0131 gibi kaçışlarla değil, olduğu gibi yazılır
    };

    private readonly string _dosyaYolu;

    public JsonAyarDeposu(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
    }

    public SohbetAyarlari Yukle()
    {
        SohbetAyarlari ayarlar;
        try
        {
            ayarlar = File.Exists(_dosyaYolu)
                ? JsonSerializer.Deserialize<SohbetAyarlari>(File.ReadAllText(_dosyaYolu), Secenekler) ?? new SohbetAyarlari()
                : new SohbetAyarlari();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            // Bozuk ya da okunamayan bir ayar dosyası uygulamanın açılmasını engellemesin.
            ayarlar = new SohbetAyarlari();
        }
        ayarlar.Duzelt();
        return ayarlar;
    }

    public void Kaydet(SohbetAyarlari ayarlar)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu)!);
        File.WriteAllText(_dosyaYolu, JsonSerializer.Serialize(ayarlar, Secenekler));
    }
}
