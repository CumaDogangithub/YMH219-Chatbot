namespace YMH219_Chatbot.Modeller;

/// <summary>Kullanıcının kalıcı tercihleri (ayarlar.json). API anahtarı burada tutulmaz.</summary>
public sealed class SohbetAyarlari
{
    public const int EnAzToken = 256;
    public const int EnFazlaToken = 64000;
    public const int VarsayilanToken = 8192;
    public const int EnFazlaBaglamSiniri = 200;

    public string Model { get; set; } = ModelBilgisi.VarsayilanKimlik;

    public string RolAdi { get; set; } = RolSablonu.Varsayilan.Ad;

    public string SistemTalimati { get; set; } = RolSablonu.Varsayilan.Talimat;

    /// <summary>Yanıtın en fazla uzunluğu (max_tokens). Modelin düşünmesi de bu sınıra dahildir.</summary>
    public int MaksimumToken { get; set; } = VarsayilanToken;

    /// <summary>Her istekte gönderilecek en fazla mesaj (yeni mesaj dahil); 0 = geçmişin tamamı.</summary>
    public int BaglamMesajSiniri { get; set; }

    public SohbetAyarlari Kopya() => (SohbetAyarlari)MemberwiseClone();

    /// <summary>Dosyadan okunan ya da kullanıcının girdiği değerleri geçerli aralığa çeker.</summary>
    public void Duzelt()
    {
        Model = string.IsNullOrWhiteSpace(Model) ? ModelBilgisi.VarsayilanKimlik : Model.Trim();
        if (string.IsNullOrWhiteSpace(RolAdi)) RolAdi = RolSablonu.OzelAd;
        SistemTalimati = SistemTalimati?.Trim() ?? "";
        MaksimumToken = Math.Clamp(MaksimumToken, EnAzToken, EnFazlaToken);
        BaglamMesajSiniri = Math.Clamp(BaglamMesajSiniri, 0, EnFazlaBaglamSiniri);
    }
}
