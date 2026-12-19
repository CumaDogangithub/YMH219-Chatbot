namespace YMH219_Chatbot.Modeller;

/// <summary>Bir istekte harcanan token sayıları. API ücretlendirmesi token başınadır.</summary>
public readonly record struct TokenKullanimi(int Girdi, int Cikti)
{
    public int Toplam => Girdi + Cikti;

    /// <summary>İki kullanımı toplar (sohbetin toplam kullanımı için).</summary>
    public static TokenKullanimi operator +(TokenKullanimi a, TokenKullanimi b) => new(a.Girdi + b.Girdi, a.Cikti + b.Cikti);
}
