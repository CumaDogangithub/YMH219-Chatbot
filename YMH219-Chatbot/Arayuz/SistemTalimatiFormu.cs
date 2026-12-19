using YMH219_Chatbot.Modeller;

namespace YMH219_Chatbot.Arayuz;

/// <summary>
/// Botun rolünü belirleyen sistem talimatını seçme/düzenleme penceresi. Hazır bir rolün metni elle
/// değiştirilirse rol "Özel talimat" olur.
/// </summary>
public partial class SistemTalimatiFormu : Form
{
    private bool _guncelleniyor;

    public SistemTalimatiFormu(string rolAdi, string talimat)
    {
        InitializeComponent();
        _guncelleniyor = true;
        foreach (RolSablonu rol in RolSablonu.Hazirlar) cmbSablon.Items.Add(rol);
        cmbSablon.Items.Add(RolSablonu.OzelAd);
        RolSablonu? hazir = RolSablonu.Hazirlar.FirstOrDefault(r => r.Ad == rolAdi && r.Talimat == talimat);
        cmbSablon.SelectedItem = (object?)hazir ?? RolSablonu.OzelAd;
        txtTalimat.Text = talimat;
        _guncelleniyor = false;
        KarakterSayisiniGoster();
    }

    /// <summary>Seçilen rolün adı; metin hazır rollerden farklıysa "Özel talimat".</summary>
    public string RolAdi => cmbSablon.SelectedItem is RolSablonu rol ? rol.Ad : RolSablonu.OzelAd;

    public string Talimat => txtTalimat.Text.Trim();

    private void cmbSablon_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_guncelleniyor) return;
        if (cmbSablon.SelectedItem is RolSablonu rol)
        {
            _guncelleniyor = true;
            txtTalimat.Text = rol.Talimat;
            _guncelleniyor = false;
        }
        else
        {
            txtTalimat.Focus();
        }
        KarakterSayisiniGoster();
    }

    private void txtTalimat_TextChanged(object? sender, EventArgs e)
    {
        if (_guncelleniyor) return;
        if (cmbSablon.SelectedItem is RolSablonu rol && txtTalimat.Text.Trim() != rol.Talimat)
        {
            _guncelleniyor = true;
            cmbSablon.SelectedItem = RolSablonu.OzelAd;
            _guncelleniyor = false;
        }
        KarakterSayisiniGoster();
    }

    private void KarakterSayisiniGoster() => lblKarakter.Text = txtTalimat.TextLength + " karakter";
}
