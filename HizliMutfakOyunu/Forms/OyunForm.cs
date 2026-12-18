using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;
using Timer = System.Windows.Forms.Timer;

namespace HizliMutfakOyunu;

/// <summary>
/// Sipariş hazırlama oyununun oynandığı ana oyun formu.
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

    private readonly Panel pnlIcerik;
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
        Size = new Size(900, 650);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.FromArgb(245, 238, 228);
        Font = new Font("Segoe UI", 10F);

        pnlIcerik = new Panel
        {
            Size = new Size(745, 520),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        // Üst Durum Paneli
        var pnlUst = new Panel
        {
            Location = new Point(15, 12),
            Size = new Size(715, 50),
            BackColor = Color.FromArgb(44, 62, 80)
        };

        lblBilgi = new Label
        {
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Location = new Point(12, 12),
            Size = new Size(690, 26),
            TextAlign = ContentAlignment.MiddleLeft
        };
        pnlUst.Controls.Add(lblBilgi);

        // Süre Çubuğu
        lblSure = new Label
        {
            Location = new Point(15, 70),
            Size = new Size(160, 24),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(192, 57, 43)
        };

        pbSure = new ProgressBar
        {
            Location = new Point(180, 72),
            Size = new Size(550, 22)
        };

        // Sol: Müşteri Siparişi
        var lblSiparisBaslik = new Label
        {
            Text = "Müşteri Siparişi (Sırayla):",
            Location = new Point(15, 108),
            Size = new Size(340, 24),
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
        };

        lstSiparis = new ListBox
        {
            Location = new Point(15, 136),
            Size = new Size(340, 145),
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            BackColor = Color.FromArgb(255, 253, 235)
        };

        // Sağ: Senin Tepsin
        var lblTepsiBaslik = new Label
        {
            Text = "Senin Tepsin:",
            Location = new Point(390, 108),
            Size = new Size(340, 24),
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
        };

        lstTepsi = new ListBox
        {
            Location = new Point(390, 136),
            Size = new Size(340, 145),
            Font = new Font("Segoe UI", 11F),
            BackColor = Color.White
        };

        // Malzeme Butonları Grubu
        var grpMalzemeler = new GroupBox
        {
            Text = "Malzemeler (Tıklayarak Tepsiye Ekle)",
            Location = new Point(15, 292),
            Size = new Size(715, 125),
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };

        for (int i = 0; i < _malzemeler.Length; i++)
        {
            string malzemeAdi = _malzemeler[i];
            int sutun = i % 4;
            int satir = i / 4;

            var btn = new Button
            {
                Text = malzemeAdi,
                Location = new Point(18 + sutun * 172, 28 + satir * 46),
                Size = new Size(160, 38),
                BackColor = _malzemeRenkleri[i],
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += (_, _) => MalzemeEkle(malzemeAdi);
            grpMalzemeler.Controls.Add(btn);
        }

        // Alt Aksiyon Butonları
        var btnTemizle = new Button
        {
            Text = "Tepsiyi Temizle",
            Location = new Point(15, 430),
            Size = new Size(170, 42),
            BackColor = Color.FromArgb(127, 140, 141),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.Click += (_, _) => TepsiyiTemizle();

        var btnTeslimEt = new Button
        {
            Text = "SİPARİŞİ TESLİM ET",
            Location = new Point(200, 430),
            Size = new Size(340, 42),
            BackColor = Color.FromArgb(39, 174, 96),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnTeslimEt.FlatAppearance.BorderSize = 0;
        btnTeslimEt.Click += (_, _) => SiparisiTeslimEt();

        var btnBitir = new Button
        {
            Text = "Oyunu Bitir",
            Location = new Point(555, 430),
            Size = new Size(175, 42),
            BackColor = Color.FromArgb(192, 57, 43),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnBitir.FlatAppearance.BorderSize = 0;
        btnBitir.Click += (_, _) => OyunuBitir();

        lblMesaj = new Label
        {
            Text = "Siparişteki malzemeleri sırayla seçip teslim et!",
            Location = new Point(15, 482),
            Size = new Size(715, 28),
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 10F, FontStyle.Italic),
            ForeColor = Color.FromArgb(44, 62, 80)
        };

        oyunTimer = new Timer { Interval = 1000 };
        oyunTimer.Tick += OyunTimer_Tick;

        pnlIcerik.Controls.AddRange(new Control[]
        {
            pnlUst, lblSure, pbSure, lblSiparisBaslik, lstSiparis,
            lblTepsiBaslik, lstTepsi, grpMalzemeler,
            btnTemizle, btnTeslimEt, btnBitir, lblMesaj
        });
        Controls.Add(pnlIcerik);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        Resize += (_, _) => Ortala();
        Load += (_, _) => Ortala();
        FormClosing += (_, _) => oyunTimer.Stop();

        YeniSiparisOlustur();
        oyunTimer.Start();
    }

    private void Ortala()
    {
        pnlIcerik.Location = new Point(
            Math.Max(0, (ClientSize.Width - pnlIcerik.Width) / 2),
            Math.Max(0, (ClientSize.Height - pnlIcerik.Height) / 2));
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

            // Seviye 1'den Seviye 2'ye otomatik geçiş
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
