using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Menü çubuğu, seviye seçimi ve diğer formlara geçişi sağlayan tam ekran ana menü formu.
/// </summary>
public class AnaMenuForm : Form
{
    private readonly Kullanici _aktifKullanici;
    private readonly RadioButton rbSeviye1;
    private readonly RadioButton rbSeviye2;
    private readonly Label lblOzet;

    public AnaMenuForm(Kullanici kullanici)
    {
        _aktifKullanici = kullanici;

        Text = $"Hızlı Mutfak - Ana Menü ({_aktifKullanici.KullaniciAdi})";
        Size = new Size(1024, 700);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 12F);

        // 1. Menü Çubuğu (MenuStrip)
        var menuStrip = new MenuStrip { Font = new Font("Segoe UI", 11F) };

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
        mnuTamEkran.Click += (_, _) =>
        {
            WindowState = WindowState == FormWindowState.Maximized
                ? FormWindowState.Normal
                : FormWindowState.Maximized;
        };
        gorunumMenu.DropDownItems.Add(mnuTamEkran);

        var yardimMenu = new ToolStripMenuItem("Yardım");
        var mnuKurallar = new ToolStripMenuItem("Nasıl Oynanır? (Kurallar)");
        mnuKurallar.Click += (_, _) => KurallariAc();
        yardimMenu.DropDownItems.Add(mnuKurallar);

        menuStrip.Items.AddRange(new ToolStripItem[] { oyunMenu, raporMenu, gorunumMenu, yardimMenu });
        MainMenuStrip = menuStrip;

        // Tüm ekranı dolduran düzen tablosu
        var duzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(40, 25, 40, 35),
            RowCount = 4,
            ColumnCount = 1
        };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 95));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 30));

        // Üst Başlık Paneli
        var pnlBaslik = new Panel { Dock = DockStyle.Fill };
        var lblHosgeldin = new Label
        {
            Text = $"Hoş Geldin, Şef {_aktifKullanici.KullaniciAdi}!",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Dock = DockStyle.Top,
            Height = 48
        };
        lblOzet = new Label
        {
            Dock = DockStyle.Top,
            Height = 34,
            Font = new Font("Segoe UI", 12.5F),
            ForeColor = Color.FromArgb(100, 100, 100)
        };
        pnlBaslik.Controls.AddRange(new Control[] { lblOzet, lblHosgeldin });

        // Seviye Seçim Kutusu
        var grpSeviye = new GroupBox
        {
            Text = "Başlangıç Seviyesi Seçin",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            Padding = new Padding(20)
        };

        var seviyeDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1
        };
        seviyeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        seviyeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        rbSeviye1 = new RadioButton
        {
            Text = "Seviye 1 - Çırak (3 malzemeli sipariş, 15 sn süre, +10 puan)",
            Dock = DockStyle.Fill,
            Checked = true,
            Font = new Font("Segoe UI", 12.5F)
        };

        rbSeviye2 = new RadioButton
        {
            Text = "Seviye 2 - Usta Şef (5 malzemeli sipariş, 12 sn süre, +20 puan)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12.5F)
        };

        seviyeDuzen.Controls.Add(rbSeviye1, 0, 0);
        seviyeDuzen.Controls.Add(rbSeviye2, 0, 1);
        grpSeviye.Controls.Add(seviyeDuzen);

        // Büyük Butonlar (Üst Sıra)
        var butonSatir1 = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 10, 0, 5)
        };
        butonSatir1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonSatir1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnOyna = ButonOlustur("OYUNA BAŞLA", Color.FromArgb(39, 174, 96), 16F);
        btnOyna.Click += (_, _) => OyunuBaslat(rbSeviye1.Checked ? 1 : 2);

        var btnIstatistik = ButonOlustur("İstatistik & Grafik", Color.FromArgb(41, 128, 185), 14F);
        btnIstatistik.Click += (_, _) => IstatistikAc();

        butonSatir1.Controls.Add(btnOyna, 0, 0);
        butonSatir1.Controls.Add(btnIstatistik, 1, 0);

        // Alt Butonlar (Alt Sıra)
        var butonSatir2 = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Padding = new Padding(0, 5, 0, 0)
        };
        butonSatir2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        butonSatir2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnKurallar = ButonOlustur("Oyun Kuralları", Color.FromArgb(230, 126, 34), 13F);
        btnKurallar.Click += (_, _) => KurallariAc();

        var btnCikis = ButonOlustur("Çıkış Yap", Color.FromArgb(192, 57, 43), 13F);
        btnCikis.Click += (_, _) => Close();

        butonSatir2.Controls.Add(btnKurallar, 0, 0);
        butonSatir2.Controls.Add(btnCikis, 1, 0);

        duzen.Controls.Add(pnlBaslik, 0, 0);
        duzen.Controls.Add(grpSeviye, 0, 1);
        duzen.Controls.Add(butonSatir1, 0, 2);
        duzen.Controls.Add(butonSatir2, 0, 3);

        Controls.Add(duzen);
        Controls.Add(menuStrip);

        OzetGuncelle();
    }

    private static Button ButonOlustur(string yazi, Color renk, float fontBoyutu)
    {
        var btn = new Button
        {
            Text = yazi,
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            BackColor = renk,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", fontBoyutu, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void OzetGuncelle()
    {
        var skorlar = Veritabani.KullaniciSkorlariniGetir(_aktifKullanici.Id);
        int enYuksek = skorlar.Count > 0 ? skorlar.Max(s => s.Puan) : 0;
        lblOzet.Text = $"Toplam Oyun: {skorlar.Count}   |   En Yüksek Puanın: {enYuksek}";
    }

    private void OyunuBaslat(int seviye)
    {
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
