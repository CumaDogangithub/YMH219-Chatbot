using System.Globalization;

namespace YMH219_Chatbot.Ortak;

/// <summary>Sayı, süre ve tarihlerin Türkçe biçimlendirilmesi (ondalık virgül, binlik nokta).</summary>
public static class TurkceBicim
{
    public static readonly CultureInfo Kultur = CultureInfo.GetCultureInfo("tr-TR");

    public static string Saat(DateTime zaman) => zaman.ToString("HH:mm", Kultur);

    public static string TarihSaat(DateTime zaman) => zaman.ToString("d MMMM yyyy HH:mm", Kultur);

    public static string Sayi(long sayi) => sayi.ToString("N0", Kultur);

    public static string Sure(TimeSpan sure) => sure.TotalSeconds < 60
        ? sure.TotalSeconds.ToString("0.0", Kultur) + " sn"
        : $"{(int)sure.TotalMinutes} dk {sure.Seconds} sn";

    /// <summary>Metni tek satıra indirip gerekirse kısaltır (başlık ve durum çubuğu için).</summary>
    public static string Kisalt(string metin, int enFazla)
    {
        string tekSatir = string.Join(" ", metin.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries));
        return tekSatir.Length <= enFazla ? tekSatir : tekSatir.Substring(0, enFazla - 1).TrimEnd() + "…";
    }
}
