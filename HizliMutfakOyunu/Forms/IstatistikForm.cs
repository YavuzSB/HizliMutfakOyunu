using System.Windows.Forms.DataVisualization.Charting;
using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Kullanıcının geçmiş skorlarını Chart grafiği ile gösteren ve liderlik tablosunu sunan form.
/// </summary>
public class IstatistikForm : Form
{
    private readonly Kullanici _kullanici;
    private readonly List<OyunSkoru> _kullaniciSkorlari;

    public IstatistikForm(Kullanici kullanici)
    {
        _kullanici = kullanici;
        _kullaniciSkorlari = Veritabani.KullaniciSkorlariniGetir(_kullanici.Id);

        Text = $"İstatistikler & Grafik - {_kullanici.KullaniciAdi}";
        Size = new Size(900, 650);
        WindowState = FormWindowState.Maximized;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 238, 228);
        Font = new Font("Segoe UI", 10F);

        var pnlIcerik = new Panel
        {
            Size = new Size(765, 520),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };

        var tabControl = new TabControl
        {
            Location = new Point(15, 15),
            Size = new Size(735, 445)
        };

        // Sekme 1: Grafik ve Kişisel Geçmiş
        var tabGrafik = new TabPage("Puan Grafiğim (Chart)");
        var chart = GrafikOlustur();
        tabGrafik.Controls.Add(chart);

        // Sekme 2: Liderlik Tablosu
        var tabLiderlik = new TabPage("Genel Liderlik Tablosu");
        var dgvLiderlik = TabloOlustur(Veritabani.LiderlikTablosuGetir());
        tabLiderlik.Controls.Add(dgvLiderlik);

        // Sekme 3: Kişisel Skor Geçmişi Tablosu
        var tabGecmis = new TabPage("Oyun Geçmişim");
        var dgvGecmis = TabloOlustur(_kullaniciSkorlari);
        tabGecmis.Controls.Add(dgvGecmis);

        tabControl.TabPages.AddRange(new[] { tabGrafik, tabLiderlik, tabGecmis });

        var btnCsvKaydet = new Button
        {
            Text = "Skorlarımı CSV Olarak Kaydet",
            Location = new Point(15, 470),
            Size = new Size(250, 38),
            BackColor = Color.FromArgb(41, 128, 185),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnCsvKaydet.FlatAppearance.BorderSize = 0;
        btnCsvKaydet.Click += BtnCsvKaydet_Click;

        var btnKapat = new Button
        {
            Text = "Kapat",
            Location = new Point(620, 470),
            Size = new Size(130, 38),
            BackColor = Color.FromArgb(127, 140, 141),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnKapat.FlatAppearance.BorderSize = 0;
        btnKapat.Click += (_, _) => Close();

        pnlIcerik.Controls.AddRange(new Control[] { tabControl, btnCsvKaydet, btnKapat });
        Controls.Add(pnlIcerik);

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;

        void Ortala()
        {
            pnlIcerik.Location = new Point(
                Math.Max(0, (ClientSize.Width - pnlIcerik.Width) / 2),
                Math.Max(0, (ClientSize.Height - pnlIcerik.Height) / 2));
        }

        Resize += (_, _) => Ortala();
        Load += (_, _) => Ortala();
    }

    private Chart GrafikOlustur()
    {
        var chart = new Chart
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White
        };

        var area = new ChartArea("AnaAlan")
        {
            BackColor = Color.FromArgb(250, 250, 250)
        };
        area.AxisX.Title = "Oyun Oturumları";
        area.AxisY.Title = "Puan / Adet";
        area.AxisX.Interval = 1;
        chart.ChartAreas.Add(area);

        chart.Legends.Add(new Legend("Aciklama") { Docking = Docking.Top });
        chart.Titles.Add(new Title($"{_kullanici.KullaniciAdi} - Oyun Performans Grafiği",
            Docking.Top, new Font("Segoe UI", 12F, FontStyle.Bold), Color.FromArgb(44, 62, 80)));

        var seriPuan = new Series("Puan")
        {
            ChartType = SeriesChartType.Column,
            Color = Color.FromArgb(41, 128, 185),
            IsValueShownAsLabel = true
        };

        var seriDogru = new Series("Doğru Sipariş")
        {
            ChartType = SeriesChartType.Line,
            BorderWidth = 3,
            Color = Color.FromArgb(39, 174, 96),
            MarkerStyle = MarkerStyle.Circle,
            MarkerSize = 8
        };

        if (_kullaniciSkorlari.Count == 0)
        {
            seriPuan.Points.AddXY("Henüz Oyun Yok", 0);
        }
        else
        {
            for (int i = 0; i < _kullaniciSkorlari.Count; i++)
            {
                string etiket = $"Oyun {i + 1}\n(Sv.{_kullaniciSkorlari[i].Seviye})";
                seriPuan.Points.AddXY(etiket, _kullaniciSkorlari[i].Puan);
                seriDogru.Points.AddXY(etiket, _kullaniciSkorlari[i].DogruSayisi);
            }
        }

        chart.Series.Add(seriPuan);
        chart.Series.Add(seriDogru);
        return chart;
    }

    private static DataGridView TabloOlustur(List<OyunSkoru> skorlar)
    {
        var dgv = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White,
            RowHeadersVisible = false
        };

        dgv.DataSource = skorlar.Select((s, index) => new
        {
            Sıra = index + 1,
            Oyuncu = s.KullaniciAdi,
            Seviye = s.Seviye,
            Puan = s.Puan,
            Doğru = s.DogruSayisi,
            Yanlış = s.YanlisSayisi,
            Tarih = s.Tarih
        }).ToList();

        return dgv;
    }

    private void BtnCsvKaydet_Click(object? sender, EventArgs e)
    {
        if (_kullaniciSkorlari.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak skor bulunamadı.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV Dosyası (*.csv)|*.csv",
            FileName = $"{_kullanici.KullaniciAdi}_istatistik.csv"
        };

        if (sfd.ShowDialog() == DialogResult.OK)
        {
            DosyaYardimcisi.SkorlariCsvKaydet(sfd.FileName, _kullaniciSkorlari);
            MessageBox.Show("İstatistikler CSV dosyasına kaydedildi!", "Başarılı",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
