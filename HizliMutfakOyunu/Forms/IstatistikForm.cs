using System.Windows.Forms.DataVisualization.Charting;
using HizliMutfakOyunu.Models;
using HizliMutfakOyunu.Services;

namespace HizliMutfakOyunu;

/// <summary>
/// Geçmiş skorları Chart grafiği ve liderlik tablosu ile gösteren form.
/// </summary>
public class IstatistikForm : Form
{
    private readonly Kullanici _kullanici;
    private readonly List<OyunSkoru> _skorlar;

    public IstatistikForm(Kullanici kullanici)
    {
        _kullanici = kullanici;
        _skorlar = Veritabani.KullaniciSkorlariniGetir(_kullanici.Id);

        Text = $"İstatistikler & Grafik - {_kullanici.KullaniciAdi}";
        WindowState = FormWindowState.Maximized;
        BackColor = Color.FromArgb(250, 246, 240);
        Font = new Font("Segoe UI", 12F);

        var anaDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(25, 18, 25, 18), RowCount = 2 };
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        anaDuzen.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

        var tabControl = new TabControl { Dock = DockStyle.Fill };
        var tabGrafik = new TabPage("Puan Grafiğim (Chart)");
        tabGrafik.Controls.Add(GrafikOlustur());

        var tabLiderlik = new TabPage("Genel Liderlik Tablosu");
        tabLiderlik.Controls.Add(TabloOlustur(Veritabani.LiderlikTablosuGetir()));

        var tabGecmis = new TabPage("Oyun Geçmişim");
        tabGecmis.Controls.Add(TabloOlustur(_skorlar));
        tabControl.TabPages.AddRange(new[] { tabGrafik, tabLiderlik, tabGecmis });

        var altDuzen = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(0, 6, 0, 0) };
        altDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        altDuzen.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        var btnCsvKaydet = ArayuzYardimcisi.DoluButon("Skorlarımı CSV Olarak Kaydet", Color.FromArgb(41, 128, 185), 12F);
        btnCsvKaydet.Click += BtnCsvKaydet_Click;
        var btnKapat = ArayuzYardimcisi.DoluButon("Kapat", Color.FromArgb(127, 140, 141), 12F);
        btnKapat.Click += (_, _) => Close();

        altDuzen.Controls.Add(btnCsvKaydet, 0, 0);
        altDuzen.Controls.Add(btnKapat, 1, 0);

        anaDuzen.Controls.Add(tabControl, 0, 0);
        anaDuzen.Controls.Add(altDuzen, 0, 1);
        Controls.Add(anaDuzen);
    }

    private Chart GrafikOlustur()
    {
        var chart = new Chart { Dock = DockStyle.Fill, BackColor = Color.White };
        var area = new ChartArea("AnaAlan") { BackColor = Color.FromArgb(250, 250, 250) };
        area.AxisX.Title = "Oyun Oturumları";
        area.AxisY.Title = "Puan / Adet";
        area.AxisX.Interval = 1;
        chart.ChartAreas.Add(area);

        chart.Legends.Add(new Legend("Aciklama") { Docking = Docking.Top });
        chart.Titles.Add(new Title($"{_kullanici.KullaniciAdi} - Oyun Performans Grafiği", Docking.Top, new Font("Segoe UI", 15F, FontStyle.Bold), Color.FromArgb(44, 62, 80)));

        var seriPuan = new Series("Puan") { ChartType = SeriesChartType.Column, Color = Color.FromArgb(41, 128, 185), IsValueShownAsLabel = true };
        var seriDogru = new Series("Doğru Sipariş") { ChartType = SeriesChartType.Line, BorderWidth = 3, Color = Color.FromArgb(39, 174, 96), MarkerStyle = MarkerStyle.Circle, MarkerSize = 8 };

        if (_skorlar.Count == 0)
            seriPuan.Points.AddXY("Henüz Oyun Yok", 0);
        else
            for (int i = 0; i < _skorlar.Count; i++)
            {
                string etiket = $"Oyun {i + 1} (Sv.{_skorlar[i].Seviye})";
                seriPuan.Points.AddXY(etiket, _skorlar[i].Puan);
                seriDogru.Points.AddXY(etiket, _skorlar[i].DogruSayisi);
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
            RowHeadersVisible = false,
            Font = new Font("Segoe UI", 11F)
        };

        dgv.DataSource = skorlar.Select((s, i) => new
        {
            Sıra = i + 1, Oyuncu = s.KullaniciAdi, Seviye = s.Seviye,
            Puan = s.Puan, Doğru = s.DogruSayisi, Yanlış = s.YanlisSayisi, Tarih = s.Tarih
        }).ToList();
        return dgv;
    }

    private void BtnCsvKaydet_Click(object? sender, EventArgs e)
    {
        if (_skorlar.Count == 0)
        {
            MessageBox.Show("Dışa aktarılacak skor bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var sfd = new SaveFileDialog { Filter = "CSV Dosyası (*.csv)|*.csv", FileName = $"{_kullanici.KullaniciAdi}_istatistik.csv" };
        if (sfd.ShowDialog() == DialogResult.OK)
        {
            DosyaYardimcisi.SkorlariCsvKaydet(sfd.FileName, _skorlar);
            MessageBox.Show("İstatistikler CSV dosyasına kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
