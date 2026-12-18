using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Kullanıcı giriş ve kayıt işlemlerinin yapıldığı başlangıç formu.
/// </summary>
public class GirisForm : Form
{
    private readonly TextBox txtKullaniciAdi;
    private readonly TextBox txtSifre;
    private readonly Button btnGiris;
    private readonly Button btnKayit;
    private readonly Label lblDurum;

    public GirisForm()
    {
        Text = "Hızlı Mutfak - Giriş ve Kayıt";
        Size = new Size(420, 360);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 10F);

        var lblBaslik = new Label
        {
            Text = "HIZLI MUTFAK\nSipariş Ustası",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(192, 57, 43),
            TextAlign = ContentAlignment.MiddleCenter,
            Location = new Point(20, 18),
            Size = new Size(365, 62)
        };

        var lblAd = new Label
        {
            Text = "Kullanıcı Adı:",
            Location = new Point(45, 98),
            Size = new Size(120, 24)
        };

        txtKullaniciAdi = new TextBox
        {
            Location = new Point(45, 124),
            Size = new Size(315, 28)
        };

        var lblSifre = new Label
        {
            Text = "Şifre:",
            Location = new Point(45, 160),
            Size = new Size(120, 24)
        };

        txtSifre = new TextBox
        {
            Location = new Point(45, 186),
            Size = new Size(315, 28),
            UseSystemPasswordChar = true
        };

        btnGiris = new Button
        {
            Text = "Giriş Yap",
            Location = new Point(45, 232),
            Size = new Size(150, 38),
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
            Location = new Point(210, 232),
            Size = new Size(150, 38),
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
            Size = new Size(345, 32),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(192, 57, 43),
            Font = new Font("Segoe UI", 9F, FontStyle.Italic)
        };

        AcceptButton = btnGiris;

        Controls.AddRange(new Control[]
        {
            lblBaslik, lblAd, txtKullaniciAdi, lblSifre, txtSifre, btnGiris, btnKayit, lblDurum
        });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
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
