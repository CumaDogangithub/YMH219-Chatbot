using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Servisler.Anthropic;

/// <summary>
/// Claude Messages API istemcisi. HttpClient ile JSON gövdeli bir POST isteği gönderir, yanıtı
/// Server-Sent Events akışı olarak parça parça okur ve ağ/API hatalarını uygulamanın kendi hata türlerine çevirir.
/// </summary>
public sealed class AnthropicIstemcisi : ISohbetIstemcisi
{
    public const string VarsayilanAdres = "https://api.anthropic.com/";

    /// <summary>Kullanılan API sürümü; her istekte anthropic-version başlığıyla gönderilir.</summary>
    public const string ApiSurumu = "2026-10-21";

    /// <summary>Geçici hatalarda (aşırı yük, istek sınırı, bağlantı sorunu) en fazla kaç kez yeniden denenir.</summary>
    public const int EnFazlaYenidenDeneme = 2;

    private static readonly TimeSpan EnUzunBekleme = TimeSpan.FromSeconds(20);

    private readonly HttpClient _http;
    private readonly IKimlikDeposu _kimlikler;
    private readonly Uri _adres;
    private readonly TimeSpan _akisZamanAsimi;

    /// <param name="http">Uygulama boyunca paylaşılan HttpClient.</param>
    /// <param name="kimlikler">API anahtarının okunacağı yer; anahtar her istekte yeniden okunur.</param>
    /// <param name="adres">API adresi; verilmezse https://api.anthropic.com/.</param>
    /// <param name="akisZamanAsimi">Akış sırasında hiç veri gelmeden beklenecek en uzun süre (varsayılan 120 sn).</param>
    public AnthropicIstemcisi(HttpClient http, IKimlikDeposu kimlikler, Uri? adres = null, TimeSpan? akisZamanAsimi = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _kimlikler = kimlikler ?? throw new ArgumentNullException(nameof(kimlikler));
        _adres = adres ?? new Uri(VarsayilanAdres);
        _akisZamanAsimi = akisZamanAsimi ?? TimeSpan.FromSeconds(120);
    }

    public Uri Adres => _adres;

    /// <summary>
    /// ANTHROPIC_BASE_URL ortam değişkeni tanımlıysa o adresi döndürür, yoksa null. Anthropic'in resmî
    /// kitaplıkları da bu değişkeni kullanır; kurum içi bir ağ geçidi ya da test sunucusu için işe yarar.
    /// </summary>
    public static Uri? OrtamdakiAdres()
    {
        string deger = (Environment.GetEnvironmentVariable("ANTHROPIC_BASE_URL") ?? "").Trim();
        if (deger.Length == 0) return null;
        if (!deger.EndsWith("/")) deger += "/";
        return Uri.TryCreate(deger, UriKind.Absolute, out Uri? adres)
               && (adres.Scheme == Uri.UriSchemeHttps || adres.Scheme == Uri.UriSchemeHttp) ? adres : null;
    }

    public async IAsyncEnumerable<YanitOlayi> YanitAkisiAsync(SohbetIstegi istek, [EnumeratorCancellation] CancellationToken iptal = default)
    {
        ApiKimlikBilgisi kimlik = _kimlikler.Oku() ?? throw new ApiAnahtariYokHatasi();
        string govde = JsonSerializer.Serialize(GovdeOlustur(istek));

        // Geçici hatalarda kısa bir beklemeden sonra aynı istek yeniden gönderilir (en fazla iki kez).
        HttpResponseMessage yanit;
        for (int deneme = 0; ; deneme++)
        {
            Gonderim sonuc = await GonderAsync(HttpMethod.Post, "v1/messages", govde, kimlik, iptal).ConfigureAwait(false);
            if (sonuc.Yanit is not null)
            {
                yanit = sonuc.Yanit;
                break;
            }

            SohbetHatasi hata = sonuc.Hata!;
            TimeSpan? bekleme = YenidenDenemeBeklemesi(hata, deneme);
            if (bekleme is null) throw hata;
            yield return new YenidenDeneniyor(deneme + 1, EnFazlaYenidenDeneme, bekleme.Value, hata.Message);
            await Task.Delay(bekleme.Value, iptal).ConfigureAwait(false);
        }

        using (yanit)
        {
            await foreach (YanitOlayi olay in AkisiOkuAsync(yanit, iptal).ConfigureAwait(false))
                yield return olay;
        }
    }

    public async Task<IReadOnlyList<ModelBilgisi>> ModelleriGetirAsync(ApiKimlikBilgisi? kimlik = null, CancellationToken iptal = default)
    {
        kimlik ??= _kimlikler.Oku() ?? throw new ApiAnahtariYokHatasi();
        Gonderim sonuc = await GonderAsync(HttpMethod.Get, "v1/models?limit=100", null, kimlik, iptal).ConfigureAwait(false);
        if (sonuc.Yanit is null) throw sonuc.Hata!;

        using HttpResponseMessage yanit = sonuc.Yanit;
        ModelListesiJson? liste;
        try
        {
            string icerik = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            liste = JsonSerializer.Deserialize<ModelListesiJson>(icerik);
        }
        catch (JsonException ex)
        {
            throw new BeklenmeyenYanitHatasi("Model listesi çözümlenemedi.", ex);
        }
        catch (Exception ex) when (ex is HttpRequestException or IOException)
        {
            throw new YanitKesildiHatasi(ex);
        }
        if (liste?.Veriler is null) throw new BeklenmeyenYanitHatasi("Model listesi boş geldi.");

        return liste.Veriler
            .Where(m => !string.IsNullOrWhiteSpace(m.Kimlik))
            .Select(m => new ModelBilgisi(m.Kimlik, string.IsNullOrWhiteSpace(m.GorunenAd) ? m.Kimlik : m.GorunenAd!))
            .ToList();
    }

    /// <summary>Uygulamanın isteğini API'nin beklediği JSON gövdesine dönüştürür.</summary>
    internal static MesajIstegiJson GovdeOlustur(SohbetIstegi istek) => new()
    {
        Model = istek.Model,
        MaksimumToken = istek.MaksimumToken,
        Sistem = string.IsNullOrWhiteSpace(istek.SistemTalimati) ? null : istek.SistemTalimati,
        Akis = true,
        Mesajlar = istek.Mesajlar
            .Select(m => new ApiMesajiJson { Rol = m.Rol == MesajRolu.Kullanici ? "user" : "assistant", Icerik = m.Metin })
            .ToList(),
    };

    /// <summary>İsteği gönderir. Başarılıysa yanıtı, değilse hatayı döndürür (hata fırlatmaz; yeniden deneme kararı çağırana kalır).</summary>
    private async Task<Gonderim> GonderAsync(HttpMethod yontem, string yol, string? govde, ApiKimlikBilgisi kimlik, CancellationToken iptal)
    {
        using HttpRequestMessage istek = new(yontem, new Uri(_adres, yol));
        // Anahtar kaynak koda ya da HttpClient'ın varsayılan başlıklarına yazılmaz; her istekte depodan okunup eklenir.
        istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", kimlik.Anahtar);
        istek.Headers.Add("anthropic-version", ApiSurumu);
        if (!string.IsNullOrWhiteSpace(kimlik.CalismaAlani)) istek.Headers.Add("anthropic-workspace-id", kimlik.CalismaAlani);
        if (govde is not null) istek.Content = new StringContent(govde, Encoding.UTF8, "application/json");

        HttpResponseMessage yanit;
        try
        {
            // ResponseHeadersRead: yanıtın tamamı beklenmez; başlıklar gelir gelmez akış okunmaya başlanır.
            yanit = await _http.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, iptal).ConfigureAwait(false);
        }
        catch (OperationCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            return new Gonderim(null, new ZamanAsimiHatasi(_http.Timeout, ex)); // HttpClient.Timeout süresi doldu
        }
        catch (HttpRequestException ex)
        {
            return new Gonderim(null, new ServiseErisilemediHatasi(_adres.Host, ex));
        }

        if (yanit.IsSuccessStatusCode) return new Gonderim(yanit, null);

        using (yanit)
        {
            string icerik;
            try
            {
                icerik = await yanit.Content.ReadAsStringAsync(iptal).ConfigureAwait(false);
            }
            catch (Exception ex) when (ex is HttpRequestException or IOException)
            {
                icerik = "";
            }
            return new Gonderim(null, HataOlustur(yanit, icerik));
        }
    }

    private async IAsyncEnumerable<YanitOlayi> AkisiOkuAsync(HttpResponseMessage yanit, [EnumeratorCancellation] CancellationToken iptal)
    {
        string? icerikTuru = yanit.Content.Headers.ContentType?.MediaType;
        if (!string.Equals(icerikTuru, "text/event-stream", StringComparison.OrdinalIgnoreCase))
            throw new BeklenmeyenYanitHatasi($"Akış (text/event-stream) yerine \"{icerikTuru ?? "türü belirtilmemiş"}\" içerik geldi.");

        using CancellationTokenSource zamanAsimi = CancellationTokenSource.CreateLinkedTokenSource(iptal);
        Stream akis = await yanit.Content.ReadAsStreamAsync(zamanAsimi.Token).ConfigureAwait(false);
        using SunucuOlayiOkuyucu okuyucu = new(akis);
        // Durdur'a basılınca bekleyen okuma hemen bitsin diye akış kapatılır (okuma iptali dinlemese bile).
        using CancellationTokenRegistration kayit = zamanAsimi.Token.Register(() => akis.Dispose());

        string durmaNedeni = "";
        TokenKullanimi kullanim = default;
        bool dusunmeBildirildi = false;
        while (true)
        {
            SunucuOlayi? olay = await SonrakiOlayAsync(okuyucu, zamanAsimi, iptal).ConfigureAwait(false);
            if (olay is null) throw new YanitKesildiHatasi(); // message_stop gelmeden akış bitti

            AkisOlayiJson veri = Cozumle(olay);
            switch (veri.Tur)
            {
                case "message_start":
                    kullanim = new TokenKullanimi(veri.Mesaj?.Kullanim?.Girdi ?? 0, veri.Mesaj?.Kullanim?.Cikti ?? 0);
                    yield return new YanitBasladi(veri.Mesaj?.Model ?? "");
                    break;

                case "content_block_start" when !dusunmeBildirildi && veri.IcerikBlogu?.Tur is "thinking" or "redacted_thinking":
                    // Model önce düşünüyor; düşünce metni gösterilmez, yalnızca kullanıcıya bilgi verilir.
                    dusunmeBildirildi = true;
                    yield return new DusunmeBasladi();
                    break;

                case "content_block_delta" when veri.Degisiklik?.Tur == "text_delta" && !string.IsNullOrEmpty(veri.Degisiklik.Metin):
                    yield return new MetinParcasi(veri.Degisiklik.Metin);
                    break;

                case "message_delta":
                    durmaNedeni = veri.Degisiklik?.DurmaNedeni ?? durmaNedeni;
                    if (veri.Kullanim is { } k) kullanim = new TokenKullanimi(k.Girdi ?? kullanim.Girdi, k.Cikti ?? kullanim.Cikti);
                    break;

                case "message_stop":
                    yield return new YanitBitti(durmaNedeni, kullanim);
                    yield break;

                case "error":
                    // Yanıt başladıktan sonra oluşan hata (ör. overloaded_error) akışın içinde gelir.
                    throw new ApiHatasi(null, veri.Hata?.Tur ?? "error", veri.Hata?.Mesaj ?? "");

                // "ping", düşünme ayrıntıları ve bilinmeyen olaylar yok sayılır; yeni API sürümleri yeni olaylar ekleyebilir.
            }
        }
    }

    private async Task<SunucuOlayi?> SonrakiOlayAsync(SunucuOlayiOkuyucu okuyucu, CancellationTokenSource zamanAsimi, CancellationToken iptal)
    {
        try
        {
            zamanAsimi.CancelAfter(_akisZamanAsimi); // her olayda süre baştan başlar
            return await okuyucu.SonrakiAsync(zamanAsimi.Token).ConfigureAwait(false);
        }
        catch (Exception ex) when (iptal.IsCancellationRequested && ex is OperationCanceledException or ObjectDisposedException or IOException)
        {
            throw new OperationCanceledException("Yanıt kullanıcı tarafından durduruldu.", ex, iptal);
        }
        catch (Exception ex) when (zamanAsimi.IsCancellationRequested && ex is OperationCanceledException or ObjectDisposedException or IOException)
        {
            throw new ZamanAsimiHatasi(_akisZamanAsimi, ex);
        }
        catch (Exception ex) when (ex is IOException or HttpRequestException)
        {
            throw new YanitKesildiHatasi(ex);
        }
    }

    private static AkisOlayiJson Cozumle(SunucuOlayi olay)
    {
        try
        {
            AkisOlayiJson veri = JsonSerializer.Deserialize<AkisOlayiJson>(olay.Veri) ?? new AkisOlayiJson();
            if (veri.Tur.Length == 0) veri.Tur = olay.Ad;
            return veri;
        }
        catch (JsonException ex)
        {
            throw new BeklenmeyenYanitHatasi($"\"{olay.Ad}\" olayının verisi çözümlenemedi.", ex);
        }
    }

    private static ApiHatasi HataOlustur(HttpResponseMessage yanit, string icerik)
    {
        int kod = (int)yanit.StatusCode;
        string tur = "http_" + kod;
        string mesaj = yanit.ReasonPhrase ?? "";
        string? istekKimligi = BaslikDegeri(yanit, "request-id");
        try
        {
            HataYanitiJson? hata = JsonSerializer.Deserialize<HataYanitiJson>(icerik);
            if (hata?.Hata is { } bilgi && bilgi.Tur.Length > 0)
            {
                tur = bilgi.Tur;
                mesaj = bilgi.Mesaj;
                istekKimligi ??= hata.IstekKimligi;
            }
        }
        catch (JsonException)
        {
            // JSON olmayan yanıt (ör. araya giren bir vekil sunucunun sayfası): metnin başı gösterilir.
            if (icerik.Trim().Length > 0) mesaj = TurkceBicim.Kisalt(icerik, 200);
        }

        TimeSpan? bekleme = yanit.Headers.RetryAfter?.Delta;
        if (bekleme is null && yanit.Headers.RetryAfter?.Date is DateTimeOffset tarih) bekleme = tarih - DateTimeOffset.UtcNow;
        bool? yenidenDene = BaslikDegeri(yanit, "x-should-retry") switch
        {
            "true" => true,
            "false" => false,
            _ => null,
        };
        return new ApiHatasi(kod, tur, mesaj, istekKimligi, bekleme, yenidenDene);
    }

    private static string? BaslikDegeri(HttpResponseMessage yanit, string ad) =>
        yanit.Headers.TryGetValues(ad, out IEnumerable<string>? degerler) ? degerler.FirstOrDefault() : null;

    /// <summary>Geçici hatada ne kadar beklenip yeniden deneneceği; yeniden denenmeyecekse null.</summary>
    private static TimeSpan? YenidenDenemeBeklemesi(SohbetHatasi hata, int deneme)
    {
        if (deneme >= EnFazlaYenidenDeneme || !hata.YenidenDenenebilir) return null;

        TimeSpan bekleme = hata is ApiHatasi { BeklemeSuresi: TimeSpan sunucununOnerisi }
            ? sunucununOnerisi
            : TimeSpan.FromSeconds(Math.Pow(2, deneme)); // 1 sn, 2 sn: üstel bekleme
        if (bekleme < TimeSpan.Zero) bekleme = TimeSpan.Zero;
        return bekleme <= EnUzunBekleme ? bekleme : null;
    }

    private sealed record Gonderim(HttpResponseMessage? Yanit, SohbetHatasi? Hata);
}
