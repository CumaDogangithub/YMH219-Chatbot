namespace YMH219_Chatbot.Bicimlendirme;

/// <summary>Satır içi metin parçasının biçimi.</summary>
public enum SatirIciBicim
{
    Duz,
    Kalin,
    Italik,
    Kod,
    Baglanti,
}

/// <summary>Bir satırın aynı biçimdeki parçası (ör. **kalın** ya da `kod`).</summary>
public sealed record SatirIciParca(string Metin, SatirIciBicim Bicim);

/// <summary>Yanıt metninin blok düzeyindeki öğelerinin ortak tabanı. Arayüz her blok türünü ayrı çizer.</summary>
public abstract record MetinBlogu;

public sealed record Paragraf(IReadOnlyList<SatirIciParca> Parcalar) : MetinBlogu;

public sealed record Baslik(int Duzey, IReadOnlyList<SatirIciParca> Parcalar) : MetinBlogu;

/// <summary>Madde işaretli ya da numaralı liste öğesi. <see cref="Girinti"/> iç içe listelerde artar.</summary>
public sealed record MaddeOgesi(int Girinti, string Isaret, IReadOnlyList<SatirIciParca> Parcalar) : MetinBlogu;

public sealed record KodBlogu(string Dil, string Kod) : MetinBlogu;

public sealed record Alinti(IReadOnlyList<SatirIciParca> Parcalar) : MetinBlogu;

/// <summary>Tablo; ilk satır başlıktır.</summary>
public sealed record Tablo(IReadOnlyList<IReadOnlyList<string>> Satirlar) : MetinBlogu;

public sealed record Ayirici() : MetinBlogu;
