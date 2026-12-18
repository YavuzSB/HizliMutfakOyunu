using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;
using Timer = System.Windows.Forms.Timer;

namespace HizliMutfakOyunu;

/// <summary>
/// Sipariş hazırlama oyununun oynandığı tam ekran oyun formu.
/// </summary>
public class OyunForm : Form
{
    private readonly Kullanici _kullanici;
    private readonly Random _rastgele = new();

    private readonly string[] _malzemeler =
    {
        "Ekmek", "Köfte", "Tavuk", "Peynir",
        "Domates", "Marul", "Turşu", "Sos"
    };

    private readonly Color[] _malzemeRenkleri =
    {
        Color.FromArgb(211, 160, 95),  // Ekmek
        Color.FromArgb(140, 74, 50),   // Köfte
        Color.FromArgb(230, 176, 110), // Tavuk
        Color.FromArgb(241, 196, 15),  // Peynir
        Color.FromArgb(231, 76, 60),   // Domates
        Color.FromArgb(46, 204, 113),  // Marul
        Color.FromArgb(39, 174, 96),   // Turşu
        Color.FromArgb(192, 57, 43)    // Sos
    };

    private int _seviye;
    private int _puan;
    private int _can = 3;
    private int _dogruSayisi;
    private int _yanlisSayisi;
    private int _kalanSaniye;
    private int _toplamSaniye;
    private bool _oyunBitti;

    private List<string> _istenenSiparis = new();
    private readonly List<string> _hazirlananTepsi = new();
    private readonly List<string> _siparisGecmisi = new();

    private readonly Label lblBilgi;
    private readonly Label lblSure;
    private readonly Label lblMesaj;
    private readonly ProgressBar pbSure;
    private readonly ListBox lstSiparis;
    private readonly ListBox lstTepsi;
    private readonly Timer oyunTimer;

    public OyunForm(Kullanici kullanici, int baslangicSeviyesi)
    {
        _kullanici = kullanici;
        _seviye = baslangicSeviyesi;

        Text = "Hızlı Mutfak - Mutfak Tezgahı";
        Size = new Size(1024, 700);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 12F);

        // Ana Tam Ekran Tablosu
        var anaDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(25, 18, 25, 18),
            RowCount = 6,
            ColumnCount = 1
        };
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 38));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        // 1. Üst Durum Çubuğu
        var pnlUst = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(44, 62, 80),
            Padding = new Padding(15, 0, 15, 0)
        };
        lblBilgi = new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlUst.Controls.Add(lblBilgi);

        // 2. Süre Çubuğu
        var sureDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1
        };
        sureDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
        sureDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        lblSure = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            ForeColor = Color.FromArgb(192, 57, 43),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pbSure = new ProgressBar
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(5, 7, 0, 7)
        };
        sureDuzen.Controls.Add(lblSure, 0, 0);
        sureDuzen.Controls.Add(pbSure, 1, 0);

        // 3. Sipariş ve Tepsi Listeleri (Yan Yana Tam Genişlik)
        var listeDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(0, 6, 0, 6)
        };
        listeDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listeDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        listeDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        listeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var lblSiparisBaslik = new Label
        {
            Text = "Müşteri Siparişi (Sırayla):",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold)
        };
        var lblTepsiBaslik = new Label
        {
            Text = "Senin Tepsin:",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold)
        };

        lstSiparis = new ListBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 10, 4),
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            BackColor = Color.FromArgb(255, 253, 235)
        };
        lstTepsi = new ListBox
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(10, 4, 0, 4),
            Font = new Font("Segoe UI", 15F),
            BackColor = Color.White
        };

        listeDuzen.Controls.Add(lblSiparisBaslik, 0, 0);
        listeDuzen.Controls.Add(lblTepsiBaslik, 1, 0);
        listeDuzen.Controls.Add(lstSiparis, 0, 1);
        listeDuzen.Controls.Add(lstTepsi, 1, 1);

        // 4. Malzeme Butonları (4x2 Izgara, Tüm Genişliği Doldurur)
        var grpMalzemeler = new GroupBox
        {
            Text = "Malzemeler (Tıklayarak Tepsiye Ekle)",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold),
            Padding = new Padding(10)
        };

        var malzemeDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 2
        };
        for (int c = 0; c < 4; c++) malzemeDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (int r = 0; r < 2; r++) malzemeDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        for (int i = 0; i < _malzemeler.Length; i++)
        {
            string malzemeAdi = _malzemeler[i];
            var btn = new Button
            {
                Text = malzemeAdi,
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                BackColor = _malzemeRenkleri[i],
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => MalzemeEkle(malzemeAdi);
            malzemeDuzen.Controls.Add(btn, i % 4, i / 4);
        }
        grpMalzemeler.Controls.Add(malzemeDuzen);

        // 5. Alt İşlem Butonları
        var aksiyonDuzen = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(0, 6, 0, 2)
        };
        aksiyonDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        aksiyonDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        aksiyonDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

        var btnTemizle = AltButonOlustur("Tepsiyi Temizle", Color.FromArgb(127, 140, 141));
        btnTemizle.Click += (_, _) => TepsiyiTemizle();

        var btnTeslimEt = AltButonOlustur("SİPARİŞİ TESLİM ET", Color.FromArgb(39, 174, 96));
        btnTeslimEt.Click += (_, _) => SiparisiTeslimEt();

        var btnBitir = AltButonOlustur("Oyunu Bitir", Color.FromArgb(192, 57, 43));
        btnBitir.Click += (_, _) => OyunuBitir();

        aksiyonDuzen.Controls.Add(btnTemizle, 0, 0);
        aksiyonDuzen.Controls.Add(btnTeslimEt, 1, 0);
        aksiyonDuzen.Controls.Add(btnBitir, 2, 0);

        // 6. Alt Mesaj
        lblMesaj = new Label
        {
            Text = "Siparişteki malzemeleri sırayla seçip teslim et!",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 12.5F, FontStyle.Italic),
            ForeColor = Color.FromArgb(44, 62, 80)
        };

        anaDuzen.Controls.Add(pnlUst, 0, 0);
        anaDuzen.Controls.Add(sureDuzen, 0, 1);
        anaDuzen.Controls.Add(listeDuzen, 0, 2);
        anaDuzen.Controls.Add(grpMalzemeler, 0, 3);
        anaDuzen.Controls.Add(aksiyonDuzen, 0, 4);
        anaDuzen.Controls.Add(lblMesaj, 0, 5);

        Controls.Add(anaDuzen);

        oyunTimer = new Timer { Interval = 1000 };
        oyunTimer.Tick += OyunTimer_Tick;

        FormClosing += (_, _) => oyunTimer.Stop();

        YeniSiparisOlustur();
        oyunTimer.Start();
    }

    private static Button AltButonOlustur(string yazi, Color renk)
    {
        var btn = new Button
        {
            Text = yazi,
            Dock = DockStyle.Fill,
            Margin = new Padding(6, 0, 6, 0),
            BackColor = renk,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 13F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btn.FlatAppearance.BorderSize = 0;
        return btn;
    }

    private void UstBilgiGuncelle()
    {
        string seviyeAdi = _seviye == 1 ? "Seviye 1 (Çırak)" : "Seviye 2 (Usta Şef)";
        string canMetni = new string('♥', Math.Max(0, _can));
        lblBilgi.Text = $"Şef: {_kullanici.KullaniciAdi}   |   {seviyeAdi}   |   Puan: {_puan}   |   Doğru: {_dogruSayisi}   |   Can: {canMetni}";
    }

    private void YeniSiparisOlustur()
    {
        int malzemeSayisi = _seviye == 1 ? 3 : 5;
        _toplamSaniye = _seviye == 1 ? 15 : 12;
        _kalanSaniye = _toplamSaniye;

        _istenenSiparis = new List<string> { "Ekmek" };
        for (int i = 1; i < malzemeSayisi; i++)
        {
            _istenenSiparis.Add(_malzemeler[_rastgele.Next(_malzemeler.Length)]);
        }

        lstSiparis.Items.Clear();
        for (int i = 0; i < _istenenSiparis.Count; i++)
        {
            lstSiparis.Items.Add($"{i + 1}. {_istenenSiparis[i]}");
        }

        TepsiyiTemizle();

        pbSure.Maximum = _toplamSaniye;
        pbSure.Value = _kalanSaniye;
        lblSure.Text = $"Kalan Süre: {_kalanSaniye} sn";
        UstBilgiGuncelle();
    }

    private void MalzemeEkle(string malzeme)
    {
        if (_oyunBitti) return;

        _hazirlananTepsi.Add(malzeme);
        lstTepsi.Items.Add($"{_hazirlananTepsi.Count}. {malzeme}");
    }

    private void TepsiyiTemizle()
    {
        _hazirlananTepsi.Clear();
        lstTepsi.Items.Clear();
    }

    private void SiparisiTeslimEt()
    {
        if (_oyunBitti) return;

        if (_istenenSiparis.SequenceEqual(_hazirlananTepsi))
        {
            int kazanilan = _seviye == 1 ? 10 : 20;
            _puan += kazanilan;
            _dogruSayisi++;
            _siparisGecmisi.Add($"[DOĞRU +{kazanilan}p] {string.Join(" + ", _istenenSiparis)}");

            lblMesaj.ForeColor = Color.FromArgb(39, 174, 96);
            lblMesaj.Text = $"Harika! Doğru sipariş (+{kazanilan} puan).";

            if (_seviye == 1 && _puan >= 50)
            {
                _seviye = 2;
                oyunTimer.Stop();
                MessageBox.Show("Tebrikler! 50 puana ulaştın ve Seviye 2 (Usta Şef) oldun!",
                    "Seviye Atladın", MessageBoxButtons.OK, MessageBoxIcon.Information);
                oyunTimer.Start();
            }

            YeniSiparisOlustur();
        }
        else
        {
            HataliSiparis("Yanlış veya eksik malzeme sırası!");
        }
    }

    private void HataliSiparis(string sebep)
    {
        _puan = Math.Max(0, _puan - 5);
        _yanlisSayisi++;
        _can--;
        _siparisGecmisi.Add($"[YANLIŞ -5p] {string.Join(" + ", _istenenSiparis)} ({sebep})");

        lblMesaj.ForeColor = Color.FromArgb(192, 57, 43);
        lblMesaj.Text = $"{sebep} (-5 puan, 1 can gitti)";

        if (_can <= 0)
        {
            OyunuBitir();
            return;
        }

        YeniSiparisOlustur();
    }

    private void OyunTimer_Tick(object? sender, EventArgs e)
    {
        if (_oyunBitti) return;

        _kalanSaniye--;
        if (_kalanSaniye >= 0)
        {
            pbSure.Value = _kalanSaniye;
            lblSure.Text = $"Kalan Süre: {_kalanSaniye} sn";
        }

        if (_kalanSaniye <= 0)
        {
            HataliSiparis("Süre doldu!");
        }
    }

    private void OyunuBitir()
    {
        if (_oyunBitti) return;
        _oyunBitti = true;
        oyunTimer.Stop();

        Veritabani.SkorKaydet(_kullanici.Id, _seviye, _puan, _dogruSayisi, _yanlisSayisi);

        DialogResult cevap = MessageBox.Show(
            $"Oyun Bitti!\n\nToplam Puan: {_puan}\nDoğru Sipariş: {_dogruSayisi}\nYanlış Sipariş: {_yanlisSayisi}\n\n" +
            "Skorunuz veritabanına kaydedildi.\nSipariş fişini (.txt) dosyası olarak kaydetmek ister misiniz?",
            "Oyun Sonu",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Information);

        if (cevap == DialogResult.Yes)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "Metin Dosyası (*.txt)|*.txt",
                FileName = $"siparis_fisi_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                DosyaYardimcisi.SiparisFisiKaydet(
                    sfd.FileName, _kullanici.KullaniciAdi, _seviye,
                    _puan, _dogruSayisi, _yanlisSayisi, _siparisGecmisi);
                MessageBox.Show("Sipariş fişi kaydedildi!", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        Close();
    }
}
