namespace YMH219_Chatbot.Modeller;

/// <summary>Seçilebilecek bir Claude modeli: API'deki kimliği ve görünen adı.</summary>
public sealed record ModelBilgisi(string Kimlik, string GorunenAd)
{
    /// <summary>Hız ile yetenek arasında dengeli olan varsayılan model.</summary>
    public const string VarsayilanKimlik = "claude-sonnet-5-5";

    /// <summary>
    /// Model listesi API'den (GET /v1/models) alınamazsa kullanılan hazır liste. Uygulama açılışta
    /// anahtarın erişebildiği güncel listeyi API'den çeker; bu liste yalnızca yedektir.
    /// </summary>
    public static IReadOnlyList<ModelBilgisi> YedekListe { get; } = new[]
    {
        new ModelBilgisi("claude-sonnet-5-5", "Claude Sonnet 5.5"),
        new ModelBilgisi("claude-haiku-5-5", "Claude Haiku 5.5"),
        new ModelBilgisi("claude-opus-5-5", "Claude Opus 5.5"),
        new ModelBilgisi("claude-fable-5-2", "Claude Fable 5.2"),
    };

    // Açılır listelerde görünen metin.
    public override string ToString() => GorunenAd == Kimlik ? Kimlik : $"{GorunenAd} ({Kimlik})";
}
