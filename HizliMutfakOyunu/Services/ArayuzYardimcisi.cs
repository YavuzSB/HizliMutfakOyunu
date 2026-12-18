namespace HizliMutfakOyunu.Services;

/// <summary>
/// Formlarda buton oluşturmayı sadeleştiren küçük yardımcı sınıf.
/// </summary>
public static class ArayuzYardimcisi
{
    public static Button DoluButon(string yazi, Color renk, float fontBoyutu = 13F)
    {
        var btn = new Button
        {
            Text = yazi,
            Dock = DockStyle.Fill,
            Margin = new Padding(6),
            BackColor = renk,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", fontBoyutu, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }
}
