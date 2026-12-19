using System.Text;

namespace YMH219_Chatbot.Servisler.Anthropic;

/// <summary>Akıştan okunan tek bir olay: adı (event) ve verisi (data).</summary>
internal sealed record SunucuOlayi(string Ad, string Veri);

/// <summary>
/// "text/event-stream" (Server-Sent Events) biçimindeki yanıtı satır satır okuyup olaylara ayırır.
/// Her olay "event: ad" ve "data: json" satırlarından oluşur ve boş bir satırla biter:
/// <code>
/// event: content_block_delta
/// data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Merhaba"}}
/// </code>
/// </summary>
internal sealed class SunucuOlayiOkuyucu : IDisposable
{
    private readonly StreamReader _okuyucu;

    public SunucuOlayiOkuyucu(Stream akis)
    {
        _okuyucu = new StreamReader(akis, new UTF8Encoding(false));
    }

    /// <summary>Bir sonraki olayı okur; akış bittiyse null döndürür.</summary>
    public async Task<SunucuOlayi?> SonrakiAsync(CancellationToken iptal)
    {
        string? ad = null;
        StringBuilder veri = new();
        while (true)
        {
            string? satir = await _okuyucu.ReadLineAsync(iptal).ConfigureAwait(false);
            if (satir is null)
                return veri.Length > 0 ? new SunucuOlayi(ad ?? "message", veri.ToString()) : null;

            if (satir.Length == 0)
            {
                if (veri.Length > 0) return new SunucuOlayi(ad ?? "message", veri.ToString());
                ad = null; // verisiz olay yok sayılır
                continue;
            }
            if (satir.StartsWith(":")) continue; // yorum satırı

            int ikiNokta = satir.IndexOf(':');
            string alan = ikiNokta < 0 ? satir : satir.Substring(0, ikiNokta);
            string deger = ikiNokta < 0 ? "" : satir.Substring(ikiNokta + 1);
            if (deger.StartsWith(" ")) deger = deger.Substring(1);

            if (alan == "event") ad = deger;
            else if (alan == "data") veri.Append(veri.Length > 0 ? "\n" : "").Append(deger);
            // "id" ve "retry" alanları bu uygulamada kullanılmaz.
        }
    }

    public void Dispose() => _okuyucu.Dispose();
}
