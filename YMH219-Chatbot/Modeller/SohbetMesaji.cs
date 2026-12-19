namespace YMH219_Chatbot.Modeller;

/// <summary>Mesajı kimin yazdığı. Claude API'de "user" ve "assistant" rollerine karşılık gelir.</summary>
public enum MesajRolu
{
    Kullanici,
    Asistan,
}

/// <summary>Konuşma geçmişindeki tek bir mesaj. record olduğu için oluşturulduktan sonra değiştirilemez.</summary>
public sealed record SohbetMesaji(MesajRolu Rol, string Metin, DateTime Zaman);
