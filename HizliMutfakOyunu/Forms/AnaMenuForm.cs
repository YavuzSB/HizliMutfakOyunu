using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Menü çubuğu, seviye seçimi ve diğer formlara geçişi sağlayan ana menü formu.
/// </summary>
public class AnaMenuForm : Form
{
    private readonly Kullanici _kullanici;
    private readonly RadioButton rbSeviye1;
    private readonly RadioButton rbSeviye2;
    private readonly Label lblOzet;

    public AnaMenuForm(Kullanici kullanici)
    {
        _kullanici = kullanici;

        Text = $"Hızlı Mutfak - Ana Menü ({_kullanici.KullaniciAdi})";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 12F);

        // Menü Çubuğu (MenuStrip)
        var menuStrip = MenuOlustur();
        MainMenuStrip = menuStrip;

        // Tam ekran düzen tablosu
        var duzen = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(40, 20, 40, 30), RowCount = 4 };
        duzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 90));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
        duzen.RowStyles.Add(new RowStyle(SizeType.Percent, 30));

        // Başlık ve Özet
        var pnlBaslik = new Panel { Dock = DockStyle.Fill };
        var lblHosgeldin = new Label
        {
            Text = $"Hoş Geldin, Şef {_kullanici.KullaniciAdi}!",
            Font = new Font("Segoe UI", 22F, FontStyle.Bold),
            ForeColor = Color.FromArgb(44, 62, 80),
            Dock = DockStyle.Top,
            Height = 46
        };
        lblOzet = new Label { Dock = DockStyle.Top, Height = 32, ForeColor = Color.DimGray };
        pnlBaslik.Controls.AddRange(new Control[] { lblOzet, lblHosgeldin });

        // Seviye Seçimi
        var grpSeviye = new GroupBox { Text = "Başlangıç Seviyesi", Dock = DockStyle.Fill, Padding = new Padding(20) };
        var seviyeDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2 };
        seviyeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        seviyeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        rbSeviye1 = new RadioButton { Text = "Seviye 1 - Çırak (3 malzeme, 15 sn, +10 puan)", Dock = DockStyle.Fill, Checked = true };
        rbSeviye2 = new RadioButton { Text = "Seviye 2 - Usta Şef (5 malzeme, 12 sn, +20 puan)", Dock = DockStyle.Fill };
        seviyeDuzen.Controls.Add(rbSeviye1, 0, 0);
        seviyeDuzen.Controls.Add(rbSeviye2, 0, 1);
        grpSeviye.Controls.Add(seviyeDuzen);

        // Butonlar
        var ustButonlar = IkiSutunPanel();
        var btnOyna = ArayuzYardimcisi.DoluButon("OYUNA BAŞLA", Color.FromArgb(39, 174, 96), 16F);
        btnOyna.Click += (_, _) => OyunuBaslat(rbSeviye1.Checked ? 1 : 2);
        var btnIstatistik = ArayuzYardimcisi.DoluButon("İstatistik & Grafik", Color.FromArgb(41, 128, 185), 14F);
        btnIstatistik.Click += (_, _) => new IstatistikForm(_kullanici).ShowDialog();
        ustButonlar.Controls.Add(btnOyna, 0, 0);
        ustButonlar.Controls.Add(btnIstatistik, 1, 0);

        var altButonlar = IkiSutunPanel();
        var btnKurallar = ArayuzYardimcisi.DoluButon("Oyun Kuralları", Color.FromArgb(230, 126, 34));
        btnKurallar.Click += (_, _) => new HakkimdaForm().ShowDialog();
        var btnCikis = ArayuzYardimcisi.DoluButon("Çıkış Yap", Color.FromArgb(192, 57, 43));
        btnCikis.Click += (_, _) => Close();
        altButonlar.Controls.Add(btnKurallar, 0, 0);
        altButonlar.Controls.Add(btnCikis, 1, 0);

        duzen.Controls.Add(pnlBaslik, 0, 0);
        duzen.Controls.Add(grpSeviye, 0, 1);
        duzen.Controls.Add(ustButonlar, 0, 2);
        duzen.Controls.Add(altButonlar, 0, 3);

        Controls.Add(duzen);
        Controls.Add(menuStrip);
        OzetGuncelle();
    }

    private MenuStrip MenuOlustur()
    {
        var menu = new MenuStrip { Font = new Font("Segoe UI", 11F) };

        var oyunMenu = new ToolStripMenuItem("Oyun");
        oyunMenu.DropDownItems.Add("Seviye 1 (Çırak) Başlat", null, (_, _) => OyunuBaslat(1));
        oyunMenu.DropDownItems.Add("Seviye 2 (Usta Şef) Başlat", null, (_, _) => OyunuBaslat(2));
        oyunMenu.DropDownItems.Add(new ToolStripSeparator());
        oyunMenu.DropDownItems.Add("Çıkış", null, (_, _) => Close());

        var raporMenu = new ToolStripMenuItem("Raporlar");
        raporMenu.DropDownItems.Add("İstatistikler ve Grafik (Chart)", null, (_, _) => new IstatistikForm(_kullanici).ShowDialog());
        raporMenu.DropDownItems.Add("Skorlarımı CSV Olarak Kaydet", null, (_, _) => SkorlariCsvAktar());

        var gorunumMenu = new ToolStripMenuItem("Görünüm");
        gorunumMenu.DropDownItems.Add("Tam Ekran / Pencere Modu", null, (_, _) =>
            WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized);

        var yardimMenu = new ToolStripMenuItem("Yardım");
        yardimMenu.DropDownItems.Add("Nasıl Oynanır?", null, (_, _) => new HakkimdaForm().ShowDialog());

        menu.Items.AddRange(new ToolStripItem[] { oyunMenu, raporMenu, gorunumMenu, yardimMenu });
        return menu;
    }

    private static TableLayoutPanel IkiSutunPanel()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2 };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        return panel;
    }

    private void OzetGuncelle()
    {
        var skorlar = Veritabani.KullaniciSkorlariniGetir(_kullanici.Id);
        int enYuksek = skorlar.Count > 0 ? skorlar.Max(s => s.Puan) : 0;
        lblOzet.Text = $"Toplam Oyun: {skorlar.Count}   |   En Yüksek Puanın: {enYuksek}";
    }

    private void OyunuBaslat(int seviye)
    {
        using var oyunForm = new OyunForm(_kullanici, seviye);
        Hide();
        oyunForm.ShowDialog();
        Show();
        OzetGuncelle();
    }

    private void SkorlariCsvAktar()
    {
        var skorlar = Veritabani.KullaniciSkorlariniGetir(_kullanici.Id);
        if (skorlar.Count == 0)
        {
            MessageBox.Show("Henüz kaydedilmiş bir skorunuz yok.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = $"{_kullanici.KullaniciAdi}_skorlar.csv" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            DosyaYardimcisi.SkorlariCsvKaydet(sfd.FileName, skorlar);
            MessageBox.Show("Skorlarınız CSV olarak kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
