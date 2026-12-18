using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Kullanıcı giriş ve kayıt işlemlerinin yapıldığı başlangıç formu.
/// </summary>
public class GirisForm : Form
{
    private readonly Panel pnlKart;
    private readonly TextBox txtKullaniciAdi;
    private readonly TextBox txtSifre;
    private readonly Button btnGiris;
    private readonly Button btnKayit;
    private readonly Label lblDurum;

    public GirisForm()
    {
        Text = "Hızlı Mutfak - Giriş ve Kayıt";
        Size = new Size(900, 650);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 238, 228);
        Font = new Font("Segoe UI", 10F);

        pnlKart = new Panel
        {
            Size = new Size(420, 340),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblBaslik = new Label
        {
            Text = "HIZLI MUTFAK\nSipariş Ustası",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(192, 57, 43),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 18),
            Size = new Size(375, 62)
        };

        var lblAd = new Label
        {
            Text = "Kullanıcı Adı:",
            Location = new Point(45, 96),
            Size = new Size(120, 24)
        };

        txtKullaniciAdi = new TextBox
        {
            Location = new Point(45, 122),
            Size = new Size(325, 28)
        };

        var lblSifre = new Label
        {
            Text = "Şifre:",
            Location = new Point(45, 158),
            Size = new Size(120, 24)
        };

        txtSifre = new TextBox
        {
            Location = new Point(45, 184),
            Size = new Size(325, 28),
            UseSystemPasswordChar = true
        };

        btnGiris = new Button
        {
            Text = "Giriş Yap",
            Location = new Point(45, 230),
            Size = new Size(155, 38),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnGiris.FlatAppearance.BorderSize = 0;
        btnGiris.Click += BtnGiris_Click;

        btnKayit = new Button
        {
            Text = "Kayıt Ol",
            Location = new Point(215, 230),
            Size = new Size(155, 38),
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKayit.FlatAppearance.BorderSize = 0;
        btnKayit.Click += BtnKayit_Click;

        lblDurum = new Label
        {
            Text = "",
            Location = new Point(30, 282),
            Size = new Size(355, 32),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(192, 57, 43),
            Font = new Font("Segoe UI", 9F, FontStyle.Italic)
        };

        AcceptButton = btnGiris;

        pnlKart.Controls.AddRange(new Control[]
        {
            lblBaslik, lblAd, txtKullaniciAdi, lblSifre, txtSifre, btnGiris, btnKayit, lblDurum
        });
        Controls.Add(pnlKart);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Resize += (_, _) => Ortala();
        Load += (_, _) => Ortala();
    }

    private void Ortala()
    {
        pnlKart.Location = new Point(
            Math.Max(0, (ClientSize.Width - pnlKart.Width) / 2),
            Math.Max(0, (ClientSize.Height - pnlKart.Height) / 2));
    }

    private void BtnGiris_Click(object? sender, EventArgs e)
    {
        Kullanici? kullanici = Veritabani.GirisYap(txtKullaniciAdi.Text, txtSifre.Text);
        if (kullanici is null)
        {
            lblDurum.ForeColor = Color.FromArgb(192, 57, 43);
            lblDurum.Text = "Kullanıcı adı veya şifre hatalı!";
            return;
        }

        // Giriş başarılı: kullanıcı bilgisini AnaMenuForm'a aktarıyoruz.
        var anaMenu = new AnaMenuForm(kullanici);
        anaMenu.FormClosed += (_, _) => Close();
        Hide();
        anaMenu.Show();
    }

    private void BtnKayit_Click(object? sender, EventArgs e)
    {
        bool basarili = Veritabani.KayitOl(txtKullaniciAdi.Text, txtSifre.Text, out string mesaj);
        lblDurum.ForeColor = basarili
            ? Color.FromArgb(39, 174, 96)
            : Color.FromArgb(192, 57, 43);
        lblDurum.Text = mesaj;
    }
}
