namespace YMH219_Chatbot.Modeller;

/// <summary>API anahtarının nereden okunduğu.</summary>
public enum AnahtarKaynagi
{
    /// <summary>Ayarlar penceresinden girildi ve şifreli olarak kaydedildi.</summary>
    Ayarlar,

    /// <summary>ANTHROPIC_API_KEY ortam değişkeninden okundu.</summary>
    OrtamDegiskeni,
}

/// <summary>
/// Claude API'ye erişim bilgileri: API anahtarı ve yalnızca kuruluş kapsamlı anahtarlarda gereken
/// çalışma alanı kimliği.
/// </summary>
public sealed record ApiKimlikBilgisi(string Anahtar, string? CalismaAlani, AnahtarKaynagi Kaynak)
{
    /// <summary>Ekranda gösterilebilecek kısaltılmış biçim (ör. sk-ant-…QAA).</summary>
    public string Maskeli => Anahtar.Length <= 14
        ? new string('•', Anahtar.Length)
        : Anahtar.Substring(0, 7) + "…" + Anahtar.Substring(Anahtar.Length - 4);

    // record'ların derleyicinin ürettiği ToString yöntemi bütün özellikleri yazar. Anahtar bir hata
    // iletisine ya da günlüğe düşmesin diye burada maskeli biçim kullanılır.
    public override string ToString() =>
        $"ApiKimlikBilgisi {{ Anahtar = {Maskeli}, CalismaAlani = {CalismaAlani}, Kaynak = {Kaynak} }}";
}
