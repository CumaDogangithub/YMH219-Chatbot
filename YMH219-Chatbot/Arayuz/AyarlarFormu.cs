using YMH219_Chatbot.Modeller;
using YMH219_Chatbot.Ortak;
using YMH219_Chatbot.Servisler;

namespace YMH219_Chatbot.Arayuz;

/// <summary>
/// API anahtarı, çalışma alanı, en fazla yanıt uzunluğu ve bağlam sınırı ayarları. Anahtar, "Bağlantıyı Sına"
/// düğmesiyle kaydedilmeden önce denenebilir.
/// </summary>
public partial class AyarlarFormu : Form
{
    private readonly ISohbetIstemcisi _istemci;
    private readonly IKimlikDeposu _kimlikler;
    private readonly SohbetAyarlari _ayarlar;
    private CancellationTokenSource? _sinama;

    public AyarlarFormu(ISohbetIstemcisi istemci, IKimlikDeposu kimlikler, SohbetAyarlari ayarlar)
    {
        InitializeComponent();
        _istemci = istemci;
        _kimlikler = kimlikler;
        _ayarlar = ayarlar.Kopya();

        nudMaksToken.Minimum = SohbetAyarlari.EnAzToken;
        nudMaksToken.Maximum = SohbetAyarlari.EnFazlaToken;
        nudMaksToken.Value = Math.Clamp(_ayarlar.MaksimumToken, SohbetAyarlari.EnAzToken, SohbetAyarlari.EnFazlaToken);
        nudBaglam.Maximum = SohbetAyarlari.EnFazlaBaglamSiniri;
        nudBaglam.Value = Math.Clamp(_ayarlar.BaglamMesajSiniri, 0, SohbetAyarlari.EnFazlaBaglamSiniri);

        ApiKimlikBilgisi? mevcut = _kimlikler.Oku();
        if (mevcut?.Kaynak == AnahtarKaynagi.Ayarlar)
        {
            txtAnahtar.Text = mevcut.Anahtar;
            txtCalismaAlani.Text = mevcut.CalismaAlani ?? "";
        }
        KaynakBilgisiniGoster(mevcut);
    }

    /// <summary>Tamam'a basıldıktan sonra geçerli olan ayarlar.</summary>
    public SohbetAyarlari Ayarlar => _ayarlar.Kopya();

    /// <summary>Kayıtlı anahtar bu pencerede değiştirildi ya da silindi mi?</summary>
    public bool AnahtarDegisti { get; private set; }

    private void chkGoster_CheckedChanged(object? sender, EventArgs e) => txtAnahtar.UseSystemPasswordChar = !chkGoster.Checked;

    private async void btnSina_Click(object? sender, EventArgs e)
    {
        string anahtar = txtAnahtar.Text.Trim();
        ApiKimlikBilgisi? kimlik = anahtar.Length > 0
            ? new ApiKimlikBilgisi(anahtar, BosIseNull(txtCalismaAlani.Text), AnahtarKaynagi.Ayarlar)
            : _kimlikler.Oku();
        if (kimlik is null)
        {
            SonucYaz("Önce bir API anahtarı girin.", basarili: false);
            txtAnahtar.Focus();
            return;
        }

        CancellationTokenSource sinama = new(TimeSpan.FromSeconds(30));
        _sinama = sinama;
        btnSina.Enabled = false;
        SonucYaz("Bağlantı sınanıyor…", basarili: null);
        try
        {
            IReadOnlyList<ModelBilgisi> modeller = await _istemci.ModelleriGetirAsync(kimlik, sinama.Token);
            SonucYaz($"Bağlantı başarılı: {modeller.Count} model kullanılabilir.", basarili: true);
        }
        catch (SohbetHatasi hata)
        {
            SonucYaz(hata.Message, basarili: false);
        }
        catch (OperationCanceledException)
        {
            SonucYaz("Sınama zaman aşımına uğradı ya da iptal edildi.", basarili: false);
        }
        finally
        {
            _sinama = null;
            sinama.Dispose();
            if (!IsDisposed) btnSina.Enabled = true;
        }
    }

    private void btnTamam_Click(object? sender, EventArgs e)
    {
        string anahtar = txtAnahtar.Text.Trim();
        string? calismaAlani = BosIseNull(txtCalismaAlani.Text);
        ApiKimlikBilgisi? mevcut = _kimlikler.Oku();

        try
        {
            if (anahtar.Length > 0)
            {
                if (!anahtar.StartsWith("sk-ant-", StringComparison.Ordinal)
                    && MessageBox.Show(this, "Girilen değer bir Claude API anahtarına benzemiyor (anahtarlar \"sk-ant-\" ile başlar).\n\nYine de kaydedilsin mi?",
                                       "API anahtarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                {
                    txtAnahtar.Focus();
                    return;
                }

                bool ayni = mevcut is { Kaynak: AnahtarKaynagi.Ayarlar } && mevcut.Anahtar == anahtar && mevcut.CalismaAlani == calismaAlani;
                if (!ayni)
                {
                    _kimlikler.Kaydet(anahtar, calismaAlani);
                    AnahtarDegisti = true;
                }
            }
            else if (mevcut?.Kaynak == AnahtarKaynagi.Ayarlar
                     && MessageBox.Show(this, "API anahtarı kutusu boş bırakıldı. Kayıtlı anahtar silinsin mi?", "API anahtarı",
                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _kimlikler.Sil();
                AnahtarDegisti = true;
            }
        }
        catch (SohbetHatasi hata)
        {
            MessageBox.Show(this, hata.Message + "\n\n" + hata.Ayrinti, "API anahtarı", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _ayarlar.MaksimumToken = (int)nudMaksToken.Value;
        _ayarlar.BaglamMesajSiniri = (int)nudBaglam.Value;
        _ayarlar.Duzelt();
        DialogResult = DialogResult.OK;
    }

    private void btnAnahtariSil_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "Kayıtlı API anahtarı bu bilgisayardan silinsin mi?", "Anahtarı sil",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        try
        {
            _kimlikler.Sil();
        }
        catch (SohbetHatasi hata)
        {
            SonucYaz(hata.Message, basarili: false);
            return;
        }
        AnahtarDegisti = true;
        txtAnahtar.Clear();
        txtCalismaAlani.Clear();
        KaynakBilgisiniGoster(_kimlikler.Oku()); // ortam değişkeni hâlâ tanımlı olabilir
        SonucYaz("Kayıtlı anahtar silindi.", basarili: null);
    }

    private void AyarlarFormu_FormClosing(object? sender, FormClosingEventArgs e) => _sinama?.Cancel();

    private void KaynakBilgisiniGoster(ApiKimlikBilgisi? mevcut)
    {
        lblKaynak.Text = mevcut switch
        {
            null => "Henüz bir anahtar girilmedi.",
            { Kaynak: AnahtarKaynagi.Ayarlar } => "Kayıtlı anahtar: " + mevcut.Maskeli,
            _ => $"Şu an ANTHROPIC_API_KEY ortam değişkenindeki anahtar kullanılıyor ({mevcut.Maskeli}). Buraya girilen anahtar ondan önce gelir.",
        };
        btnAnahtariSil.Enabled = mevcut?.Kaynak == AnahtarKaynagi.Ayarlar;
    }

    /// <param name="basarili">true: yeşil, false: kırmızı, null: gri (bilgi) yazı.</param>
    private void SonucYaz(string metin, bool? basarili)
    {
        if (IsDisposed) return;
        lblSinama.ForeColor = basarili switch
        {
            true => Color.FromArgb(0, 120, 40),
            false => Color.FromArgb(176, 0, 32),
            null => SystemColors.GrayText,
        };
        lblSinama.Text = metin;
    }

    private static string? BosIseNull(string metin) => string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
