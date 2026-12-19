using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Servisler;

/// <summary>
/// API anahtarını Windows'un veri koruma arayüzüyle (DPAPI, <see cref="ProtectedData"/>) şifreleyip kullanıcı
/// profiline kaydeder. Şifreli dosyayı yalnızca aynı Windows kullanıcısı çözebilir. Dosya proje klasörünün
/// dışında olduğu için anahtar hiçbir zaman depoya (GitHub'a) gitmez. Kayıtlı anahtar yoksa
/// ANTHROPIC_API_KEY ortam değişkenine bakılır.
/// </summary>
public sealed class KorumaliKimlikDeposu : IKimlikDeposu
{
    public const string OrtamDegiskeni = "ANTHROPIC_API_KEY";

    // Şifrelemeye eklenen sabit değer: aynı kullanıcı adına çalışan başka bir program bu dosyayı kolayca çözemesin.
    private static readonly byte[] EkEntropi = Encoding.UTF8.GetBytes("YMH219-Chatbot/api-anahtari/v1");

    private readonly string _dosyaYolu;

    public KorumaliKimlikDeposu(string dosyaYolu)
    {
        _dosyaYolu = dosyaYolu;
    }

    public ApiKimlikBilgisi? Oku()
    {
        ApiKimlikBilgisi? kayitli = DosyadanOku();
        if (kayitli is not null) return kayitli;

        string? ortam = Environment.GetEnvironmentVariable(OrtamDegiskeni);
        return string.IsNullOrWhiteSpace(ortam) ? null : new ApiKimlikBilgisi(ortam.Trim(), null, AnahtarKaynagi.OrtamDegiskeni);
    }

    public void Kaydet(string anahtar, string? calismaAlani)
    {
        if (string.IsNullOrWhiteSpace(anahtar)) throw new ArgumentException("Anahtar boş olamaz.", nameof(anahtar));

        string json = JsonSerializer.Serialize(new KimlikKaydi { Anahtar = anahtar.Trim(), CalismaAlani = BosIseNull(calismaAlani) });
        byte[] acik = Encoding.UTF8.GetBytes(json);
        try
        {
            byte[] sifreli = ProtectedData.Protect(acik, EkEntropi, DataProtectionScope.CurrentUser);
            Directory.CreateDirectory(Path.GetDirectoryName(_dosyaYolu)!);
            File.WriteAllBytes(_dosyaYolu, sifreli);
        }
        catch (Exception ex) when (ex is CryptographicException or IOException or UnauthorizedAccessException)
        {
            throw new SohbetHatasi("API anahtarı kaydedilemedi.", ex.Message, ex);
        }
        finally
        {
            Array.Clear(acik, 0, acik.Length); // açık metin bellekte gereğinden uzun kalmasın
        }
    }

    public void Sil()
    {
        try
        {
            if (File.Exists(_dosyaYolu)) File.Delete(_dosyaYolu);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new SohbetHatasi("Kayıtlı API anahtarı silinemedi.", ex.Message, ex);
        }
    }

    private ApiKimlikBilgisi? DosyadanOku()
    {
        if (!File.Exists(_dosyaYolu)) return null;

        byte[]? acik = null;
        try
        {
            acik = ProtectedData.Unprotect(File.ReadAllBytes(_dosyaYolu), EkEntropi, DataProtectionScope.CurrentUser);
            KimlikKaydi? kayit = JsonSerializer.Deserialize<KimlikKaydi>(Encoding.UTF8.GetString(acik));
            if (kayit is null || string.IsNullOrWhiteSpace(kayit.Anahtar)) return null;
            return new ApiKimlikBilgisi(kayit.Anahtar, BosIseNull(kayit.CalismaAlani), AnahtarKaynagi.Ayarlar);
        }
        catch (Exception ex) when (ex is CryptographicException or JsonException or IOException or UnauthorizedAccessException)
        {
            // Başka bir kullanıcıya ya da bilgisayara ait veya bozuk dosya: anahtar kayıtlı değilmiş gibi davranılır.
            return null;
        }
        finally
        {
            if (acik is not null) Array.Clear(acik, 0, acik.Length);
        }
    }

    private static string? BosIseNull(string? metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();

    private sealed class KimlikKaydi
    {
        public string Anahtar { get; set; } = "";

        public string? CalismaAlani { get; set; }
    }
}
