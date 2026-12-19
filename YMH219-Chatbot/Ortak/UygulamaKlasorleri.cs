namespace YMH219_Chatbot.Ortak;

/// <summary>
/// Uygulamanın dosya yazdığı klasörler. Hepsi kullanıcı profilindedir; proje (depo) klasörüne hiçbir şey
/// yazılmaz. Bu sayede API anahtarı ya da kişisel sohbetler yanlışlıkla GitHub'a gönderilemez.
/// </summary>
public sealed class UygulamaKlasorleri
{
    public UygulamaKlasorleri(string veriKlasoru, string sohbetKlasoru)
    {
        VeriKlasoru = veriKlasoru;
        SohbetKlasoru = sohbetKlasoru;
    }

    /// <summary>Ayarların ve şifrelenmiş API anahtarının tutulduğu klasör (%LocalAppData%\YMH219-Chatbot).</summary>
    public string VeriKlasoru { get; }

    /// <summary>Kaydet ve Aç pencerelerinin varsayılan klasörü (Belgeler\YMH219-Chatbot).</summary>
    public string SohbetKlasoru { get; }

    public string AyarDosyasi => Path.Combine(VeriKlasoru, "ayarlar.json");

    public string KimlikDosyasi => Path.Combine(VeriKlasoru, "api-anahtari.dat");

    public static UygulamaKlasorleri Varsayilan()
    {
        string yerel = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string belgeler = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        return new UygulamaKlasorleri(Path.Combine(yerel, "YMH219-Chatbot"), Path.Combine(belgeler, "YMH219-Chatbot"));
    }
}
