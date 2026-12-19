namespace YMH219_Chatbot.Arayuz.Denetimler;

/// <summary>
/// Mesaj yazma kutusu. Enter mesajı gönderir (<see cref="GonderIstendi"/> olayı), Shift+Enter yeni satır açar.
/// </summary>
public sealed class MesajKutusu : TextBox
{
    public MesajKutusu()
    {
        Multiline = true;
        AcceptsReturn = true;
        ScrollBars = ScrollBars.Vertical;
        WordWrap = true;
    }

    /// <summary>Kullanıcı Shift'e basmadan Enter'a bastığında tetiklenir.</summary>
    public event EventHandler? GonderIstendi;

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.Handled = true;
            e.SuppressKeyPress = true; // Enter karakteri kutuya yazılmasın
            GonderIstendi?.Invoke(this, EventArgs.Empty);
            return;
        }
        if (e.Control && e.KeyCode == Keys.A)
        {
            SelectAll();
            e.SuppressKeyPress = true;
            return;
        }
        base.OnKeyDown(e);
    }
}
