using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;
using YMH219_Chatbot.Servisler;

namespace YMH219_Chatbot.Arayuz;

/// <summary>
/// Ana pencere: sohbet dökümü, mesaj kutusu ve oturum bilgileri. Sohbet mantığı bu formda değil
/// <see cref="SohbetServisi"/> sınıfındadır; form yalnızca kullanıcıyla etkileşimi yönetir.
/// </summary>
public partial class AnaForm : Form
{
    private const string OzelRolOgesi = "Özel talimat…";

    private static readonly string[] OturumBasliklari =
    {
        "Model", "Rol", "Geçmişteki mesaj", "Son istekte giden", "Bağlam sınırı",
        "Son yanıt", "Toplam token", "En fazla yanıt", "Dosya",
    };

    private readonly SohbetServisi _servis;
    private readonly ISohbetIstemcisi _istemci;
    private readonly IKimlikDeposu _kimlikler;
    private readonly IAyarDeposu _ayarDeposu;
    private readonly UygulamaKlasorleri _klasorler;

    private CancellationTokenSource? _iptal;  // yanıt beklenirken dolu; Durdur bunu iptal eder
    private SohbetYaniti? _sonYanit;
    private bool _listelerGuncelleniyor;     // açılır listeler kodla değiştirilirken olaylar yok sayılır
    private bool _yanitBitinceKapat;

    public AnaForm(SohbetServisi servis, ISohbetIstemcisi istemci, IKimlikDeposu kimlikler,
                   IAyarDeposu ayarDeposu, UygulamaKlasorleri klasorler)
    {
        InitializeComponent();
        _servis = servis;
        _istemci = istemci;
        _kimlikler = kimlikler;
        _ayarDeposu = ayarDeposu;
        _klasorler = klasorler;

        foreach (string baslik in OturumBasliklari) lvOturum.Items.Add(new ListViewItem(new[] { baslik, "" }));
        _servis.Degisti += (_, _) => BilgileriGuncelle();
        txtMesaj.GonderIstendi += (_, _) => MesajiGonder();
    }

    // ------------------------------------------------------------------ açılış ve kapanış

    private void AnaForm_Shown(object? sender, EventArgs e)
    {
        ModelListesiniDoldur(ModelBilgisi.YedekListe);
        RolListesiniDoldur();
        KarsilamaYaz("Yeni sohbet");
        CalisiyorGoster(false);
        BilgileriGuncelle();
        txtMesaj.Focus();

        if (_kimlikler.Oku() is null)
            DurumYaz("API anahtarı girilmemiş: Ayarlar > Bağlantı ve Ayarlar… penceresinden girin.");
        else
            _ = ModelleriYukleAsync();
    }

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_servis.YanitBekleniyor)
        {
            // Önce süren yanıt durdurulur; yanıt sonlanınca pencere kendiliğinden kapanır.
            e.Cancel = true;
            _yanitBitinceKapat = true;
            YanitiDurdur();
            return;
        }
        if (!KaydedilmemisSohbetiSor())
        {
            e.Cancel = true;
            _yanitBitinceKapat = false;
            return;
        }
        AyarlariKaydet();
    }

    private void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && _iptal is not null)
        {
            YanitiDurdur();
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    // ------------------------------------------------------------------ mesaj gönderme

    private void Gonder_Click(object? sender, EventArgs e) => MesajiGonder();

    private void Durdur_Click(object? sender, EventArgs e) => YanitiDurdur();

    private async void MesajiGonder()
    {
        if (_servis.YanitBekleniyor)
        {
            DurumYaz("Önceki yanıt bekleniyor; durdurmak için Esc'ye basın.");
            return;
        }
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0)
        {
            txtMesaj.Focus();
            return;
        }

        SohbetKomutu? komut = SohbetKomutu.Coz(metin);
        if (komut is not null)
        {
            txtMesaj.Clear();
            KomutuCalistir(komut);
            return;
        }

        if (_kimlikler.Oku() is null)
        {
            if (Soru("API anahtarı gerekli", "Claude'a mesaj gönderebilmek için bir API anahtarı gerekiyor.\n\nAyarlar penceresini açmak ister misiniz?"))
                AyarlariAc();
            return;
        }

        txtMesaj.Clear();
        sohbetGorunumu.KullaniciMesajiEkle(metin, DateTime.Now);
        sohbetGorunumu.YanitBaslat(DateTime.Now);
        CancellationTokenSource iptal = new();
        _iptal = iptal;
        CalisiyorGoster(true);
        DurumYaz("Claude'a gönderiliyor…");

        try
        {
            SohbetYaniti yanit = await _servis.GonderAsync(metin, new AnlikIlerleme<YanitOlayi>(YanitOlayiniIsle), iptal.Token);
            _sonYanit = yanit;
            sohbetGorunumu.YanitiBitir(yanit.Mesaj.Metin, yanit.UzunlukSinirinaUlasti
                ? "— Yanıt, en fazla yanıt uzunluğu sınırında kesildi. Ayarlar'dan sınırı artırabilirsiniz. —"
                : null);
            DurumYaz($"Yanıt alındı · {TurkceBicim.Sure(yanit.Sure)} · {TurkceBicim.Sayi(yanit.Kullanim.Girdi)} girdi / "
                   + $"{TurkceBicim.Sayi(yanit.Kullanim.Cikti)} çıktı token");
        }
        catch (OperationCanceledException)
        {
            bool kismiVar = sohbetGorunumu.YanitMetniVar;
            sohbetGorunumu.YanitiYarimBirak(kismiVar ? "— Yanıt durduruldu; gelen kısım geçmişte tutuldu. —" : "— Yanıt durduruldu. —");
            if (!kismiVar) MesajiGeriKoy(metin);
            DurumYaz("Yanıt durduruldu.");
        }
        catch (SohbetHatasi hata)
        {
            sohbetGorunumu.YanitiYarimBirak("— Yanıt alınamadı; bu mesaj geçmişe eklenmedi. —");
            sohbetGorunumu.HataEkle(hata.Message, hata.Ayrinti);
            MesajiGeriKoy(metin);
            DurumYaz("Hata: " + TurkceBicim.Kisalt(hata.Message, 140));
            if (hata is ApiAnahtariYokHatasi or ApiHatasi { DurumKodu: 401 }
                && Soru("API anahtarı", hata.Message + "\n\nAyarlar penceresini açmak ister misiniz?"))
                AyarlariAc();
        }
        catch (Exception hata)
        {
            // Beklenmeyen bir hata da uygulamayı kapatmaz; ayrıntısıyla gösterilir.
            sohbetGorunumu.YanitiYarimBirak("— Yanıt alınamadı. —");
            sohbetGorunumu.HataEkle("Beklenmeyen bir hata oluştu: " + hata.Message, hata.GetType().FullName);
            MesajiGeriKoy(metin);
            DurumYaz("Beklenmeyen hata: " + hata.Message);
        }
        finally
        {
            _iptal = null;
            iptal.Dispose();
            if (!IsDisposed)
            {
                CalisiyorGoster(false);
                BilgileriGuncelle();
                if (_yanitBitinceKapat) Close();
                else txtMesaj.Focus();
            }
        }
    }

    /// <summary>Servisten gelen akış olaylarını ekrana yansıtır (arayüz iş parçacığında çalışır).</summary>
    private void YanitOlayiniIsle(YanitOlayi olay)
    {
        switch (olay)
        {
            case YanitBasladi basladi:
                DurumYaz($"{basladi.Model} yanıtlıyor…");
                break;
            case DusunmeBasladi:
                sohbetGorunumu.DusunuyorGoster();
                DurumYaz("Claude düşünüyor…");
                break;
            case MetinParcasi parca:
                sohbetGorunumu.YanitParcasiEkle(parca.Metin);
                DurumYaz("Claude yazıyor…");
                break;
            case YenidenDeneniyor deneme:
                sohbetGorunumu.BeklemeYazisiniDegistir($"yeniden deneniyor… ({deneme.Deneme}/{deneme.EnFazlaDeneme})");
                DurumYaz($"{TurkceBicim.Kisalt(deneme.Neden, 90)} {deneme.Bekleme.TotalSeconds:0} sn sonra yeniden denenecek "
                       + $"({deneme.Deneme}/{deneme.EnFazlaDeneme}).");
                break;
        }
    }

    private void YanitiDurdur()
    {
        if (_iptal is null || _iptal.IsCancellationRequested) return;
        _iptal.Cancel();
        DurumYaz("Durduruluyor…");
    }

    /// <summary>Gönderilemeyen mesaj, kutu boşsa geri konur; kullanıcı Enter ile yeniden gönderebilir.</summary>
    private void MesajiGeriKoy(string metin)
    {
        if (IsDisposed || txtMesaj.TextLength > 0) return;
        txtMesaj.Text = metin;
        txtMesaj.SelectAll();
    }

    // ------------------------------------------------------------------ komutlar (/temizle, /model …)

    private void KomutuCalistir(SohbetKomutu komut)
    {
        switch (komut.Tur)
        {
            case KomutTuru.Temizle:
                GecmisiTemizle(onaySor: false);
                break;

            case KomutTuru.Yardim:
                sohbetGorunumu.BilgiEkle(SohbetKomutu.YardimMetni);
                break;

            case KomutTuru.Model when komut.Arguman.Length == 0:
                sohbetGorunumu.BilgiEkle($"Kullanılan model: {_servis.Model}\nSeçilebilecek modeller: "
                                         + string.Join(", ", ModelListesi().Select(m => m.Kimlik)));
                break;

            case KomutTuru.Model:
                ModelBilgisi model = ModelListesi().FirstOrDefault(m => string.Equals(m.Kimlik, komut.Arguman, StringComparison.OrdinalIgnoreCase))
                                     ?? new ModelBilgisi(komut.Arguman, komut.Arguman);
                ModeliUygula(model);
                break;

            case KomutTuru.Rol when komut.Arguman.Length == 0:
                sohbetGorunumu.BilgiEkle($"Kullanılan rol: {_servis.RolAdi}\nHazır roller: " + string.Join(", ", RolSablonu.Hazirlar.Select(r => r.Ad)));
                break;

            case KomutTuru.Rol:
                RolSablonu? rol = RolSablonu.Bul(komut.Arguman);
                if (rol is null)
                    sohbetGorunumu.BilgiEkle($"\"{komut.Arguman}\" adlı bir rol bulunamadı. Hazır roller: "
                                             + string.Join(", ", RolSablonu.Hazirlar.Select(r => r.Ad)));
                else
                    RoluUygula(rol.Ad, rol.Talimat);
                break;
        }
    }

    // ------------------------------------------------------------------ Dosya menüsü

    private void mnuYeniSohbet_Click(object? sender, EventArgs e)
    {
        if (_servis.YanitBekleniyor || !KaydedilmemisSohbetiSor()) return;
        _servis.GecmisiTemizle();
        _sonYanit = null;
        sohbetGorunumu.Temizle();
        KarsilamaYaz("Yeni sohbet");
        DurumYaz("Yeni sohbet başladı.");
        txtMesaj.Focus();
    }

    private void mnuAc_Click(object? sender, EventArgs e)
    {
        if (_servis.YanitBekleniyor || !KaydedilmemisSohbetiSor()) return;

        string dosya;
        using (OpenFileDialog pencere = new()
        {
            Title = "Sohbet Aç",
            Filter = "Sohbet dosyası (*.json)|*.json|Tüm dosyalar (*.*)|*.*",
            InitialDirectory = SohbetKlasoru(),
        })
        {
            if (pencere.ShowDialog(this) != DialogResult.OK) return;
            dosya = pencere.FileName;
        }

        try
        {
            _servis.Ac(dosya);
        }
        catch (SohbetHatasi hata)
        {
            Uyari("Sohbet açılamadı", hata.Message + "\n\n" + hata.Ayrinti);
            return;
        }

        _sonYanit = null;
        Konusma konusma = _servis.Konusma;
        ModelListesindeYoksaEkle(_servis.Model);
        sohbetGorunumu.Temizle();
        sohbetGorunumu.BilgiEkle($"{Path.GetFileName(dosya)} açıldı · {konusma.MesajSayisi} mesaj · {TurkceBicim.TarihSaat(konusma.Olusturulma)}\n"
                                 + $"Model: {_servis.Model} · Rol: {_servis.RolAdi}");
        foreach (SohbetMesaji mesaj in konusma.Mesajlar) sohbetGorunumu.MesajEkle(mesaj);
        sohbetGorunumu.BilgiEkle("Sohbete kaldığınız yerden devam edebilirsiniz; Claude yukarıdaki mesajları bağlam olarak görür.");
        BilgileriGuncelle();
        DurumYaz("Sohbet açıldı: " + dosya);
        txtMesaj.Focus();
    }

    private void mnuKaydet_Click(object? sender, EventArgs e) => SohbetiKaydet(farkliKaydet: false);

    private void mnuFarkliKaydet_Click(object? sender, EventArgs e) => SohbetiKaydet(farkliKaydet: true);

    private void mnuCikis_Click(object? sender, EventArgs e) => Close();

    /// <summary>Sohbeti kaydeder; kullanıcı vazgeçerse ya da kayıt başarısız olursa false döner.</summary>
    private bool SohbetiKaydet(bool farkliKaydet)
    {
        Konusma konusma = _servis.Konusma;
        if (_servis.YanitBekleniyor) return false;
        if (konusma.BosMu)
        {
            Bilgi("Kaydet", "Kaydedilecek bir mesaj yok.");
            return false;
        }

        string? dosya = farkliKaydet ? null : konusma.DosyaYolu;
        if (dosya is null)
        {
            using SaveFileDialog pencere = new()
            {
                Title = "Sohbeti Kaydet",
                Filter = "Sohbet dosyası (*.json)|*.json",
                DefaultExt = "json",
                AddExtension = true,
                FileName = konusma.DosyaYolu is null ? $"sohbet_{DateTime.Now:yyyy-MM-dd_HHmm}.json" : Path.GetFileName(konusma.DosyaYolu),
                InitialDirectory = SohbetKlasoru(),
            };
            if (pencere.ShowDialog(this) != DialogResult.OK) return false;
            dosya = pencere.FileName;
        }

        try
        {
            _servis.Kaydet(dosya);
            DurumYaz("Sohbet kaydedildi: " + dosya);
            return true;
        }
        catch (SohbetHatasi hata)
        {
            Uyari("Kaydedilemedi", hata.Message);
            return false;
        }
    }

    /// <summary>Kaydedilmemiş bir sohbet varsa ne yapılacağını sorar; işleme devam edilecekse true döner.</summary>
    private bool KaydedilmemisSohbetiSor()
    {
        Konusma konusma = _servis.Konusma;
        if (konusma.BosMu || !konusma.KaydedilmemisDegisiklikVar) return true;

        DialogResult cevap = MessageBox.Show(this, $"\"{konusma.Baslik}\" sohbeti kaydedilmedi.\n\nKaydetmek ister misiniz?",
                                             "Kaydedilmemiş sohbet", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return cevap switch
        {
            DialogResult.Yes => SohbetiKaydet(farkliKaydet: false),
            DialogResult.No => true,
            _ => false,
        };
    }

    // ------------------------------------------------------------------ Sohbet menüsü

    private void GecmisiTemizle_Click(object? sender, EventArgs e) => GecmisiTemizle(onaySor: true);

    private void GecmisiTemizle(bool onaySor)
    {
        if (_servis.YanitBekleniyor) return;
        Konusma konusma = _servis.Konusma;
        if (onaySor && !konusma.BosMu)
        {
            string kayit = konusma.KaydedilmemisDegisiklikVar ? "\nSohbet kaydedilmedi." : "";
            if (!Soru("Geçmişi temizle", $"Bu sohbetteki {konusma.MesajSayisi} mesaj silinecek ve Claude önceki mesajları artık hatırlamayacak.{kayit}\n\nDevam edilsin mi?"))
                return;
        }

        _servis.GecmisiTemizle();
        _sonYanit = null;
        sohbetGorunumu.Temizle();
        KarsilamaYaz("Geçmiş temizlendi; Claude önceki mesajları artık görmüyor");
        DurumYaz("Geçmiş temizlendi.");
        txtMesaj.Focus();
    }

    // ------------------------------------------------------------------ Ayarlar menüsü ve araç çubuğu

    private void Ayarlar_Click(object? sender, EventArgs e) => AyarlariAc();

    private void RolDuzenle_Click(object? sender, EventArgs e) => RolPenceresiniAc();

    private void mnuModelleriYenile_Click(object? sender, EventArgs e) => _ = ModelleriYukleAsync();

    private void tscModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_listelerGuncelleniyor || tscModel.SelectedItem is not ModelBilgisi model || model.Kimlik == _servis.Model) return;
        ModeliUygula(model);
    }

    private void tscRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_listelerGuncelleniyor) return;
        if (tscRol.SelectedItem is RolSablonu rol)
        {
            if (rol.Ad != _servis.RolAdi || rol.Talimat != _servis.SistemTalimati) RoluUygula(rol.Ad, rol.Talimat);
        }
        else
        {
            RolPenceresiniAc();
        }
    }

    private void AyarlariAc()
    {
        using AyarlarFormu pencere = new(_istemci, _kimlikler, _servis.Ayarlar);
        if (pencere.ShowDialog(this) != DialogResult.OK)
        {
            BilgileriGuncelle();
            return;
        }

        _servis.AyarlariUygula(pencere.Ayarlar);
        AyarlariKaydet();
        DurumYaz("Ayarlar kaydedildi.");
        if (pencere.AnahtarDegisti && _kimlikler.Oku() is not null) _ = ModelleriYukleAsync();
    }

    private void RolPenceresiniAc()
    {
        using SistemTalimatiFormu pencere = new(_servis.RolAdi, _servis.SistemTalimati);
        if (pencere.ShowDialog(this) == DialogResult.OK) RoluUygula(pencere.RolAdi, pencere.Talimat);
        else BilgileriGuncelle(); // açılır liste eski seçimine dönsün
    }

    private void ModeliUygula(ModelBilgisi model)
    {
        _servis.ModelSec(model.Kimlik);
        ModelListesindeYoksaEkle(model.Kimlik);
        AyarlariKaydet();
        BilgileriGuncelle();
        sohbetGorunumu.BilgiEkle($"Model değiştirildi: {model}. Geçmiş korunur; sonraki yanıtları bu model üretir.");
        DurumYaz("Model: " + model.Kimlik);
    }

    private void RoluUygula(string rolAdi, string talimat)
    {
        _servis.RolSec(rolAdi, talimat);
        AyarlariKaydet();
        sohbetGorunumu.BilgiEkle($"Rol değiştirildi: {_servis.RolAdi}. Yeni sistem talimatı sonraki mesajlardan itibaren geçerli.");
        DurumYaz("Rol: " + _servis.RolAdi);
    }

    private async Task ModelleriYukleAsync()
    {
        mnuModelleriYenile.Enabled = false;
        DurumYaz("Model listesi alınıyor…");
        try
        {
            IReadOnlyList<ModelBilgisi> modeller = await _istemci.ModelleriGetirAsync();
            if (IsDisposed) return;
            if (modeller.Count > 0) ModelListesiniDoldur(modeller);
            DurumYaz($"{modeller.Count} model listelendi.");
        }
        catch (Exception hata)
        {
            // Liste alınamazsa hazır liste kullanılmaya devam edilir; sohbet engellenmez.
            if (!IsDisposed) DurumYaz("Model listesi alınamadı; hazır liste kullanılıyor. (" + TurkceBicim.Kisalt(hata.Message, 110) + ")");
        }
        finally
        {
            if (!IsDisposed) mnuModelleriYenile.Enabled = true;
        }
    }

    private void AyarlariKaydet()
    {
        try
        {
            _ayarDeposu.Kaydet(_servis.Ayarlar);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            DurumYaz("Ayarlar kaydedilemedi: " + hata.Message);
        }
    }

    // ------------------------------------------------------------------ Yardım menüsü

    private void mnuKomutlar_Click(object? sender, EventArgs e) => sohbetGorunumu.BilgiEkle(SohbetKomutu.YardimMetni);

    private void mnuHakkinda_Click(object? sender, EventArgs e)
    {
        MessageBox.Show(this,
            "YMH219 Chatbot 1.0\n" +
            "YMH 219 Nesne Tabanlı Programlama – Ek Uygulama Ödevi\n\n" +
            "Claude (Anthropic) Messages API ile çalışan, konuşma geçmişini koruyan bir sohbet botu.\n\n" +
            "C# · .NET 10 · Windows Forms · HttpClient · System.Text.Json",
            "Hakkında", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // ------------------------------------------------------------------ ekran güncelleme

    private void KarsilamaYaz(string ilkSatir)
    {
        sohbetGorunumu.BilgiEkle($"{ilkSatir} · Model: {_servis.Model} · Rol: {_servis.RolAdi}\n"
                                 + "Mesajınızı aşağıdaki kutuya yazıp Enter'a basın. Komutlar için /yardim yazın.");
        if (_kimlikler.Oku() is null)
            sohbetGorunumu.BilgiEkle("Claude API anahtarı henüz girilmedi. Ayarlar > Bağlantı ve Ayarlar… penceresinden girebilirsiniz.");
    }

    private void ModelListesiniDoldur(IEnumerable<ModelBilgisi> modeller)
    {
        _listelerGuncelleniyor = true;
        try
        {
            tscModel.Items.Clear();
            foreach (ModelBilgisi model in modeller) tscModel.Items.Add(model);
            ModelListesindeYoksaEkle(_servis.Model);
        }
        finally
        {
            _listelerGuncelleniyor = false;
        }
        BilgileriGuncelle();
    }

    private void ModelListesindeYoksaEkle(string kimlik)
    {
        if (!ModelListesi().Any(m => m.Kimlik == kimlik)) tscModel.Items.Add(new ModelBilgisi(kimlik, kimlik));
    }

    private IEnumerable<ModelBilgisi> ModelListesi() => tscModel.Items.OfType<ModelBilgisi>();

    private void RolListesiniDoldur()
    {
        _listelerGuncelleniyor = true;
        try
        {
            tscRol.Items.Clear();
            foreach (RolSablonu rol in RolSablonu.Hazirlar) tscRol.Items.Add(rol);
            tscRol.Items.Add(OzelRolOgesi);
        }
        finally
        {
            _listelerGuncelleniyor = false;
        }
    }

    /// <summary>Oturum bilgilerini, açılır listeleri, başlığı ve komutların etkinliğini servisin durumuna göre tazeler.</summary>
    private void BilgileriGuncelle()
    {
        if (IsDisposed) return;
        Konusma konusma = _servis.Konusma;
        SohbetAyarlari ayarlar = _servis.Ayarlar;
        ApiKimlikBilgisi? kimlik = _kimlikler.Oku();

        _listelerGuncelleniyor = true;
        try
        {
            tscModel.SelectedItem = ModelListesi().FirstOrDefault(m => m.Kimlik == _servis.Model);
            RolSablonu? hazir = RolSablonu.Hazirlar.FirstOrDefault(r => r.Ad == _servis.RolAdi && r.Talimat == _servis.SistemTalimati);
            tscRol.SelectedItem = (object?)hazir ?? OzelRolOgesi;
        }
        finally
        {
            _listelerGuncelleniyor = false;
        }

        int soru = konusma.Mesajlar.Count(m => m.Rol == MesajRolu.Kullanici);
        OturumSatiri(0, _servis.Model);
        OturumSatiri(1, _servis.RolAdi);
        OturumSatiri(2, konusma.BosMu ? "henüz yok" : $"{konusma.MesajSayisi} ({soru} soru, {konusma.MesajSayisi - soru} yanıt)");
        OturumSatiri(3, _servis.SonBaglamMesajSayisi == 0 ? "—" : $"{_servis.SonBaglamMesajSayisi} mesaj");
        OturumSatiri(4, ayarlar.BaglamMesajSiniri == 0 ? "tüm geçmiş" : $"son {ayarlar.BaglamMesajSiniri} mesaj");
        OturumSatiri(5, _sonYanit is null ? "—"
            : $"{TurkceBicim.Sure(_sonYanit.Sure)} · {TurkceBicim.Sayi(_sonYanit.Kullanim.Girdi)} / {TurkceBicim.Sayi(_sonYanit.Kullanim.Cikti)} token");
        OturumSatiri(6, $"{TurkceBicim.Sayi(konusma.ToplamKullanim.Girdi)} girdi · {TurkceBicim.Sayi(konusma.ToplamKullanim.Cikti)} çıktı");
        OturumSatiri(7, $"{TurkceBicim.Sayi(ayarlar.MaksimumToken)} token");
        OturumSatiri(8, konusma.DosyaYolu is null ? "kaydedilmedi"
            : Path.GetFileName(konusma.DosyaYolu) + (konusma.KaydedilmemisDegisiklikVar ? " (değişti)" : ""));

        grpTalimat.Text = "Sistem talimatı — " + _servis.RolAdi;
        txtTalimat.Text = _servis.SistemTalimati.Length == 0 ? "(Sistem talimatı yok.)" : _servis.SistemTalimati;
        lblToken.Text = "Toplam: " + TurkceBicim.Sayi(konusma.ToplamKullanim.Toplam) + " token";
        lblAnahtar.Text = kimlik is null ? "API anahtarı: yok"
            : kimlik.Kaynak == AnahtarKaynagi.Ayarlar ? "API anahtarı: kayıtlı" : "API anahtarı: ortam değişkeni";
        Text = (konusma.KaydedilmemisDegisiklikVar && !konusma.BosMu ? "*" : "") + konusma.Baslik + " – YMH219 Chatbot";

        bool bosta = !_servis.YanitBekleniyor;
        mnuKaydet.Enabled = tsbKaydet.Enabled = mnuFarkliKaydet.Enabled = bosta && !konusma.BosMu;
        mnuGecmisiTemizle.Enabled = tsbTemizle.Enabled = bosta && !konusma.BosMu;
    }

    private void OturumSatiri(int sira, string deger)
    {
        ListViewItem.ListViewSubItem hucre = lvOturum.Items[sira].SubItems[1];
        if (hucre.Text != deger) hucre.Text = deger;
    }

    private void CalisiyorGoster(bool calisiyor)
    {
        btnGonder.Enabled = mnuGonder.Enabled = !calisiyor;
        btnDurdur.Enabled = tsbDurdur.Enabled = mnuDurdur.Enabled = calisiyor;
        mnuYeniSohbet.Enabled = tsbYeni.Enabled = mnuAc.Enabled = tsbAc.Enabled = !calisiyor;
        pbIlerleme.Visible = calisiyor;
    }

    private void DurumYaz(string metin) => lblDurum.Text = metin;

    private string SohbetKlasoru()
    {
        try
        {
            Directory.CreateDirectory(_klasorler.SohbetKlasoru);
            return _klasorler.SohbetKlasoru;
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }
    }

    private bool Soru(string baslik, string metin) =>
        MessageBox.Show(this, metin, baslik, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private void Bilgi(string baslik, string metin) =>
        MessageBox.Show(this, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Information);

    private void Uyari(string baslik, string metin) =>
        MessageBox.Show(this, metin, baslik, MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
