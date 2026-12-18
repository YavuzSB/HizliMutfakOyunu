using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Menü çubuğu, seviye seçimi ve diğer formlara geçişi sağlayan ana menü formu.
/// </summary>
public class AnaMenuForm : Form
{
    private readonly Kullanici _aktifKullanici;
    private readonly Panel pnlIcerik;
    private readonly MenuStrip menuStrip;
    private readonly RadioButton rbSeviye1;
    private readonly RadioButton rbSeviye2;
    private readonly Label lblOzet;

    public AnaMenuForm(Kullanici kullanici)
    {
        _aktifKullanici = kullanici;

        Text = $"Hızlı Mutfak - Ana Menü ({_aktifKullanici.KullaniciAdi})";
        Size = new Size(900, 650);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 238, 228);
        Font = new Font("Segoe UI", 10F);

        // 1. Menü Çubuğu (MenuStrip)
        menuStrip = new MenuStrip();

        var oyunMenu = new ToolStripMenuItem("Oyun");
        var mnuSeviye1 = new ToolStripMenuItem("Seviye 1 (Çırak) Başlat");
        var mnuSeviye2 = new ToolStripMenuItem("Seviye 2 (Usta Şef) Başlat");
        var mnuCikis = new ToolStripMenuItem("Çıkış");
        mnuSeviye1.Click += (_, _) => OyunuBaslat(1);
        mnuSeviye2.Click += (_, _) => OyunuBaslat(2);
        mnuCikis.Click += (_, _) => Close();
        oyunMenu.DropDownItems.AddRange(new ToolStripItem[]
        {
            mnuSeviye1, mnuSeviye2, new ToolStripSeparator(), mnuCikis
        });

        var raporMenu = new ToolStripMenuItem("Raporlar");
        var mnuIstatistik = new ToolStripMenuItem("İstatistikler ve Grafik (Chart)");
        var mnuCsvAktar = new ToolStripMenuItem("Skorlarımı CSV Olarak Kaydet");
        mnuIstatistik.Click += (_, _) => IstatistikAc();
        mnuCsvAktar.Click += (_, _) => SkorlariCsvAktar();
        raporMenu.DropDownItems.AddRange(new ToolStripItem[] { mnuIstatistik, mnuCsvAktar });

        var gorunumMenu = new ToolStripMenuItem("Görünüm");
        var mnuTamEkran = new ToolStripMenuItem("Tam Ekran / Pencere Modu");
        mnuTamEkran.Click += (_, _) => TamEkranDegistir();
        gorunumMenu.DropDownItems.Add(mnuTamEkran);

        var yardimMenu = new ToolStripMenuItem("Yardım");
        var mnuKurallar = new ToolStripMenuItem("Nasıl Oynanır? (Kurallar)");
        mnuKurallar.Click += (_, _) => KurallariAc();
        yardimMenu.DropDownItems.Add(mnuKurallar);

        menuStrip.Items.AddRange(new ToolStripItem[] { oyunMenu, raporMenu, gorunumMenu, yardimMenu });
        MainMenuStrip = menuStrip;

        // İçerik Kartı
        pnlIcerik = new Panel
        {
            Size = new Size(545, 390),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        // 2. Karşılama ve Özet Bilgisi
        var lblHosgeldin = new Label
        {
            Text = $"Hoş Geldin, Şef {_aktifKullanici.KullaniciAdi}!",
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Location = new Point(30, 22),
            Size = new Size(485, 36)
        };

        lblOzet = new Label
        {
            Location = new Point(30, 62),
            Size = new Size(485, 26),
            ForeColor = Color.FromArgb(100, 100, 100)
        };

        // 3. Seviye Seçim Kutusu
        var grpSeviye = new GroupBox
        {
            Text = "Başlangıç Seviyesi Seçin",
            Location = new Point(30, 100),
            Size = new Size(485, 110),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        rbSeviye1 = new RadioButton
        {
            Text = "Seviye 1 - Çırak (3 malzemeli sipariş, 15 sn süre, +10 puan)",
            Location = new Point(18, 32),
            Size = new Size(455, 28),
            Checked = true,
            Font = new Font("Segoe UI", 9.5F)
        };

        rbSeviye2 = new RadioButton
        {
            Text = "Seviye 2 - Usta Şef (5 malzemeli sipariş, 12 sn süre, +20 puan)",
            Location = new Point(18, 66),
            Size = new Size(455, 28),
            Font = new Font("Segoe UI", 9.5F)
        };

        grpSeviye.Controls.AddRange(new Control[] { rbSeviye1, rbSeviye2 });

        // 4. Ana Butonlar
        var btnOyna = new Button
        {
            Text = "OYUNA BAŞLA",
            Location = new Point(30, 232),
            Size = new Size(235, 52),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnOyna.FlatAppearance.BorderSize = 0;
        btnOyna.Click += (_, _) => OyunuBaslat(rbSeviye1.Checked ? 1 : 2);

        var btnIstatistik = new Button
        {
            Text = "İstatistik & Grafik",
            Location = new Point(280, 232),
            Size = new Size(235, 52),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnIstatistik.FlatAppearance.BorderSize = 0;
        btnIstatistik.Click += (_, _) => IstatistikAc();

        var btnKurallar = new Button
        {
            Text = "Oyun Kuralları",
            Location = new Point(30, 298),
            Size = new Size(235, 36),
            BackColor = Color.FromArgb(230, 126, 34),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnKurallar.FlatAppearance.BorderSize = 0;
        btnKurallar.Click += (_, _) => KurallariAc();

        var btnCikis = new Button
        {
            Text = "Çıkış Yap",
            Location = new Point(280, 298),
            Size = new Size(235, 36),
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnCikis.FlatAppearance.BorderSize = 0;
        btnCikis.Click += (_, _) => Close();

        pnlIcerik.Controls.AddRange(new Control[]
        {
            lblHosgeldin, lblOzet, grpSeviye,
            btnOyna, btnIstatistik, btnKurallar, btnCikis
        });

        Controls.AddRange(new Control[] { menuStrip, pnlIcerik });

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Resize += (_, _) => Ortala();
        Load += (_, _) => Ortala();

        OzetGuncelle();
    }

    private void Ortala()
    {
        int ustBosluk = menuStrip.Height;
        pnlIcerik.Location = new Point(
            Math.Max(0, (ClientSize.Width - pnlIcerik.Width) / 2),
            Math.Max(ustBosluk, ustBosluk + (ClientSize.Height - ustBosluk - pnlIcerik.Height) / 2));
    }

    private void TamEkranDegistir()
    {
        WindowState = WindowState == FormWindowState.Maximized
            ? FormWindowState.Normal
            : FormWindowState.Maximized;
    }

    private void OzetGuncelle()
    {
        var skorlar = Veritabani.KullaniciSkorlariniGetir(_aktifKullanici.Id);
        int enYuksek = skorlar.Count > 0 ? skorlar.Max(s => s.Puan) : 0;
        lblOzet.Text = $"Toplam Oyun: {skorlar.Count}   |   En Yüksek Puanın: {enYuksek}";
    }

    private void OyunuBaslat(int seviye)
    {
        // Seçilen seviye ve kullanıcı bilgisini OyunForm'a gönderiyoruz.
        using var oyunForm = new OyunForm(_aktifKullanici, seviye);
        Hide();
        oyunForm.ShowDialog();
        Show();
        OzetGuncelle();
    }

    private void IstatistikAc()
    {
        using var istatistikForm = new IstatistikForm(_aktifKullanici);
        istatistikForm.ShowDialog();
    }

    private void KurallariAc()
    {
        using var hakkimdaForm = new HakkimdaForm();
        hakkimdaForm.ShowDialog();
    }

    private void SkorlariCsvAktar()
    {
        var skorlar = Veritabani.KullaniciSkorlariniGetir(_aktifKullanici.Id);
        if (skorlar.Count == 0)
        {
            MessageBox.Show("Henüz kaydedilmiş bir skorunuz yok.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV Dosyası (*.csv)|*.csv",
            FileName = $"{_aktifKullanici.KullaniciAdi}_skorlar.csv"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            DosyaYardimcisi.SkorlariCsvKaydet(sfd.FileName, skorlar);
            MessageBox.Show("Skorlarınız CSV olarak kaydedildi!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
