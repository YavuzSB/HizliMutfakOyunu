using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Oyun kurallarını kurallar.txt dosyasından okuyup gösteren bilgi formu.
/// </summary>
public class HakkimdaForm : Form
{
    public HakkimdaForm()
    {
        Text = "Nasıl Oynanır? - Oyun Kuralları";
        Size = new Size(540, 390);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 10F);

        var lblBaslik = new Label
        {
            Text = "Hızlı Mutfak - Kurallar (kurallar.txt)",
            Location = new Point(20, 15),
            Size = new Size(485, 28),
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            ForeColor = Color.FromArgb(192, 57, 43)
        };

        var txtKurallar = new TextBox
        {
            Location = new Point(20, 52),
            Size = new Size(485, 235),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White,
            Text = DosyaYardimcisi.KurallariOku()
        };

        var btnTamam = new Button
        {
            Text = "Anladım",
            Location = new Point(195, 300),
            Size = new Size(135, 36),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTamam.FlatAppearance.BorderSize = 0;
        btnTamam.Click += (_, _) => Close();

        Controls.AddRange(new Control[] { lblBaslik, txtKurallar, btnTamam });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
    }
}
