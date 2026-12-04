using System.Text;
using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraCharts;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>Ana pano: anlık göstergeler, grafikler ve yapay zeka öngörüleri.</summary>
    public partial class PanoModulu : ModulTemel
    {
        private readonly LimanAsistani _asistan = new();
        private bool _aiCalisiyor;

        public PanoModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.Ikonla(btnYenile, Ui.Ikon.Yenile);
            Ui.Ikonla(btnAiOzet, Ui.Ikon.YapayZeka);
            Ui.AiButonu(btnAiOzet);
            var palet = new Palette("Liman");
            foreach (var renk in Renk.Grafik) palet.Add(new PaletteEntry(renk));
            foreach (var c in new[] { chartDurum, chartBlok, chartHareket })
            {
                c.PaletteRepository.Add("Liman", palet);
                c.PaletteName = "Liman";
                c.BorderOptions.Visibility = DefaultBoolean.False;
                c.Legend.Visibility = DefaultBoolean.True;
                c.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
                c.Legend.AlignmentVertical = LegendAlignmentVertical.BottomOutside;
                c.Legend.Direction = LegendDirection.LeftToRight;
            }
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            var o = new PanoServisi().Ozet();

            kpiSaha.Deger = o.SahadakiKonteyner.ToString("N0");
            kpiSaha.AltBilgi = $"{o.SahadakiTeu:N0} TEU";
            kpiSaha.VurguRengi = Renk.Mavi;

            kpiDoluluk.Deger = $"%{o.SahaDolulukYuzde:0.#}";
            kpiDoluluk.VurguRengi = o.SahaDolulukYuzde < 70 ? Renk.Yesil : o.SahaDolulukYuzde < 85 ? Renk.Turuncu : Renk.Kirmizi;

            kpiGemi.Deger = o.RihtimdakiGemi.ToString();
            kpiGemi.AltBilgi = $"48 saat içinde {o.Beklenen48SaatGemi} gemi bekleniyor";
            kpiGemi.VurguRengi = Renk.Mor;

            kpiUyari.Deger = o.AcikUyari.ToString();
            kpiUyari.AltBilgi = $"{o.AcikKritikUyari} kritik uyarı";
            kpiUyari.AltBilgiVurgula(o.AcikKritikUyari > 0);
            kpiUyari.VurguRengi = o.AcikKritikUyari > 0 ? Renk.Kirmizi : Renk.Yesil;

            kpiHareket.Deger = o.BugunkuHareket.ToString("N0");
            kpiHareket.VurguRengi = Renk.Turkuaz;

            kpiBekleme.Deger = $"{o.OrtalamaBeklemeGun:0.#} gün";
            kpiBekleme.VurguRengi = Renk.Turuncu;

            kpiReefer.Deger = o.SogutmaliSahada.ToString();
            kpiReefer.VurguRengi = Color.FromArgb(0, 183, 195);

            int saat = DateTime.Now.Hour;
            bant.Baslik = (saat < 12 ? "Günaydın" : saat < 18 ? "İyi günler" : "İyi akşamlar") + ", Akıllı Liman Kontrol Merkezi";
            bant.AltBaslik = $"{DateTime.Now:dd MMMM yyyy, dddd}  •  {o.RihtimdakiGemi} gemi rıhtımda  •  saha %{o.SahaDolulukYuzde:0}";

            DurumGrafigi(o.DurumDagilimi);
            BlokGrafigi(o.BlokDoluluk);
            HareketGrafigi(o.Son7Gun);
            KuralOngoruleri();
            _ = AiDurumu();
        }

        private void DurumGrafigi(List<GrafikNoktasi> veri)
        {
            var s = new Series("Durum", ViewType.Doughnut)
            {
                ArgumentDataMember = nameof(GrafikNoktasi.Etiket),
                DataSource = veri,
                LabelsVisibility = DefaultBoolean.False,
            };
            s.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
            s.LegendTextPattern = "{A}: {V}  ({VP:P0})";
            var gorunum = (DoughnutSeriesView)s.View;
            gorunum.HoleRadiusPercent = 60;
            gorunum.TotalLabel.Visible = true;
            gorunum.TotalLabel.TextPattern = "{TV}";

            chartDurum.Series.Clear();
            chartDurum.Series.Add(s);
            // Göstergeyi sağa dikey al: halka daha büyük görünür
            chartDurum.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
            chartDurum.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
            chartDurum.Legend.Direction = LegendDirection.TopToBottom;
            Baslik(chartDurum, "Aktif Konteyner Durumları");
        }

        private void BlokGrafigi(List<GrafikNoktasi> veri)
        {
            var s = new Series("Doluluk %", ViewType.Bar)
            {
                ArgumentDataMember = nameof(GrafikNoktasi.Etiket),
                DataSource = veri,
                LabelsVisibility = DefaultBoolean.True,
            };
            s.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
            s.Label.TextPattern = "%{V:0}";
            ((BarSeriesView)s.View).ColorEach = true;

            chartBlok.Series.Clear();
            chartBlok.Series.Add(s);
            chartBlok.Legend.Visibility = DefaultBoolean.False;
            if (chartBlok.Diagram is XYDiagram d)
            {
                d.AxisY.WholeRange.Auto = false;
                d.AxisY.WholeRange.SetMinMaxValues(0, 100);
                d.AxisY.VisualRange.Auto = false;
                d.AxisY.VisualRange.SetMinMaxValues(0, 100);
                d.AxisX.Tickmarks.Visible = false;
            }
            Baslik(chartBlok, "Saha Blok Doluluk Oranları");
        }

        private void HareketGrafigi(List<GunlukHareket> veri)
        {
            chartHareket.Series.Clear();
            foreach (var seri in veri.Select(v => v.Seri).Distinct())
            {
                var noktalar = veri.Where(v => v.Seri == seri)
                    .Select(v => new GrafikNoktasi(v.Gun.ToString("dd.MM ddd"), v.Adet)).ToList();
                var s = new Series(seri, ViewType.Bar)
                {
                    ArgumentDataMember = nameof(GrafikNoktasi.Etiket),
                    DataSource = noktalar,
                    LabelsVisibility = DefaultBoolean.True,
                };
                s.ValueDataMembers.AddRange(nameof(GrafikNoktasi.Deger));
                chartHareket.Series.Add(s);
            }
            Baslik(chartHareket, "Son 7 Gün Konteyner Hareketleri");
        }

        private static void Baslik(ChartControl chart, string metin)
        {
            chart.Titles.Clear();
            chart.Titles.Add(new ChartTitle { Text = metin, Font = new Font("Segoe UI Semibold", 11f), Alignment = StringAlignment.Near });
        }

        /// <summary>Dil modeli gerektirmeyen, kural motoru + tahmin modelinden gelen hızlı öngörüler.</summary>
        private void KuralOngoruleri()
        {
            var sb = new StringBuilder();
            var uyarilar = new AnomaliServisi().Listele(false);
            var kritik = uyarilar.Where(u => u.Seviye == "Kritik").Take(4).ToList();
            sb.AppendLine("⚠ ÖNCELİKLİ UYARILAR");
            if (kritik.Count == 0) sb.AppendLine("   Kritik uyarı yok.");
            foreach (var u in kritik) sb.AppendLine($"   • {u.Baslik}");
            sb.AppendLine();

            sb.AppendLine("⛴ GEMİ GECİKME RİSKLERİ (tahmin modeli)");
            var riskli = new GemiServisi().ZiyaretleriListele(false)
                .Where(z => z.GecikmeRiski >= 50).OrderByDescending(z => z.GecikmeRiski).Take(4).ToList();
            if (riskli.Count == 0) sb.AppendLine("   Yüksek riskli gemi yok.");
            foreach (var z in riskli)
                sb.AppendLine($"   • {z.Gemi} ({z.Durum}) — risk %{z.GecikmeRiski}, ≈{z.TahminiGecikmeSaat} sa. {z.RiskAciklama}");
            sb.AppendLine();
            sb.AppendLine("Ayrıntılı değerlendirme için aşağıdaki düğmeyle yapay zekadan durum özeti isteyebilirsiniz.");
            memoAi.Text = sb.ToString();

            // Banttaki tek cümlelik öngörü: en kritik uyarı + en riskli gemi
            var parcalar = new List<string>();
            if (kritik.Count > 0) parcalar.Add($"{uyarilar.Count(u => u.Seviye == "Kritik")} kritik uyarı var; öncelik: {kritik[0].Baslik}.");
            if (riskli.Count > 0) parcalar.Add($"{riskli[0].Gemi} için gecikme riski %{riskli[0].GecikmeRiski} (≈{riskli[0].TahminiGecikmeSaat} sa).");
            if (parcalar.Count == 0) parcalar.Add("Operasyon normal seyrediyor; kritik risk tespit edilmedi.");
            bant.AiMetni = string.Join(" ", parcalar);
        }

        private async Task AiDurumu()
        {
            var (calisiyor, modeller, _) = await _asistan.DurumAsync();
            bool modelVar = modeller.Any(m => m.StartsWith(OllamaIstemcisi.Model, StringComparison.OrdinalIgnoreCase));
            kpiAi.Deger = !calisiyor ? "Kapalı" : modelVar ? "Hazır" : "Model yok";
            kpiAi.AltBilgi = calisiyor ? OllamaIstemcisi.Model : "Ollama çalışmıyor";
            kpiAi.VurguRengi = calisiyor && modelVar ? Renk.Yesil : Renk.Turuncu;
            kpiAi.AltBilgiVurgula(!(calisiyor && modelVar));
        }

        private async void btnAiOzet_Click(object sender, EventArgs e)
        {
            if (_aiCalisiyor) return;
            _aiCalisiyor = true;
            btnAiOzet.Enabled = false;
            btnAiOzet.Text = "Yapay zeka düşünüyor...";
            try
            {
                var yanit = await _asistan.SorAsync(
                    "Limanın şu anki durumunu yöneticiye 6-8 maddede özetle. En kritik 3 riski ve her biri için önerilen aksiyonu belirt.");
                memoAi.Text = yanit.Replace("\n", Environment.NewLine);
                _asistan.GecmisiTemizle();
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
            finally
            {
                _aiCalisiyor = false;
                btnAiOzet.Enabled = true;
                btnAiOzet.Text = "AI ile Durum Özeti Üret";
            }
        }

        private void btnYenile_Click(object sender, EventArgs e) => Yenile();
        private void kpiSaha_Click(object sender, EventArgs e) => Gezin("konteyner");
        private void kpiDoluluk_Click(object sender, EventArgs e) => Gezin("saha");
        private void kpiGemi_Click(object sender, EventArgs e) => Gezin("gemi");
        private void kpiUyari_Click(object sender, EventArgs e) => Gezin("uyari");
        private void kpiAi_Click(object sender, EventArgs e) => Gezin("asistan");
    }
}
