using System.Text.RegularExpressions;

namespace YMH219_Chatbot.Bicimlendirme;

/// <summary>
/// Claude'un yanıtlarında kullandığı Markdown biçimini (başlık, liste, kod bloğu, tablo, **kalın**, `kod`)
/// bloklara ayırır. Tam bir Markdown uygulaması değildir; sohbet yanıtlarında sık görülen öğeleri kapsar.
/// </summary>
public static class MarkdownCozumleyici
{
    private static readonly Regex BaslikDeseni = new(@"^(#{1,6})\s+(.+?)\s*#*\s*$");
    private static readonly Regex MaddeDeseni = new(@"^(\s*)[-*+•]\s+(.*)$");
    private static readonly Regex NumaraliDeseni = new(@"^(\s*)(\d{1,3})[.)]\s+(.*)$");
    private static readonly Regex AyiriciDeseni = new(@"^\s{0,3}([-*_])(\s*\1){2,}\s*$");
    private static readonly Regex TabloAyiriciDeseni = new(@"^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$");
    private static readonly Regex SatirIciDeseni = new(
        @"(`+)(.+?)\1" +                                     // `kod`
        @"|\*\*(.+?)\*\*" +                                  // **kalın**
        @"|(?<![\w*])\*(?![\s*])(.+?)(?<![\s*])\*(?![\w*])" + // *italik*
        @"|\[([^\]\n]+)\]\(([^)\s]+)\)");                    // [bağlantı](adres)

    public static IReadOnlyList<MetinBlogu> Cozumle(string metin)
    {
        List<MetinBlogu> bloklar = new();
        List<string> paragraf = new();
        string[] satirlar = metin.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        void ParagrafiBitir()
        {
            if (paragraf.Count == 0) return;
            bloklar.Add(new Paragraf(SatirIci(string.Join("\n", paragraf))));
            paragraf.Clear();
        }

        int i = 0;
        while (i < satirlar.Length)
        {
            string satir = satirlar[i];
            string kirpik = satir.Trim();

            if (kirpik.StartsWith("```") || kirpik.StartsWith("~~~"))
            {
                ParagrafiBitir();
                string cit = kirpik.Substring(0, 3);
                string dil = kirpik.Substring(3).Trim();
                int girinti = satir.Length - satir.TrimStart().Length;
                List<string> kod = new();
                for (i++; i < satirlar.Length && !satirlar[i].Trim().StartsWith(cit); i++)
                    kod.Add(GirintiyiAzalt(satirlar[i], girinti));
                i++; // kapanış çiti (kod bloğu kapatılmadan biterse metnin sonuna kadar kod sayılır)
                bloklar.Add(new KodBlogu(dil, string.Join("\n", kod)));
                continue;
            }

            Match m;
            if (kirpik.Length == 0)
            {
                ParagrafiBitir();
            }
            else if ((m = BaslikDeseni.Match(kirpik)).Success)
            {
                ParagrafiBitir();
                bloklar.Add(new Baslik(m.Groups[1].Length, SatirIci(m.Groups[2].Value)));
            }
            else if (AyiriciDeseni.IsMatch(satir))
            {
                ParagrafiBitir();
                bloklar.Add(new Ayirici());
            }
            else if ((m = MaddeDeseni.Match(satir)).Success)
            {
                ParagrafiBitir();
                bloklar.Add(new MaddeOgesi(Girinti(m.Groups[1].Value), "•", SatirIci(m.Groups[2].Value.Trim())));
            }
            else if ((m = NumaraliDeseni.Match(satir)).Success)
            {
                ParagrafiBitir();
                bloklar.Add(new MaddeOgesi(Girinti(m.Groups[1].Value), m.Groups[2].Value + ".", SatirIci(m.Groups[3].Value.Trim())));
            }
            else if (kirpik.StartsWith(">"))
            {
                ParagrafiBitir();
                List<string> alinti = new();
                for (; i < satirlar.Length && satirlar[i].Trim().StartsWith(">"); i++)
                    alinti.Add(satirlar[i].Trim().Substring(1).Trim());
                bloklar.Add(new Alinti(SatirIci(string.Join("\n", alinti))));
                continue;
            }
            else if (kirpik.StartsWith("|") && i + 1 < satirlar.Length && TabloAyiriciDeseni.IsMatch(satirlar[i + 1]))
            {
                ParagrafiBitir();
                List<IReadOnlyList<string>> tablo = new() { Hucreler(kirpik) };
                for (i += 2; i < satirlar.Length && satirlar[i].Trim().StartsWith("|"); i++)
                    tablo.Add(Hucreler(satirlar[i].Trim()));
                bloklar.Add(new Tablo(tablo));
                continue;
            }
            else
            {
                paragraf.Add(kirpik);
            }
            i++;
        }

        ParagrafiBitir();
        return bloklar;
    }

    /// <summary>Bir satırı **kalın**, *italik*, `kod` ve [bağlantı](adres) parçalarına ayırır.</summary>
    public static IReadOnlyList<SatirIciParca> SatirIci(string metin)
    {
        List<SatirIciParca> parcalar = new();
        int konum = 0;
        foreach (Match m in SatirIciDeseni.Matches(metin))
        {
            if (m.Index > konum) parcalar.Add(new SatirIciParca(metin.Substring(konum, m.Index - konum), SatirIciBicim.Duz));

            if (m.Groups[2].Success) parcalar.Add(new SatirIciParca(m.Groups[2].Value.Trim(), SatirIciBicim.Kod));
            else if (m.Groups[3].Success) parcalar.Add(new SatirIciParca(m.Groups[3].Value, SatirIciBicim.Kalin));
            else if (m.Groups[4].Success) parcalar.Add(new SatirIciParca(m.Groups[4].Value, SatirIciBicim.Italik));
            else
            {
                parcalar.Add(new SatirIciParca(m.Groups[5].Value, SatirIciBicim.Baglanti));
                parcalar.Add(new SatirIciParca(" (" + m.Groups[6].Value + ")", SatirIciBicim.Duz));
            }
            konum = m.Index + m.Length;
        }
        if (konum < metin.Length) parcalar.Add(new SatirIciParca(metin.Substring(konum), SatirIciBicim.Duz));
        return parcalar;
    }

    private static int Girinti(string bosluk) => Math.Min(bosluk.Replace("\t", "    ").Length / 2, 3);

    private static string GirintiyiAzalt(string satir, int girinti)
    {
        int bosluk = 0;
        while (bosluk < girinti && bosluk < satir.Length && satir[bosluk] == ' ') bosluk++;
        return satir.Substring(bosluk);
    }

    private static IReadOnlyList<string> Hucreler(string satir)
    {
        string ic = satir.Trim();
        if (ic.StartsWith("|")) ic = ic.Substring(1);
        if (ic.EndsWith("|")) ic = ic.Substring(0, ic.Length - 1);
        // Hücrelerdeki biçim işaretleri tabloda gösterilmez; yalnızca metinleri alınır.
        return ic.Split('|').Select(h => string.Concat(SatirIci(h.Trim()).Select(p => p.Metin))).ToList();
    }
}
