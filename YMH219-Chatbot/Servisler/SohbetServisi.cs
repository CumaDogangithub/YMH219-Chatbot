using System.Diagnostics;
using System.Text;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Servisler;

/// <summary>
/// Sohbet mantığının tamamı (föydeki "ChatServisi"): konuşma geçmişini tutar, her istekte bağlamı hazırlar,
/// yanıtı akış hâlinde alır ve başarılı yanıtı geçmişe ekler; hata olursa geçmişi eski hâline döndürür.
/// Arayüzden bağımsızdır, yalnızca <see cref="ISohbetIstemcisi"/> ve <see cref="ISohbetDeposu"/> arayüzlerini kullanır.
/// </summary>
/// <remarks>
/// Yöntemler arayüz iş parçacığından çağrılır. await ifadelerinde ConfigureAwait(false) kullanılmadığı için
/// her await'ten sonra aynı iş parçacığına dönülür; geçmiş hep tek iş parçacığından değiştirilmiş olur.
/// </remarks>
public sealed class SohbetServisi
{
    private readonly ISohbetIstemcisi _istemci;
    private readonly ISohbetDeposu _depo;
    private SohbetAyarlari _ayarlar;

    public SohbetServisi(ISohbetIstemcisi istemci, ISohbetDeposu depo, SohbetAyarlari ayarlar)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        _depo = depo ?? throw new ArgumentNullException(nameof(depo));
        _ayarlar = (ayarlar ?? throw new ArgumentNullException(nameof(ayarlar))).Kopya();
        _ayarlar.Duzelt();
        Konusma = new Konusma();
    }

    /// <summary>Geçmiş, model, rol ya da ayarlar değiştiğinde tetiklenir; arayüz bilgilerini tazeler.</summary>
    public event EventHandler? Degisti;

    public Konusma Konusma { get; private set; }

    /// <summary>Ayarların kopyası. Değiştirmek için <see cref="AyarlariUygula"/> kullanılır.</summary>
    public SohbetAyarlari Ayarlar => _ayarlar.Kopya();

    public string Model => _ayarlar.Model;

    public string RolAdi => _ayarlar.RolAdi;

    public string SistemTalimati => _ayarlar.SistemTalimati;

    public bool YanitBekleniyor { get; private set; }

    /// <summary>Son istekte Claude'a gönderilen mesaj sayısı (bağlamın büyüklüğü).</summary>
    public int SonBaglamMesajSayisi { get; private set; }

    public void AyarlariUygula(SohbetAyarlari yeni)
    {
        SohbetAyarlari kopya = yeni.Kopya();
        kopya.Duzelt();
        _ayarlar = kopya;
        DegistiBildir();
    }

    public void ModelSec(string model)
    {
        if (string.IsNullOrWhiteSpace(model)) throw new ArgumentException("Model adı boş olamaz.", nameof(model));
        _ayarlar.Model = model.Trim();
        DegistiBildir();
    }

    /// <summary>Rolü değiştirir. Yeni talimat sonraki isteklerden itibaren geçerlidir; geçmiş korunur.</summary>
    public void RolSec(string rolAdi, string sistemTalimati)
    {
        _ayarlar.RolAdi = string.IsNullOrWhiteSpace(rolAdi) ? RolSablonu.OzelAd : rolAdi.Trim();
        _ayarlar.SistemTalimati = sistemTalimati?.Trim() ?? "";
        DegistiBildir();
    }

    /// <summary>
    /// Mesajı gönderir ve yanıtı bekler; gelen her parça <paramref name="ilerleme"/> ile bildirilir.
    /// Başarılı yanıt geçmişe eklenir. Hata olursa kullanıcının mesajı geçmişten geri alınır ve hata yeniden
    /// fırlatılır. Kullanıcı yanıtı durdurursa o ana kadar gelen kısım geçmişte kalır.
    /// </summary>
    public async Task<SohbetYaniti> GonderAsync(string metin, IProgress<YanitOlayi>? ilerleme = null, CancellationToken iptal = default)
    {
        metin = (metin ?? "").Trim();
        if (metin.Length == 0) throw new ArgumentException("Boş mesaj gönderilemez.", nameof(metin));
        if (YanitBekleniyor) throw new InvalidOperationException("Önceki yanıt henüz tamamlanmadı.");

        YanitBekleniyor = true;
        Konusma konusma = Konusma;
        SohbetMesaji kullaniciMesaji = konusma.Ekle(MesajRolu.Kullanici, metin);
        StringBuilder yanitMetni = new();
        Stopwatch kronometre = Stopwatch.StartNew();
        string model = _ayarlar.Model;
        string durmaNedeni = "";
        TokenKullanimi kullanim = default;
        bool tamamlandi = false;
        try
        {
            // Bağlam: geçmişteki mesajlar + yeni mesaj. Claude önceki konuşmayı yalnızca bu sayede "hatırlar".
            IReadOnlyList<SohbetMesaji> baglam = konusma.BaglamPenceresi(_ayarlar.BaglamMesajSiniri);
            SonBaglamMesajSayisi = baglam.Count;
            DegistiBildir();
            SohbetIstegi istek = new(model, BosIseNull(_ayarlar.SistemTalimati), baglam, _ayarlar.MaksimumToken);

            await foreach (YanitOlayi olay in _istemci.YanitAkisiAsync(istek, iptal))
            {
                switch (olay)
                {
                    case YanitBasladi basladi when basladi.Model.Length > 0:
                        model = basladi.Model;
                        break;
                    case MetinParcasi parca:
                        yanitMetni.Append(parca.Metin);
                        break;
                    case YanitBitti bitti:
                        durmaNedeni = bitti.DurmaNedeni;
                        kullanim = bitti.Kullanim;
                        tamamlandi = true;
                        break;
                }
                ilerleme?.Report(olay);
            }

            if (!tamamlandi) throw new YanitKesildiHatasi();
            string tamMetin = yanitMetni.ToString().Trim();
            if (tamMetin.Length == 0) throw new SohbetHatasi(BosYanitAciklamasi(durmaNedeni), "stop_reason: " + durmaNedeni);

            SohbetMesaji asistanMesaji = konusma.Ekle(MesajRolu.Asistan, tamMetin);
            konusma.KullanimEkle(kullanim);
            return new SohbetYaniti(asistanMesaji, model, kullanim, durmaNedeni, kronometre.Elapsed, SonBaglamMesajSayisi);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            // Kullanıcı durdurdu: gelen kısım varsa geçmişte kalır, yoksa mesaj hiç gönderilmemiş sayılır.
            string kismi = yanitMetni.ToString().Trim();
            if (kismi.Length > 0) konusma.Ekle(MesajRolu.Asistan, kismi);
            else konusma.SonMesajiGeriAl(kullaniciMesaji);
            throw;
        }
        catch
        {
            // Hata: geçmiş istekten önceki hâline döner; böylece bir sonraki istekte tutarsız bağlam gönderilmez.
            konusma.SonMesajiGeriAl(kullaniciMesaji);
            throw;
        }
        finally
        {
            YanitBekleniyor = false;
            DegistiBildir();
        }
    }

    /// <summary>Geçmişi temizler: yeni ve boş bir sohbet başlar, Claude önceki mesajları artık görmez.</summary>
    public void GecmisiTemizle()
    {
        BeklemiyorOlmali();
        Konusma = new Konusma();
        SonBaglamMesajSayisi = 0;
        DegistiBildir();
    }

    public void Kaydet(string dosyaYolu)
    {
        BeklemiyorOlmali();
        KonusmaKaydi kayit = new(Konusma.Olusturulma, _ayarlar.Model, _ayarlar.RolAdi, _ayarlar.SistemTalimati,
                                 Konusma.Mesajlar.ToList(), Konusma.ToplamKullanim);
        _depo.Kaydet(kayit, dosyaYolu);
        Konusma.KaydedildiOlarakIsaretle(dosyaYolu);
        DegistiBildir();
    }

    /// <summary>Kayıtlı bir sohbeti açar. Sohbetin rolü ve modeli de geri yüklenir; böylece bağlam aynı kalır.</summary>
    public void Ac(string dosyaYolu)
    {
        BeklemiyorOlmali();
        KonusmaKaydi kayit = _depo.Yukle(dosyaYolu);
        Konusma = Konusma.KayittanOlustur(kayit, dosyaYolu);
        _ayarlar.RolAdi = string.IsNullOrWhiteSpace(kayit.RolAdi) ? RolSablonu.OzelAd : kayit.RolAdi;
        _ayarlar.SistemTalimati = kayit.SistemTalimati;
        if (!string.IsNullOrWhiteSpace(kayit.Model)) _ayarlar.Model = kayit.Model;
        SonBaglamMesajSayisi = 0;
        DegistiBildir();
    }

    private void BeklemiyorOlmali()
    {
        if (YanitBekleniyor) throw new InvalidOperationException("Yanıt beklenirken bu işlem yapılamaz.");
    }

    private void DegistiBildir() => Degisti?.Invoke(this, EventArgs.Empty);

    private static string? BosIseNull(string metin) => string.IsNullOrWhiteSpace(metin) ? null : metin;

    private static string BosYanitAciklamasi(string durmaNedeni) => durmaNedeni switch
    {
        "max_tokens" => "Claude yanıt yazmaya başlamadan en fazla yanıt uzunluğuna ulaşıldı (modelin düşünmesi de bu sınıra "
                      + "dahildir). Ayarlar'dan sınırı artırıp yeniden deneyin.",
        "refusal" => "Claude bu isteği yanıtlamayı reddetti. Sorunuzu farklı biçimde sormayı deneyin.",
        _ => "Claude boş bir yanıt döndürdü. Mesajınızı yeniden göndermeyi deneyin.",
    };
}
