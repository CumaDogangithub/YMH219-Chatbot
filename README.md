# YMH219-Chatbot — Claude ile Sohbet Botu

Windows Forms ile yazılmış bir sohbet botu. Kullanıcının mesajlarını Anthropic'in **Claude** modellerine
**Claude Messages API** üzerinden gönderir; yanıtı geldikçe parça parça (akış hâlinde) gösterir. Konuşma
geçmişini tuttuğu için bot önceki mesajları "hatırlar". Sohbet mantığı arayüzden ayrı bir servis sınıfında
(`SohbetServisi`, föydeki "ChatServisi") kapsüllenmiştir.

| | |
|---|---|
| Ders | YMH 219 Nesne Tabanlı Programlama – Ek Uygulama Ödevi (Chatbot with LLMs) |
| Model / servis | **Bulut API:** Anthropic Claude (Messages API). Varsayılan model `claude-sonnet-5-5`; araç çubuğundan değiştirilebilir. |
| Ortam | Visual Studio 2026 · C# · .NET 10 · Windows Forms |

## Kullanılan teknolojiler ve paketler

- **C# / .NET 10** (`net10.0-windows`), **Windows Forms**
- **HttpClient**: JSON gövdeli `POST /v1/messages` isteği, yanıtın Server-Sent Events (SSE) akışı olarak okunması, `GET /v1/models` ile model listesi
- **System.Text.Json**: istek gövdesinin hazırlanması, akış olaylarının ve hata yanıtlarının çözümlenmesi, ayar ve sohbet dosyaları
- **async/await**, `IAsyncEnumerable` + `yield return` (akış), `CancellationToken` (Durdur), `IProgress<T>`
- **ProtectedData (Windows DPAPI)**: API anahtarının şifrelenerek saklanması
- **NuGet paketi kullanılmadı.** Yukarıdakilerin hepsi .NET 10 ve Windows Masaüstü çerçevesiyle (Microsoft.WindowsDesktop.App) hazır gelir.
- API sürümü: `anthropic-version: 2026-10-21`

## API anahtarı ve yapılandırma

1. [Claude Console](https://platform.claude.com)'da **API Keys** sayfasından bir anahtar oluşturun (`sk-ant-…`).
2. Uygulamada **Ayarlar > Bağlantı ve Ayarlar… (F2)** penceresine anahtarı yapıştırın, **Bağlantıyı Sına** ile deneyin, **Tamam**'a basın.
   İsterseniz anahtarı `ANTHROPIC_API_KEY` ortam değişkeniyle de verebilirsiniz (pencereye girilen anahtar ondan önce gelir).
3. Anahtar kuruluş kapsamlıysa (her istekte çalışma alanı istenir) aynı pencereye çalışma alanı kimliğini (`wrkspc_…`) yazın.

**Güvenlik:** Anahtar kaynak koda ve proje klasörüne hiç yazılmaz. Windows veri koruma (DPAPI) ile yalnızca sizin
Windows hesabınızın çözebileceği biçimde şifrelenip `%LocalAppData%\YMH219-Chatbot\api-anahtari.dat` dosyasında
saklanır. Her istekte bu dosyadan okunup `Authorization` başlığıyla gönderilir. Bir anahtar dosyası yanlışlıkla proje
klasörüne konsa bile depoya girmesin diye `.gitignore` şu kalıpları dışarıda tutar: `.env`, `*.key`,
`api-anahtari*`, `secrets.json`. Ayarlar `%LocalAppData%\YMH219-Chatbot\ayarlar.json`, kaydedilen sohbetler
varsayılan olarak `Belgeler\YMH219-Chatbot` klasörüne yazılır.

> API kullanımı token başına ücretlendirilir. Harcanan token sayısı **Oturum** panelinde ve durum çubuğunda görünür.

## Kurulum ve çalıştırma

1. **Visual Studio 2026**'yı ".NET masaüstü geliştirme" iş yüküyle kurun (.NET 10'u hedefleyen projeler Visual Studio 2026 gerektirir).
2. Depoyu klonlayın:
   ```bash
   git clone https://github.com/CumaDogangithub/YMH219-Chatbot.git
   ```
3. `YMH219-Chatbot.sln` dosyasını açın ve **F5** ile çalıştırın. Ek paket olmadığı için ilk derleme internet gerektirmez.
   (Visual Studio olmadan: .NET 10 SDK kuruluysa `dotnet run --project YMH219-Chatbot`.)
4. İlk açılışta API anahtarını yukarıdaki gibi girin. Anahtar girilmeden mesaj gönderilmeye çalışılırsa uygulama ayar penceresini açmayı önerir.
5. Mesajınızı alttaki kutuya yazıp **Enter**'a basın.

## Uygulamanın temel özellikleri

**Föydeki asgari gereksinimler**

- Mesaj yazıp gönderme; Claude'un yanıtı geldikçe sohbet dökümünde görünür, yanıt bitince Markdown biçimiyle
  (başlık, liste, kod bloğu, tablo, kalın/kod) yeniden yazılır.
- **Konuşma geçmişi ve bağlam:** Claude API önceki istekleri hatırlamaz. Geçmiş `Konusma` sınıfında bir `List<SohbetMesaji>`
  içinde tutulur ve her istekte yeni mesajla birlikte gönderilir. Oturum panelindeki "Son istekte giden" satırı
  her istekte kaç mesajın gittiğini gösterir.
- Bulut API (Claude) kullanılır; seçim ve yapılandırma bu README'de anlatılmıştır.
- **Hata yönetimi:** Servise erişilemediğinde, anahtar geçersiz olduğunda ya da sunucu yoğun olduğunda anlaşılır
  Türkçe bir ileti gösterilir; uygulama çökmez (aşağıdaki tabloya bakın).
- Sohbet mantığı **`SohbetServisi`** sınıfındadır; form yalnızca ekranı günceller.

**İsteğe bağlı geliştirmeler (dördü de var)**

- **Sistem talimatı / rol:** 4 hazır rol (YMH 219 ders asistanı, Genel asistan, Kod inceleyici, İngilizce konuşma pratiği)
  ve kullanıcının kendi yazdığı özel talimat. Talimat her istekte `system` alanında gönderilir.
- **Sohbet geçmişini dosyaya kaydetme ve açma** (JSON). Açılan sohbete kaldığı yerden devam edilir; Claude eski mesajları bağlam olarak görür.
- **Model seçme:** Liste açılışta API'den (`GET /v1/models`) alınır; alınamazsa hazır liste kullanılır.
- **Geçmişi temizleme:** Ctrl+L, araç çubuğu düğmesi ya da `/temizle` komutu.

**Diğer**

- Yanıtı durdurma (Esc). Gelen kısım geçmişte kalır.
- Durum çubuğunda "düşünüyor…", "yazıyor…" göstergeleri, yanıt süresi ve token sayıları
- Geçici hatalarda (bağlantı, 429, 5xx, 529) otomatik yeniden deneme: en fazla 2 kez, 1 sn ve 2 sn ya da sunucunun `retry-after` süresi kadar bekleyerek
- Ayarlar: en fazla yanıt uzunluğu (`max_tokens`) ve her istekte gönderilecek en fazla mesaj (bağlam sınırı)
- Kaydedilmemiş sohbet uyarısı, mesaj kutusunda komutlar (`/yardim`, `/model`, `/rol`, `/temizle`)

### Kısayollar ve komutlar

| İşlem | Nasıl |
|---|---|
| Mesaj gönder | Enter (Shift+Enter yeni satır) |
| Yanıtı durdur | Esc ya da **Durdur** |
| Yeni sohbet / Aç / Kaydet | Ctrl+N / Ctrl+O / Ctrl+S (Farklı kaydet: Ctrl+Shift+S) |
| Geçmişi temizle | Ctrl+L ya da `/temizle` |
| Bağlantı ve ayarlar | F2 |
| Rol ve sistem talimatı | Ctrl+R ya da araç çubuğundaki **Rol** listesi |
| Model değiştir | Araç çubuğundaki **Model** listesi ya da `/model claude-haiku-5-5` |
| Komut listesi / Hakkında | `/yardim` / F1 |

## Nasıl çalışır?

1. Kullanıcı mesajı gönderince `SohbetServisi.GonderAsync` mesajı geçmişe ekler ve bağlamı (geçmiş + yeni mesaj) bir `SohbetIstegi` olarak hazırlar.
2. `AnthropicIstemcisi` isteği JSON'a çevirip `HttpClient` ile gönderir:
   ```json
   {
     "model": "claude-sonnet-5-5",
     "max_tokens": 8192,
     "system": "Sen Fırat Üniversitesi'ndeki YMH 219 Nesne Tabanlı Programlama dersinin asistanısın. …",
     "messages": [
       { "role": "user", "content": "Merhaba! Ben Cuma… Kapsülleme nedir?" },
       { "role": "assistant", "content": "Merhaba Cuma! Kapsülleme (encapsulation)…" },
       { "role": "user", "content": "Peki … adımı hatırlıyor musun?" }
     ],
     "stream": true
   }
   ```
3. Yanıt `text/event-stream` olarak satır satır okunur (`SunucuOlayiOkuyucu`). Her `text_delta` olayı bir `MetinParcasi` olarak servise, oradan ekrana iletilir.
4. `message_stop` gelince yanıt geçmişe eklenir. Hata olursa kullanıcının mesajı geçmişten geri alınır, böylece geçmiş tutarlı kalır.

## Proje yapısı

```
YMH219-Chatbot/
├── Program.cs                      nesnelerin oluşturulup birbirine bağlandığı yer
├── Ortak/                          hata türleri, Türkçe biçimlendirme, uygulama klasörleri
├── Modeller/                       SohbetMesaji, Konusma (geçmiş), SohbetAyarlari, RolSablonu, yanıt olayları …
├── Bicimlendirme/                  MarkdownCozumleyici ve blok türleri
├── Servisler/
│   ├── ISohbetIstemcisi.cs …       arayüzler (istemci, anahtar deposu, ayar deposu, sohbet deposu)
│   ├── SohbetServisi.cs            sohbet mantığı (föydeki ChatServisi)
│   ├── SohbetKomutu.cs             /temizle, /model, /rol, /yardim
│   ├── JsonAyarDeposu.cs, JsonSohbetDeposu.cs, KorumaliKimlikDeposu.cs
│   └── Anthropic/                  AnthropicIstemcisi (HttpClient), JSON veri sınıfları, SSE okuyucu
└── Arayuz/
    ├── AnaForm, AyarlarFormu, SistemTalimatiFormu
    └── Denetimler/                 SohbetGorunumu (RichTextBox), MesajKutusu (TextBox)
```

**Kullanılan nesne tabanlı kavramlar**

- **Kapsülleme:** `Konusma` geçmişi `private List` içinde tutar, dışarıya yalnızca `IReadOnlyList` verir; mesaj ekleme ve geri alma yalnızca kendi yöntemleriyle yapılır.
- **Arayüzler ve bağımlılıkların dışarıdan verilmesi:** `SohbetServisi`, `ISohbetIstemcisi` ve `ISohbetDeposu`'nu tanır, Claude'u tanımaz. Somut sınıflar `Program.cs`'de oluşturulup verilir. Bu sayede servis, gerçek API yerine sahte bir istemciyle de denenebilir.
- **Kalıtım ve çok biçimlilik:** `SohbetHatasi` taban sınıfından türeyen 7 hata türü (`YenidenDenenebilir` özelliği `override` edilir). `SohbetGorunumu : RichTextBox`, `MesajKutusu : TextBox` (`OnKeyDown` ezilir, `GonderIstendi` olayı yayımlanır).
- **record ve desen eşleme:** `SohbetMesaji`, `SohbetIstegi` gibi değiştirilemez kayıtlar. `YanitOlayi` türlerine (`MetinParcasi`, `YanitBitti` …) `switch` ile göre davranılır. `TokenKullanimi` bir `record struct` olup `+` işlecini aşırı yükler.
- **Güvenli `ToString`:** `ApiKimlikBilgisi`, record'un otomatik `ToString`'i anahtarı açık yazmasın diye onu ezerek maskeli gösterir (`sk-ant-…QAA`).

## Hata yönetimi

| Durum | Uygulamanın davranışı |
|---|---|
| API anahtarı girilmemiş | Göndermeden önce sorar, ayar penceresini açmayı önerir |
| İnternet yok / sunucuya ulaşılamıyor | 2 kez yeniden dener, sonra "Claude API'ye ulaşılamadı (api.anthropic.com)…" |
| Geçersiz anahtar (401), yetki yok (403) | Türkçe açıklama ve sunucunun hata kodu, isteğe bağlı olarak ayar penceresi |
| Model bulunamadı (404), geçersiz istek (400) | Türkçe açıklama ve sunucunun iletisi |
| İstek sınırı (429), sunucu yoğun (529), sunucu hatası (5xx) | `retry-after` süresine uyar, en fazla 2 yeniden deneme |
| Zaman aşımı | Yanıt 60 sn içinde başlamazsa ya da akışta 120 sn veri gelmezse anlaşılır ileti |
| Yanıt yarıda kesildi | Gelen kısım gösterilir, mesaj geçmişe eklenmez |
| Kullanıcı durdurdu | Gelen kısım geçmişte kalır |
| Bozuk ya da başka biçimde sohbet dosyası | "Dosya geçerli bir sohbet dosyası değil" |
| Beklenmeyen bir hata | `Application.ThreadException` ile yakalanır, uygulama kapanmaz |

Her hatada gönderilemeyen mesaj kutuya geri konur; Enter ile yeniden gönderilebilir.

## Ekran görüntüleri

**Sohbet:** Bot, ilk mesajda söylenen adı ve önceki örneği hatırlıyor (bağlam). Sağda oturum bilgileri ve sistem talimatı var.

![Sohbet](screenshots/sohbet.png)

**Rol değiştirme:** "Kod inceleyici" rolüyle bir sınıfın incelenmesi.

![Kod inceleme](screenshots/kod-inceleme.png)

**Bağlantı ve Ayarlar:** API anahtarı maskeli ve şifreli saklanır; "Bağlantıyı Sına" başarılı.

![Ayarlar](screenshots/ayarlar.png)

**Rol ve Sistem Talimatı:** Hazır bir rol düzenlenince "Özel talimat" olur.

![Rol ve sistem talimatı](screenshots/rol.png)

**Servise erişilemediğinde:** Anlaşılır hata iletisi gösteriliyor ve gönderilemeyen mesaj kutuya geri konuyor.

![Hata](screenshots/hata.png)

## Bilinen sınırlamalar ve geliştirme notları

- İnternet bağlantısı ve geçerli bir Claude API anahtarı gerekir. Kullanım ücretlidir.
- Yalnızca metin gönderilir; dosya ya da görsel eklenemez.
- Markdown desteği sohbet yanıtlarında sık görülen öğelerle sınırlıdır (görsel, matematik formülü, iç içe biçim yoktur).
- Her istekte geçmişin tamamı gönderildiğinden uzun sohbetlerde token kullanımı artar. Ayarlar'dan bağlam sınırı konabilir; sınır konunca en eski mesajlar gönderilmez ve bot onları "unutur".
- Modelin düşünme (thinking) içeriği gösterilmez, yalnızca "düşünüyor…" bilgisi verilir.
- API anahtarı DPAPI ile bu Windows kullanıcısına bağlı şifrelenir; başka bir bilgisayarda anahtarın yeniden girilmesi gerekir.
- Kaydedilmeyen sohbet uygulama kapanınca kaybolur (kapatırken sorulur).
- Geliştirme fikirleri: son yanıtı yeniden oluşturma, birden çok sohbet sekmesi, sohbeti Markdown/PDF olarak dışa aktarma.

## Öğrenci

Cuma Doğan - 250542003
