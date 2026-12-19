namespace YMH219_Chatbot.Ortak;

/// <summary>
/// Uygulamanın kendi hata türlerinin taban sınıfı. Arayüz bu türü yakalar: <see cref="Exception.Message"/>
/// kullanıcıya gösterilecek Türkçe açıklamadır, <see cref="Ayrinti"/> ise (varsa) teknik ayrıntıdır.
/// </summary>
public class SohbetHatasi : Exception
{
    public SohbetHatasi(string mesaj, string? ayrinti = null, Exception? icHata = null)
        : base(mesaj, icHata)
    {
        Ayrinti = ayrinti;
    }

    /// <summary>Teknik ayrıntı: sunucunun yanıtı, HTTP kodu, iç hata iletisi vb.</summary>
    public string? Ayrinti { get; }

    /// <summary>Aynı istek biraz sonra yeniden gönderilirse başarılı olabilir mi?</summary>
    public virtual bool YenidenDenenebilir => false;
}

/// <summary>API anahtarı ne ayarlarda ne de ortam değişkeninde bulunabildi.</summary>
public sealed class ApiAnahtariYokHatasi : SohbetHatasi
{
    public ApiAnahtariYokHatasi()
        : base("Claude API anahtarı girilmemiş. Ayarlar > Bağlantı ve Ayarlar… penceresinden anahtarınızı girin "
             + "ya da ANTHROPIC_API_KEY ortam değişkenini tanımlayın.")
    {
    }
}

/// <summary>Sunucuya hiç ulaşılamadı: internet yok, ad çözülemedi, bağlantı reddedildi…</summary>
public sealed class ServiseErisilemediHatasi : SohbetHatasi
{
    public ServiseErisilemediHatasi(string sunucu, Exception icHata)
        : base($"Claude API'ye ulaşılamadı ({sunucu}). İnternet bağlantınızı, güvenlik duvarını ya da vekil sunucu (proxy) ayarlarını kontrol edin.",
               IcHataMetni(icHata), icHata)
    {
        Sunucu = sunucu;
    }

    public string Sunucu { get; }

    public override bool YenidenDenenebilir => true;

    private static string IcHataMetni(Exception hata)
    {
        // HttpRequestException asıl nedeni (ör. SocketException) çoğu zaman iç hatada taşır.
        string metin = hata.Message;
        if (hata.InnerException is { } ic && !metin.Contains(ic.Message)) metin += " → " + ic.Message;
        return metin;
    }
}

/// <summary>Sunucu belirlenen süre içinde yanıt vermedi.</summary>
public sealed class ZamanAsimiHatasi : SohbetHatasi
{
    public ZamanAsimiHatasi(TimeSpan sure, Exception? icHata = null)
        : base($"Sunucu {sure.TotalSeconds:0} saniye içinde yanıt vermedi. Bağlantınızı kontrol edip yeniden deneyin.", null, icHata)
    {
        Sure = sure;
    }

    public TimeSpan Sure { get; }
}

/// <summary>Yanıt akışı tamamlanmadan bağlantı kesildi.</summary>
public sealed class YanitKesildiHatasi : SohbetHatasi
{
    public YanitKesildiHatasi(Exception? icHata = null)
        : base("Yanıt tamamlanmadan bağlantı kesildi. Mesajınızı yeniden gönderebilirsiniz.", icHata?.Message, icHata)
    {
    }
}

/// <summary>Sunucudan beklenmeyen biçimde, çözümlenemeyen bir yanıt geldi.</summary>
public sealed class BeklenmeyenYanitHatasi : SohbetHatasi
{
    public BeklenmeyenYanitHatasi(string ayrinti, Exception? icHata = null)
        : base("Sunucudan beklenmeyen biçimde bir yanıt geldi.", ayrinti, icHata)
    {
    }
}

/// <summary>Sohbet dosyası kaydedilemedi ya da okunamadı.</summary>
public sealed class SohbetDosyasiHatasi : SohbetHatasi
{
    public SohbetDosyasiHatasi(string mesaj, string dosyaYolu, Exception? icHata = null)
        : base(mesaj, dosyaYolu, icHata)
    {
    }
}

/// <summary>Claude API'nin döndürdüğü hata: HTTP hata kodu ya da akış sırasında gelen "error" olayı.</summary>
public sealed class ApiHatasi : SohbetHatasi
{
    private readonly bool? _sunucuYenidenDeneOnerisi;

    public ApiHatasi(int? durumKodu, string hataTuru, string apiMesaji, string? istekKimligi = null,
                     TimeSpan? beklemeSuresi = null, bool? sunucuYenidenDeneOnerisi = null)
        : base(TurkceAciklama(hataTuru, apiMesaji, beklemeSuresi), AyrintiMetni(durumKodu, hataTuru, apiMesaji, istekKimligi))
    {
        DurumKodu = durumKodu;
        HataTuru = hataTuru;
        ApiMesaji = apiMesaji;
        IstekKimligi = istekKimligi;
        BeklemeSuresi = beklemeSuresi;
        _sunucuYenidenDeneOnerisi = sunucuYenidenDeneOnerisi;
    }

    /// <summary>HTTP durum kodu; akış içinde gelen hatalarda null.</summary>
    public int? DurumKodu { get; }

    /// <summary>API'nin hata türü (ör. authentication_error, overloaded_error).</summary>
    public string HataTuru { get; }

    public string ApiMesaji { get; }

    /// <summary>Destek ekibine bildirilebilecek istek kimliği (request-id).</summary>
    public string? IstekKimligi { get; }

    /// <summary>Sunucunun "retry-after" başlığıyla bildirdiği bekleme süresi.</summary>
    public TimeSpan? BeklemeSuresi { get; }

    // Sunucu "x-should-retry" başlığı gönderdiyse ona uyulur; göndermediyse 408, 409, 429 ve 5xx kodları yeniden denenir.
    public override bool YenidenDenenebilir =>
        _sunucuYenidenDeneOnerisi ?? (DurumKodu is 408 or 409 or 429 or >= 500);

    private static string TurkceAciklama(string tur, string apiMesaji, TimeSpan? bekleme) => tur switch
    {
        "authentication_error" => "API anahtarı geçersiz, iptal edilmiş ya da süresi dolmuş. Ayarlar'dan anahtarınızı kontrol edin.",
        "permission_error" => "Bu API anahtarının istenen işlem için izni yok ya da istek bir erişim kuralına takıldı.",
        "not_found_error" => "İstenen kaynak bulunamadı. Seçili modelin adının doğru olduğundan emin olun.",
        "billing_error" => "Hesabınızda faturalandırma sorunu var. Claude Console'da ödeme bilgilerinizi kontrol edin.",
        "rate_limit_error" => "İstek sınırına ulaşıldı. " + (bekleme is { } b && b > TimeSpan.Zero
            ? $"{Math.Ceiling(b.TotalSeconds):0} saniye sonra yeniden deneyin."
            : "Biraz bekleyip yeniden deneyin."),
        "request_too_large" => "İstek çok büyük. Geçmişi temizleyin ya da Ayarlar'dan bağlama gönderilen mesaj sayısını sınırlayın.",
        "overloaded_error" => "Claude sunucuları şu anda çok yoğun. Biraz sonra yeniden deneyin.",
        "timeout_error" => "İstek sunucu tarafında zaman aşımına uğradı. Yeniden deneyin.",
        "api_error" => "Claude sunucusunda beklenmeyen bir hata oluştu. Biraz sonra yeniden deneyin.",
        "invalid_request_error" when apiMesaji.Contains("anthropic-workspace-id") =>
            "Bu API anahtarı kuruluş kapsamlı; her istekte bir çalışma alanı belirtilmesi gerekiyor. "
            + "Ayarlar'a çalışma alanı kimliğini (wrkspc_…) girin.",
        "invalid_request_error" => "Claude API isteği geçersiz buldu.",
        _ => "Claude API bir hata döndürdü.",
    };

    private static string AyrintiMetni(int? kod, string tur, string apiMesaji, string? istekKimligi)
    {
        string metin = (kod is null ? "" : "HTTP " + kod + " · ") + tur;
        if (!string.IsNullOrWhiteSpace(apiMesaji)) metin += " · " + apiMesaji;
        if (!string.IsNullOrWhiteSpace(istekKimligi)) metin += " · istek kimliği: " + istekKimligi;
        return metin;
    }
}
