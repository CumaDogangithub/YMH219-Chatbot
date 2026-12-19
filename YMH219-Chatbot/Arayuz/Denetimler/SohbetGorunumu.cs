using System.Diagnostics;
using System.Text;
using YMH219_Chatbot.Bicimlendirme;
using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;

namespace YMH219_Chatbot.Arayuz.Denetimler;

/// <summary>
/// Sohbet dökümünü gösteren salt okunur zengin metin kutusu. Her mesajı bir başlık (Siz / Claude ve saat)
/// ve gövde olarak yazar. Claude'un yanıtı gelirken parça parça eklenir; yanıt tamamlanınca Markdown
/// biçimiyle (başlık, liste, kod bloğu, tablo) yeniden yazılır.
/// </summary>
public sealed class SohbetGorunumu : RichTextBox
{
    private static readonly Color KullaniciRengi = Color.FromArgb(0, 84, 147);
    private static readonly Color ClaudeRengi = Color.FromArgb(166, 77, 18);
    private static readonly Color HataRengi = Color.FromArgb(176, 0, 32);
    private static readonly Color KodRengi = Color.FromArgb(150, 35, 60);
    private static readonly Color KodArkaPlanRengi = Color.FromArgb(240, 240, 240);
    private static readonly Color BaglantiRengi = Color.FromArgb(0, 102, 204);

    private readonly StringBuilder _akanMetin = new();
    private Font? _govde, _kalin, _italik, _kucuk, _baslik1, _baslik2, _kod, _kodKalin;
    private int _yanitBaslangici = -1;    // akış sürerken yanıt gövdesinin metindeki başlangıç konumu
    private int _yerTutucuBaslangici = -1; // "yanıt bekleniyor…" yazısının konumu
    private int _yerTutucuUzunlugu;

    public SohbetGorunumu()
    {
        ReadOnly = true;
        BackColor = SystemColors.Window;
        HideSelection = false;
        DetectUrls = true;
        ScrollBars = RichTextBoxScrollBars.Vertical;
        Font = new Font("Segoe UI", 10F);
        ContextMenuStrip = BaglamMenusuOlustur();
        YaziTipleriniOlustur();
    }

    /// <summary>Şu anda akış hâlinde bir yanıt yazılıyor mu?</summary>
    public bool YanitYaziliyor => _yanitBaslangici >= 0;

    /// <summary>Yazılmakta olan yanıtın şimdiye kadar gelen bir metni var mı?</summary>
    public bool YanitMetniVar => _akanMetin.Length > 0;

    public void BilgiEkle(string metin)
    {
        BolumAc();
        Yaz(metin.TrimEnd() + "\n", _italik!, SystemColors.GrayText);
        SonaKaydir();
    }

    public void KullaniciMesajiEkle(string metin, DateTime zaman)
    {
        BolumAc();
        BaslikYaz("Siz", KullaniciRengi, zaman);
        Yaz(metin.TrimEnd() + "\n", _govde!, ForeColor);
        SonaKaydir();
    }

    public void AsistanMesajiEkle(string metin, DateTime zaman)
    {
        BolumAc();
        BaslikYaz("Claude", ClaudeRengi, zaman);
        MarkdownYaz(metin);
        Yaz("\n", _govde!, ForeColor);
        SonaKaydir();
    }

    /// <summary>Kayıtlı bir sohbet açıldığında mesajları sırayla yeniden yazmak için.</summary>
    public void MesajEkle(SohbetMesaji mesaj)
    {
        if (mesaj.Rol == MesajRolu.Kullanici) KullaniciMesajiEkle(mesaj.Metin, mesaj.Zaman);
        else AsistanMesajiEkle(mesaj.Metin, mesaj.Zaman);
    }

    /// <summary>Claude'un yanıtı için başlığı yazar ve gelecek parçalara yer açar.</summary>
    public void YanitBaslat(DateTime zaman)
    {
        if (YanitYaziliyor) YanitiYarimBirak("— Yanıt yarıda kaldı. —");
        BolumAc();
        BaslikYaz("Claude", ClaudeRengi, zaman);
        _yanitBaslangici = TextLength;
        _akanMetin.Clear();
        YerTutucuYaz("yanıt bekleniyor…");
        SonaKaydir();
    }

    public void DusunuyorGoster() => BeklemeYazisiniDegistir("düşünüyor…");

    public void BeklemeYazisiniDegistir(string metin)
    {
        if (YanitYaziliyor && _akanMetin.Length == 0) YerTutucuYaz(metin);
    }

    /// <summary>Akıştan gelen yeni parçayı yanıtın sonuna ekler.</summary>
    public void YanitParcasiEkle(string parca)
    {
        if (!YanitYaziliyor) return;
        YerTutucuyuSil();
        _akanMetin.Append(parca);
        Yaz(parca, _govde!, ForeColor);
        SonaKaydir();
    }

    /// <summary>Yanıt tamamlandı: ham metin kaldırılır ve Markdown biçimiyle yeniden yazılır.</summary>
    public void YanitiBitir(string tamMetin, string? not = null)
    {
        if (!YanitYaziliyor) return;
        AraligiSil(_yanitBaslangici, TextLength - _yanitBaslangici);
        MarkdownYaz(tamMetin);
        Yaz("\n", _govde!, ForeColor);
        if (not is not null) Yaz(not + "\n", _italik!, SystemColors.GrayText);
        YanitDurumunuSifirla();
        SonaKaydir();
    }

    /// <summary>Yanıt durduruldu ya da hata nedeniyle yarıda kaldı: gelen kısım biçimlenir, altına not yazılır.</summary>
    public void YanitiYarimBirak(string not)
    {
        if (!YanitYaziliyor) return;
        string kismi = _akanMetin.ToString().Trim();
        AraligiSil(_yanitBaslangici, TextLength - _yanitBaslangici);
        if (kismi.Length > 0)
        {
            MarkdownYaz(kismi);
            Yaz("\n", _govde!, ForeColor);
        }
        Yaz(not + "\n", _italik!, SystemColors.GrayText);
        YanitDurumunuSifirla();
        SonaKaydir();
    }

    public void HataEkle(string mesaj, string? ayrinti)
    {
        BolumAc();
        Yaz("Hata: ", _kalin!, HataRengi);
        Yaz(mesaj.TrimEnd() + "\n", _govde!, HataRengi);
        if (!string.IsNullOrWhiteSpace(ayrinti)) Yaz(ayrinti!.TrimEnd() + "\n", _kucuk!, SystemColors.GrayText);
        SonaKaydir();
    }

    public void Temizle()
    {
        Clear();
        YanitDurumunuSifirla();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        YaziTipleriniOlustur();
    }

    protected override void OnLinkClicked(LinkClickedEventArgs e)
    {
        base.OnLinkClicked(e);
        // Yanıttaki bağlantılar yalnızca http/https ise varsayılan tarayıcıda açılır.
        if (Uri.TryCreate(e.LinkText, UriKind.Absolute, out Uri? adres) && (adres.Scheme == Uri.UriSchemeHttp || adres.Scheme == Uri.UriSchemeHttps))
        {
            try
            {
                Process.Start(new ProcessStartInfo(adres.AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                // Tarayıcı açılamazsa sessizce geçilir.
            }
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            YaziTipleriniBirak();
            ContextMenuStrip?.Dispose();
        }
        base.Dispose(disposing);
    }

    // ------------------------------------------------------------------ yazma yardımcıları

    /// <summary>Metni sona ekler, ardından yalnızca eklenen aralığı seçip biçimini (yazı tipi, renk) uygular.</summary>
    private void Yaz(string metin, Font yaziTipi, Color renk, Color? arkaPlan = null)
    {
        if (metin.Length == 0) return;
        int baslangic = TextLength;
        Select(baslangic, 0);
        SelectedText = metin;
        Select(baslangic, TextLength - baslangic);
        SelectionFont = yaziTipi;
        SelectionColor = renk;
        SelectionBackColor = arkaPlan ?? BackColor;
        Select(TextLength, 0);
    }

    private void BaslikYaz(string kim, Color renk, DateTime zaman)
    {
        Yaz(kim, _kalin!, renk);
        Yaz("  " + TurkceBicim.Saat(zaman) + "\n", _kucuk!, SystemColors.GrayText);
    }

    /// <summary>Yeni bir mesajdan önce bir boş satır bırakır.</summary>
    private void BolumAc()
    {
        if (TextLength == 0) return;
        string son = SonKarakterler(4);
        if (son.EndsWith("\n\n")) return;
        Yaz(son.EndsWith("\n") ? "\n" : "\n\n", _govde!, ForeColor);
    }

    private string SonKarakterler(int adet)
    {
        string metin = Text;
        return metin.Substring(Math.Max(0, metin.Length - adet)).Replace("\r", "");
    }

    private void SonaKaydir()
    {
        SelectionStart = TextLength;
        SelectionLength = 0;
        ScrollToCaret();
    }

    private void AraligiSil(int baslangic, int uzunluk)
    {
        if (uzunluk <= 0) return;
        Select(baslangic, uzunluk);
        SelectedText = "";
    }

    private void YerTutucuYaz(string metin)
    {
        YerTutucuyuSil();
        _yerTutucuBaslangici = TextLength;
        Yaz(metin + "\n", _italik!, SystemColors.GrayText);
        _yerTutucuUzunlugu = TextLength - _yerTutucuBaslangici;
        SonaKaydir();
    }

    private void YerTutucuyuSil()
    {
        if (_yerTutucuUzunlugu == 0) return;
        AraligiSil(_yerTutucuBaslangici, _yerTutucuUzunlugu);
        _yerTutucuBaslangici = -1;
        _yerTutucuUzunlugu = 0;
    }

    private void YanitDurumunuSifirla()
    {
        _yanitBaslangici = -1;
        _yerTutucuBaslangici = -1;
        _yerTutucuUzunlugu = 0;
        _akanMetin.Clear();
    }

    // ------------------------------------------------------------------ Markdown

    private void MarkdownYaz(string metin)
    {
        IReadOnlyList<MetinBlogu> bloklar = MarkdownCozumleyici.Cozumle(metin);
        for (int i = 0; i < bloklar.Count; i++)
        {
            MetinBlogu blok = bloklar[i];
            switch (blok)
            {
                case Paragraf paragraf:
                    SatirIciYaz(paragraf.Parcalar, _govde!);
                    break;
                case Baslik baslik:
                    SatirIciYaz(baslik.Parcalar, baslik.Duzey <= 2 ? _baslik1! : _baslik2!);
                    break;
                case MaddeOgesi madde:
                    Yaz(new string(' ', 3 + madde.Girinti * 4) + madde.Isaret + " ", madde.Isaret == "•" ? _kalin! : _govde!, ForeColor);
                    SatirIciYaz(madde.Parcalar, _govde!);
                    break;
                case KodBlogu kod:
                    KodBloguYaz(kod);
                    break;
                case Alinti alinti:
                    Yaz("│ ", _govde!, SystemColors.GrayText);
                    SatirIciYaz(alinti.Parcalar, _italik!);
                    break;
                case Tablo tablo:
                    TabloYaz(tablo);
                    break;
                case Ayirici:
                    Yaz(new string('─', 40), _govde!, SystemColors.GrayText);
                    break;
            }

            // Bloklar arasına boş satır konur; art arda gelen liste öğeleri ise bitişik durur.
            if (i + 1 < bloklar.Count)
                Yaz(blok is MaddeOgesi && bloklar[i + 1] is MaddeOgesi ? "\n" : "\n\n", _govde!, ForeColor);
        }
    }

    private void SatirIciYaz(IReadOnlyList<SatirIciParca> parcalar, Font temel)
    {
        foreach (SatirIciParca parca in parcalar)
        {
            switch (parca.Bicim)
            {
                case SatirIciBicim.Kalin:
                    Yaz(parca.Metin, temel.Bold ? temel : _kalin!, ForeColor);
                    break;
                case SatirIciBicim.Italik:
                    Yaz(parca.Metin, _italik!, ForeColor);
                    break;
                case SatirIciBicim.Kod:
                    Yaz(parca.Metin, _kod!, KodRengi, KodArkaPlanRengi);
                    break;
                case SatirIciBicim.Baglanti:
                    Yaz(parca.Metin, _govde!, BaglantiRengi);
                    break;
                default:
                    Yaz(parca.Metin, temel, ForeColor);
                    break;
            }
        }
    }

    private void KodBloguYaz(KodBlogu kod)
    {
        // Satırlar aynı genişliğe tamamlanır; böylece gri arka plan düzgün bir kutu gibi görünür.
        string[] satirlar = kod.Kod.Split('\n');
        int genislik = Math.Min(satirlar.Max(s => s.TrimEnd().Length), 110);
        for (int i = 0; i < satirlar.Length; i++)
        {
            Yaz(" " + satirlar[i].TrimEnd().PadRight(genislik) + " ", _kod!, ForeColor, KodArkaPlanRengi);
            if (i < satirlar.Length - 1) Yaz("\n", _kod!, ForeColor);
        }
    }

    private void TabloYaz(Tablo tablo)
    {
        int sutunSayisi = tablo.Satirlar.Max(s => s.Count);
        int[] genislik = new int[sutunSayisi];
        foreach (IReadOnlyList<string> satir in tablo.Satirlar)
            for (int j = 0; j < satir.Count; j++) genislik[j] = Math.Max(genislik[j], satir[j].Length);

        for (int i = 0; i < tablo.Satirlar.Count; i++)
        {
            IReadOnlyList<string> satir = tablo.Satirlar[i];
            string metin = string.Join(" │ ", Enumerable.Range(0, sutunSayisi).Select(j => (j < satir.Count ? satir[j] : "").PadRight(genislik[j])));
            Yaz(metin.TrimEnd(), i == 0 ? _kodKalin! : _kod!, ForeColor);
            if (i == 0) Yaz("\n" + string.Join("─┼─", genislik.Select(g => new string('─', g))), _kod!, SystemColors.GrayText);
            if (i < tablo.Satirlar.Count - 1) Yaz("\n", _kod!, ForeColor);
        }
    }

    // ------------------------------------------------------------------ yazı tipleri ve menü

    private void YaziTipleriniOlustur()
    {
        YaziTipleriniBirak();
        Font temel = Font;
        _govde = new Font(temel, FontStyle.Regular);
        _kalin = new Font(temel, FontStyle.Bold);
        _italik = new Font(temel, FontStyle.Italic);
        _kucuk = new Font(temel.FontFamily, temel.Size * 0.85f);
        _baslik1 = new Font(temel.FontFamily, temel.Size * 1.2f, FontStyle.Bold);
        _baslik2 = new Font(temel.FontFamily, temel.Size * 1.05f, FontStyle.Bold);
        _kod = KodYaziTipi(temel.Size * 0.95f, FontStyle.Regular);
        _kodKalin = KodYaziTipi(temel.Size * 0.95f, FontStyle.Bold);
    }

    private void YaziTipleriniBirak()
    {
        foreach (Font? yaziTipi in new[] { _govde, _kalin, _italik, _kucuk, _baslik1, _baslik2, _kod, _kodKalin })
            yaziTipi?.Dispose();
    }

    /// <summary>Kod için eş aralıklı yazı tipi: Consolas yoksa sistemin eş aralıklı yazı tipi.</summary>
    private static Font KodYaziTipi(float boyut, FontStyle stil)
    {
        Font consolas = new("Consolas", boyut, stil);
        if (consolas.Name == "Consolas") return consolas;
        consolas.Dispose();
        return new Font(FontFamily.GenericMonospace, boyut, stil);
    }

    private ContextMenuStrip BaglamMenusuOlustur()
    {
        ContextMenuStrip menu = new();
        ToolStripMenuItem kopyala = new("&Kopyala", null, (_, _) => Copy()) { ShortcutKeyDisplayString = "Ctrl+C" };
        ToolStripMenuItem tumunuSec = new("&Tümünü Seç", null, (_, _) => SelectAll()) { ShortcutKeyDisplayString = "Ctrl+A" };
        menu.Items.AddRange(new ToolStripItem[] { kopyala, tumunuSec });
        menu.Opening += (_, _) => kopyala.Enabled = SelectionLength > 0;
        return menu;
    }
}
