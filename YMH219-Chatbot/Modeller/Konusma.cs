using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Modeller;

/// <summary>
/// Bir sohbetin mesaj geçmişi. Claude API önceki istekleri hatırlamaz (durumsuzdur); botun bağlamı
/// koruyabilmesi için geçmiş burada bir koleksiyonda tutulur ve her istekte yeniden gönderilir.
/// </summary>
public sealed class Konusma
{
    private readonly List<SohbetMesaji> _mesajlar = new();
    private int _surum;         // her değişiklikte artar
    private int _kayitliSurum;  // son kaydedildiği andaki sürüm

    public Konusma() : this(DateTime.Now)
    {
    }

    public Konusma(DateTime olusturulma)
    {
        Olusturulma = olusturulma;
    }

    /// <summary>Geçmiş dışarıya salt okunur verilir; değişiklik yalnızca bu sınıfın yöntemleriyle yapılır.</summary>
    public IReadOnlyList<SohbetMesaji> Mesajlar => _mesajlar;

    public int MesajSayisi => _mesajlar.Count;

    public bool BosMu => _mesajlar.Count == 0;

    public DateTime Olusturulma { get; }

    public TokenKullanimi ToplamKullanim { get; private set; }

    /// <summary>Sohbetin en son kaydedildiği ya da açıldığı dosya; hiç kaydedilmediyse null.</summary>
    public string? DosyaYolu { get; private set; }

    /// <summary>Son kayıttan (ya da oluşturulmadan) bu yana geçmiş değişti mi?</summary>
    public bool KaydedilmemisDegisiklikVar => _surum != _kayitliSurum;

    /// <summary>İlk kullanıcı mesajından türetilen kısa başlık.</summary>
    public string Baslik
    {
        get
        {
            SohbetMesaji? ilk = _mesajlar.FirstOrDefault(m => m.Rol == MesajRolu.Kullanici);
            return ilk is null ? "Yeni sohbet" : TurkceBicim.Kisalt(ilk.Metin, 48);
        }
    }

    public SohbetMesaji Ekle(MesajRolu rol, string metin) => Ekle(rol, metin, DateTime.Now);

    public SohbetMesaji Ekle(MesajRolu rol, string metin, DateTime zaman)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new ArgumentException("Boş mesaj geçmişe eklenemez.", nameof(metin));

        SohbetMesaji mesaj = new(rol, metin, zaman);
        _mesajlar.Add(mesaj);
        _surum++;
        return mesaj;
    }

    /// <summary>
    /// Başarısız bir isteği geri alır: yalnızca en son eklenen mesaj kaldırılabilir. Böylece geçmiş,
    /// istek hiç gönderilmemiş gibi eski hâline döner.
    /// </summary>
    public bool SonMesajiGeriAl(SohbetMesaji beklenen)
    {
        int son = _mesajlar.Count - 1;
        if (son < 0 || !ReferenceEquals(_mesajlar[son], beklenen)) return false;
        _mesajlar.RemoveAt(son);
        _surum--;
        return true;
    }

    /// <summary>
    /// Claude'a gönderilecek mesajlar (bağlam penceresi). <paramref name="enFazlaMesaj"/> 0 ise geçmişin
    /// tamamı, değilse son N mesaj gönderilir. Gönderilen ilk mesaj her zaman kullanıcıya ait olmalıdır.
    /// </summary>
    public IReadOnlyList<SohbetMesaji> BaglamPenceresi(int enFazlaMesaj)
    {
        int baslangic = enFazlaMesaj > 0 && _mesajlar.Count > enFazlaMesaj ? _mesajlar.Count - enFazlaMesaj : 0;
        while (baslangic < _mesajlar.Count - 1 && _mesajlar[baslangic].Rol != MesajRolu.Kullanici) baslangic++;
        return _mesajlar.GetRange(baslangic, _mesajlar.Count - baslangic);
    }

    public void KullanimEkle(TokenKullanimi kullanim) => ToplamKullanim += kullanim;

    public void KaydedildiOlarakIsaretle(string dosyaYolu)
    {
        DosyaYolu = dosyaYolu;
        _kayitliSurum = _surum;
    }

    /// <summary>Dosyadan okunan bir kayıttan konuşmayı yeniden kurar.</summary>
    public static Konusma KayittanOlustur(KonusmaKaydi kayit, string dosyaYolu)
    {
        Konusma konusma = new(kayit.Olusturulma);
        foreach (SohbetMesaji mesaj in kayit.Mesajlar) konusma.Ekle(mesaj.Rol, mesaj.Metin, mesaj.Zaman);
        konusma.ToplamKullanim = kayit.ToplamKullanim;
        konusma.KaydedildiOlarakIsaretle(dosyaYolu);
        return konusma;
    }
}
