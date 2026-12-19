using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Servisler;

/// <summary>Sohbetleri okunabilir JSON dosyaları olarak kaydeder ve yeniden açar (System.Text.Json).</summary>
public sealed class JsonSohbetDeposu : ISohbetDeposu
{
    public const int DosyaSurumu = 1;

    private static readonly JsonSerializerOptions Secenekler = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }, // roller dosyada "Kullanici"/"Asistan" olarak yazılır
    };

    public void Kaydet(KonusmaKaydi kayit, string dosyaYolu)
    {
        SohbetDosyasi dosya = new()
        {
            Surum = DosyaSurumu,
            Olusturulma = kayit.Olusturulma,
            Kaydedilme = DateTime.Now,
            Model = kayit.Model,
            RolAdi = kayit.RolAdi,
            SistemTalimati = kayit.SistemTalimati,
            GirdiToken = kayit.ToplamKullanim.Girdi,
            CiktiToken = kayit.ToplamKullanim.Cikti,
            Mesajlar = kayit.Mesajlar.Select(m => (MesajKaydi?)new MesajKaydi { Rol = m.Rol, Metin = m.Metin, Zaman = m.Zaman }).ToList(),
        };

        string gecici = dosyaYolu + ".tmp";
        try
        {
            string? klasor = Path.GetDirectoryName(Path.GetFullPath(dosyaYolu));
            if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);

            // Önce geçici dosyaya yazılır; yazma yarıda kalırsa eski kayıt bozulmaz.
            File.WriteAllText(gecici, JsonSerializer.Serialize(dosya, Secenekler), new UTF8Encoding(false));
            if (File.Exists(dosyaYolu)) File.Replace(gecici, dosyaYolu, null);
            else File.Move(gecici, dosyaYolu);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            try { File.Delete(gecici); } catch (IOException) { } catch (UnauthorizedAccessException) { }
            throw new SohbetDosyasiHatasi("Sohbet kaydedilemedi: " + ex.Message, dosyaYolu, ex);
        }
    }

    public KonusmaKaydi Yukle(string dosyaYolu)
    {
        SohbetDosyasi? dosya;
        try
        {
            dosya = JsonSerializer.Deserialize<SohbetDosyasi>(File.ReadAllText(dosyaYolu, Encoding.UTF8), Secenekler);
        }
        catch (JsonException ex)
        {
            throw new SohbetDosyasiHatasi("Dosya geçerli bir sohbet dosyası değil (JSON çözümlenemedi).", dosyaYolu, ex);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or NotSupportedException or ArgumentException)
        {
            throw new SohbetDosyasiHatasi("Dosya okunamadı: " + ex.Message, dosyaYolu, ex);
        }

        if (dosya?.Mesajlar is null)
            throw new SohbetDosyasiHatasi("Dosyada sohbet geçmişi bulunamadı.", dosyaYolu);
        if (dosya.Surum < 1 || dosya.Surum > DosyaSurumu)
            throw new SohbetDosyasiHatasi($"Dosya sürümü ({dosya.Surum}) bu uygulamayla açılamıyor.", dosyaYolu);

        List<SohbetMesaji> mesajlar = new();
        foreach (MesajKaydi? m in dosya.Mesajlar)
        {
            if (m is null || string.IsNullOrWhiteSpace(m.Metin) || !Enum.IsDefined(typeof(MesajRolu), m.Rol))
                throw new SohbetDosyasiHatasi($"Dosyadaki {mesajlar.Count + 1}. mesaj geçersiz.", dosyaYolu);
            mesajlar.Add(new SohbetMesaji(m.Rol, m.Metin, m.Zaman));
        }

        return new KonusmaKaydi(dosya.Olusturulma, dosya.Model ?? "", dosya.RolAdi ?? RolSablonu.OzelAd,
                                dosya.SistemTalimati ?? "", mesajlar, new TokenKullanimi(dosya.GirdiToken, dosya.CiktiToken));
    }

    // Dosyanın JSON yapısı. Program kendi içinde KonusmaKaydi'nı kullanır; dosya biçimi buradan bağımsız değişebilir.
    internal sealed class SohbetDosyasi
    {
        public string Uygulama { get; set; } = "YMH219-Chatbot";
        public int Surum { get; set; }
        public DateTime Olusturulma { get; set; }
        public DateTime Kaydedilme { get; set; }
        public string? Model { get; set; }
        public string? RolAdi { get; set; }
        public string? SistemTalimati { get; set; }
        public int GirdiToken { get; set; }
        public int CiktiToken { get; set; }
        public List<MesajKaydi?>? Mesajlar { get; set; }
    }

    internal sealed class MesajKaydi
    {
        public MesajRolu Rol { get; set; }
        public string Metin { get; set; } = "";
        public DateTime Zaman { get; set; }
    }
}
