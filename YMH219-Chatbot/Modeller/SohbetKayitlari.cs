namespace YMH219_Chatbot.Modeller;

/// <summary>Dil modeline gönderilecek isteğin servisten bağımsız tarifi.</summary>
public sealed record SohbetIstegi(
    string Model,
    string? SistemTalimati,
    IReadOnlyList<SohbetMesaji> Mesajlar,
    int MaksimumToken);

/// <summary>Tamamlanan bir yanıtın sonucu.</summary>
public sealed record SohbetYaniti(
    SohbetMesaji Mesaj,
    string Model,
    TokenKullanimi Kullanim,
    string DurmaNedeni,
    TimeSpan Sure,
    int BaglamMesajSayisi)
{
    /// <summary>Yanıt, en fazla yanıt uzunluğuna (max_tokens) ulaştığı için kesildi.</summary>
    public bool UzunlukSinirinaUlasti => DurmaNedeni == "max_tokens";
}

/// <summary>Dosyaya kaydedilen ya da dosyadan okunan sohbet: geçmiş ve o sohbette kullanılan rol ile model.</summary>
public sealed record KonusmaKaydi(
    DateTime Olusturulma,
    string Model,
    string RolAdi,
    string SistemTalimati,
    IReadOnlyList<SohbetMesaji> Mesajlar,
    TokenKullanimi ToplamKullanim);
