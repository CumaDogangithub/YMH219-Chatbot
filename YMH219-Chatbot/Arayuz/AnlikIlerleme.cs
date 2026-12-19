namespace YMH219_Chatbot.Arayuz;

/// <summary>
/// Bildirimi kuyruğa koymadan, çağrıldığı iş parçacığında hemen işleyen <see cref="IProgress{T}"/> uygulaması.
/// .NET'in hazır Progress&lt;T&gt; sınıfı bildirimleri sıraya koyar; bu durumda yanıtın son parçaları,
/// yanıt tamamlandıktan sonra ekrana düşebilirdi. Sohbet servisi arayüz iş parçacığında çalıştığı için
/// burada parçalar geldikleri sırayla ve hemen yazılır.
/// </summary>
internal sealed class AnlikIlerleme<T> : IProgress<T>
{
    private readonly Action<T> _isleyici;

    public AnlikIlerleme(Action<T> isleyici)
    {
        _isleyici = isleyici;
    }

    public void Report(T deger) => _isleyici(deger);
}
