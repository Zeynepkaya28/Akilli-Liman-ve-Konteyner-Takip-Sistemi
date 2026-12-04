using AkilliLiman.Core;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Moduller;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Utils.Svg;
using DevExpress.XtraBars.Alerter;
using DevExpress.XtraBars.FluentDesignSystem;
using DevExpress.XtraBars.Navigation;

namespace AkilliLiman.UI
{
    /// <summary>
    /// Uygulamanın ana penceresi: Fluent Design form, solda hamburger menü (AccordionControl),
    /// üstte sayfa başlığı, ortada seçilen modül, altta durum çubuğu.
    /// Arka planda periyodik IoT sensör okuması + anomali taraması yapılır; yeni uyarılar köşede bildirim olarak çıkar.
    /// </summary>
    public partial class AnaForm : FluentDesignForm
    {
        private sealed record SayfaBilgisi(Func<ModulTemel> Fabrika, string Aciklama, string Grup, string Ikon, Color Renk);

        private readonly Dictionary<AccordionControlElement, SayfaBilgisi> _sayfalar;
        private readonly Dictionary<AccordionControlElement, ModulTemel> _acikModuller = new();
        private readonly Dictionary<string, AccordionControlElement> _hedefler;
        private AccordionControlElement _aktif;
        private bool _taramaSuruyor;

        public AnaForm()
        {
            InitializeComponent();

            _sayfalar = new()
            {
                [elmPano] = new(() => new PanoModulu(), "", "Operasyon", Ui.Ikon.Pano, Renk.Mavi),
                [elmKonteyner] = new(() => new KonteynerModulu(), "Konteyner listesi, hareket geçmişi, AI bekleme tahmini ve akıllı yerleşim", "Operasyon", Ui.Ikon.Konteyner, Renk.Turuncu),
                [elmGemi] = new(() => new GemiModulu(), "Gemi ziyaretleri, rıhtım zaman çizelgesi ve AI gecikme riski", "Operasyon", Ui.Ikon.Gemi, Renk.Mavi),
                [elmSaha] = new(() => new SahaModulu(), "Blok / bay / sıra bazında yığın ısı haritası ve IoT reefer sensörleri", "Operasyon", Ui.Ikon.Harita, Renk.Turkuaz),
                [elmUyari] = new(() => new UyariModulu(), "Kural motoru ve görüntü AI'nın ürettiği uyarılar, AI kök neden analizi", "Yapay Zeka", Ui.Ikon.Uyari, Renk.Kirmizi),
                [elmAsistan] = new(() => new AsistanModulu(), "Araç kullanan AI ajanı ve liman verisine dayalı sohbet asistanı", "Yapay Zeka", Ui.Ikon.YapayZeka, Renk.Mor),
                [elmKapi] = new(() => new KapiModulu(), "Kapı kamerasından konteyner numarası okuma (OCR) ve hasar tespiti", "Yapay Zeka", Ui.Ikon.Kamera, Renk.Mor),
                [elmTanimlar] = new(() => new TanimlarModulu(), "Gemi, rıhtım ve müşteri ana kayıtları", "Yönetim", Ui.Ikon.Ayarlar, Renk.Gri),
            };
            _hedefler = new()
            {
                ["pano"] = elmPano, ["konteyner"] = elmKonteyner, ["gemi"] = elmGemi, ["saha"] = elmSaha,
                ["uyari"] = elmUyari, ["asistan"] = elmAsistan, ["kapi"] = elmKapi, ["tanimlar"] = elmTanimlar,
            };

            foreach (var (eleman, bilgi) in _sayfalar)
                if (Ui.Svg(bilgi.Ikon) is { } svg) eleman.ImageOptions.SvgImage = svg;
            if (Ui.Svg(Ui.Ikon.Capa) is { } logo) IconOptions.SvgImage = logo;

            durumCubugu.Ayarla("db", Renk.Yesil, "Veritabanı bağlı");
            durumCubugu.Ayarla("ai", Renk.Gri, "AI: kontrol ediliyor");
            durumCubugu.Ayarla("tarama", Renk.Gri, Ayarlar.CanliIzleme ? "Canlı izleme açık" : "Canlı izleme kapalı");
            durumCubugu.SagMetin = $"{Environment.UserName}  •  Akıllı Liman v1.0";
            SaatGuncelle();
        }

        protected override async void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Goster(elmPano);
            timerSaat.Start();
            timerTarama.Interval = Math.Max(30, Ayarlar.TaramaSaniye) * 1000;
            if (Ayarlar.CanliIzleme) timerTarama.Start();
            await AiDurumunuGuncelle();
        }

        private void accordionControl1_ElementClick(object sender, ElementClickEventArgs e)
        {
            if (e.Element.Style == ElementStyle.Item)
                Goster(e.Element);
        }

        /// <summary>İlgili modülü oluşturur (ilk seferde) ve öne getirir.</summary>
        private void Goster(AccordionControlElement eleman)
        {
            if (!_sayfalar.TryGetValue(eleman, out var bilgi)) return;
            if (!_acikModuller.TryGetValue(eleman, out var modul))
            {
                modul = bilgi.Fabrika();
                modul.Dock = DockStyle.Fill;
                modul.GezinmeIstendi += hedef =>
                {
                    if (_hedefler.TryGetValue(hedef, out var el)) Goster(el);
                };
                _acikModuller[eleman] = modul;
                fluentDesignFormContainer1.Controls.Add(modul);
            }

            _aktif = eleman;
            accordionControl1.SelectedElement = eleman;
            // Ana panonun kendi karşılama bandı var; diğer sayfalarda ortak başlık gösterilir
            sayfaBasligi.Visible = eleman != elmPano;
            sayfaBasligi.Ayarla(eleman.Text, bilgi.Aciklama, bilgi.Grup, bilgi.Ikon, bilgi.Renk);
            modul.BringToFront();
            try
            {
                Cursor = Cursors.WaitCursor;
                modul.Yenile();
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
            Text = $"{eleman.Text} — Akıllı Liman ve Konteyner Takip Otomasyonu";
        }

        private async Task AiDurumunuGuncelle()
        {
            var (calisiyor, modeller, _) = await new OllamaIstemcisi().DurumAsync();
            bool modelVar = OllamaIstemcisi.ModelYukluMu(modeller, OllamaIstemcisi.Model);
            bool gorselVar = OllamaIstemcisi.ModelYukluMu(modeller, OllamaIstemcisi.GorselModel);
            lblAiDurum.Caption = !calisiyor ? "● AI: Ollama kapalı"
                               : modelVar ? $"● AI: {OllamaIstemcisi.Model}"
                               : $"● AI: '{OllamaIstemcisi.Model}' yüklü değil";
            lblAiDurum.ItemAppearance.Normal.ForeColor = calisiyor && modelVar
                ? DevExpress.LookAndFeel.DXSkinColors.ForeColors.Information
                : DevExpress.LookAndFeel.DXSkinColors.ForeColors.Warning;
            lblAiDurum.Hint = "Ollama durumunu yeniden kontrol etmek için tıklayın";

            durumCubugu.Ayarla("ai", !calisiyor ? Renk.Kirmizi : modelVar ? Renk.Yesil : Renk.Turuncu,
                !calisiyor ? "AI: Ollama kapalı"
                : $"Dil modeli: {(modelVar ? "hazır" : "yüklü değil")}  •  Görsel model: {(gorselVar ? "hazır" : "yüklü değil")}");
        }

        /// <summary>
        /// Canlı izleme: IoT reefer sensörlerini okur, kural motorunu çalıştırır,
        /// yeni uyarıları köşede bildirim olarak gösterir ve açık ekranı tazeler.
        /// </summary>
        private async void timerTarama_Tick(object sender, EventArgs e)
        {
            if (_taramaSuruyor) return;
            _taramaSuruyor = true;
            var baslangic = DateTime.Now.AddSeconds(-1);
            try
            {
                durumCubugu.Ayarla("tarama", Renk.Mavi, "Canlı tarama yapılıyor...");
                var (sonuc, yeniler) = await Task.Run(() =>
                {
                    new KonteynerServisi().SensorOlcumuSimuleEt();
                    var s = new AnomaliServisi().Tara();
                    var liste = new AnomaliServisi().Listele(false).Where(u => u.Tarih >= baslangic).ToList();
                    return (s, liste);
                });
                durumCubugu.Ayarla("db", Renk.Yesil, "Veritabanı bağlı");
                durumCubugu.Ayarla("tarama", sonuc.Yeni > 0 ? Renk.Turuncu : Renk.Yesil,
                    $"Son tarama {DateTime.Now:HH:mm}  •  {sonuc.Yeni} yeni, {sonuc.ToplamAcik} açık uyarı");

                foreach (var u in yeniler.OrderByDescending(u => u.Seviye == "Kritik").Take(3))
                    Bildir($"{(u.Seviye == "Kritik" ? "Kritik uyarı" : "Yeni uyarı")} • {u.Kategori}", u.Baslik, u.Seviye == "Kritik");

                if (sonuc.Yeni > 0 || sonuc.OtomatikCozulen > 0)
                    if (_aktif == elmPano || _aktif == elmUyari || _aktif == elmSaha)
                        _acikModuller[_aktif].Yenile();
            }
            catch (Exception ex)
            {
                durumCubugu.Ayarla("db", Renk.Kirmizi, "Veritabanı hatası");
                durumCubugu.Ayarla("tarama", Renk.Kirmizi, "Tarama başarısız: " + ex.Message);
            }
            finally
            {
                _taramaSuruyor = false;
            }
        }

        private void Bildir(string baslik, string metin, bool kritik)
        {
            Image resim = null;
            if (Ui.Svg(kritik ? Ui.Ikon.Uyari : Ui.Ikon.YapayZeka) is { } svg)
                resim = SvgBitmap.Create(svg).Render(null, 36.0 / Math.Max(1.0, svg.Width));
            alertControl1.Show(this, new AlertInfo(baslik, metin + "\n\nAyrıntılar için tıklayın.", resim));
        }

        private void alertControl1_AlertClick(object sender, AlertClickEventArgs e)
        {
            Goster(elmUyari);
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Maximized;
            Activate();
        }

        private async void lblAiDurum_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e) =>
            await AiDurumunuGuncelle();

        private void timerSaat_Tick(object sender, EventArgs e) => SaatGuncelle();

        private void SaatGuncelle() => lblSaat.Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd  HH:mm");
    }
}
