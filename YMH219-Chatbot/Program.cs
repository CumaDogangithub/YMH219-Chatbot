using YMH219_Chatbot.Arayuz;
using YMH219_Chatbot.Ortak;
using YMH219_Chatbot.Servisler;
using YMH219_Chatbot.Servisler.Anthropic;

namespace YMH219_Chatbot;

internal static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası. Nesneler burada oluşturulup birbirine bağlanır: formlar ve servisler
    /// somut sınıfları değil arayüzleri (ISohbetIstemcisi, IKimlikDeposu, IAyarDeposu…) tanır.
    /// </summary>
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmamış bir hata uygulamayı sessizce kapatmasın; kullanıcı anlaşılır bir ileti görsün.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => BeklenmeyenHatayiGoster(e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) => BeklenmeyenHatayiGoster(e.ExceptionObject as Exception);

        UygulamaKlasorleri klasorler = UygulamaKlasorleri.Varsayilan();
        IAyarDeposu ayarDeposu = new JsonAyarDeposu(klasorler.AyarDosyasi);
        IKimlikDeposu kimlikDeposu = new KorumaliKimlikDeposu(klasorler.KimlikDosyasi);

        // Uygulama boyunca tek bir HttpClient kullanılır; her istekte yenisini açmak bağlantıları boşa harcar.
        using HttpClient http = new() { Timeout = TimeSpan.FromSeconds(60) };
        http.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Chatbot/1.0");

        ISohbetIstemcisi istemci = new AnthropicIstemcisi(http, kimlikDeposu, AnthropicIstemcisi.OrtamdakiAdres());
        SohbetServisi servis = new(istemci, new JsonSohbetDeposu(), ayarDeposu.Yukle());

        Application.Run(new AnaForm(servis, istemci, kimlikDeposu, ayarDeposu, klasorler));
    }

    private static void BeklenmeyenHatayiGoster(Exception? hata)
    {
        MessageBox.Show(
            "Beklenmeyen bir hata oluştu:\n\n" + (hata?.Message ?? "Bilinmeyen hata"),
            "YMH219 Chatbot", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
