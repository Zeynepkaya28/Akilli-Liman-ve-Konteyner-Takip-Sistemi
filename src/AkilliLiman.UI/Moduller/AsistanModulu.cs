using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Formlar;
using AkilliLiman.UI.Kontroller;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>
    /// Yerel dil modeli (Ollama) ile çalışan asistan. İki çalışma biçimi vardır:
    ///  • Sohbet: her soruda güncel liman verisi özetlenip modele bağlam olarak verilir (RAG).
    ///  • Ajan: model, araçları (tool calling) kendisi çağırarak veritabanını sorgular ve
    ///    kullanıcı onayıyla işlem yapar (konteyner taşıma, uyarı kapatma...).
    /// </summary>
    public partial class AsistanModulu : ModulTemel
    {
        private readonly LimanAsistani _asistan = new();
        private readonly LimanAjani _ajan = new();
        private bool _mesgul;

        public AsistanModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.Ikonla(btnGonder, Ui.Ikon.Gonder, Ui.Ikon.YapayZeka);
            Ui.Ikonla(btnRapor, Ui.Ikon.Rapor);
            Ui.Ikonla(btnTemizle, Ui.Ikon.Yenile);
            Ui.Ikonla(btnModelIndir, Ui.Ikon.Ekle);
            Ui.AiButonu(btnGonder);
            Ui.AiButonu(btnRapor);
            foreach (var b in new[] { btnS1, btnS2, btnS3, btnS4, btnS5, btnS6 })
            {
                b.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
                b.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
                b.Appearance.Options.UseTextOptions = true;
                b.Padding = new Padding(6, 0, 6, 0);
            }
            // Ajan, veriyi değiştiren işlemlerden önce bu onay penceresini kullanır
            _ajan.OnayIste = aciklama => Task.FromResult(
                XtraMessageBox.Show(this, aciklama, "AI Ajan — işlem onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes);
            HizliSorulariAyarla();
            Karsilama();
        }

        private bool AjanModu => tglAjan.IsOn;

        public override async void Yenile()
        {
            if (TasarimModu) return;
            var (calisiyor, modeller, _) = await _asistan.DurumAsync();
            bool modelVar = OllamaIstemcisi.ModelYukluMu(modeller, OllamaIstemcisi.Model);
            btnModelIndir.Visible = calisiyor && !modelVar;
            if (!calisiyor)
            {
                lblDurum.Text = $"⚠ Ollama sunucusuna ulaşılamıyor ({OllamaIstemcisi.Adres}).";
                lblDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            }
            else if (!modelVar)
            {
                lblDurum.Text = $"⚠ '{OllamaIstemcisi.Model}' modeli yüklü değil";
                lblDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
            }
            else
            {
                lblDurum.Text = $"● Hazır — {OllamaIstemcisi.Model} (yerel, veriler bilgisayardan çıkmaz)";
                lblDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            }
        }

        private void HizliSorulariAyarla()
        {
            // Ajan modunda işlem yaptıran örnekler, sohbet modunda analiz soruları
            string[] sorular = AjanModu
                ? new[]
                {
                    "🔎 Kritik uyarıları bul, en önemlisi için ne yapmalıyım?",
                    "❄ Sıcaklık sapması gösteren reefer'ları bul",
                    "⛴ Gecikme riski en yüksek gemi hangisi, neden?",
                    "📦 Toros Kimya'nın sahadaki konteynerlerini listele",
                    "🧭 Tehlikeli madde uyarısı olan konteynere uygun yer öner ve taşı",
                    "🛡 Anomali taraması yap ve sonucu özetle",
                }
                : new[]
                {
                    "📊 Limanın genel durumunu özetle",
                    "⚠ Kritik uyarılar ve aksiyon planı",
                    "⛴ Hangi gemiler gecikme riski taşıyor?",
                    "❄ Soğuk zincir durumu nasıl?",
                    "🏗 Saha kapasitesi için öneriler",
                    "⏳ En uzun bekleyen konteynerler",
                };
            var butonlar = new[] { btnS1, btnS2, btnS3, btnS4, btnS5, btnS6 };
            for (int i = 0; i < butonlar.Length; i++) butonlar[i].Text = sorular[i];
            grpHizli.Text = AjanModu ? "Ajan Görevleri" : "Hızlı Sorular";
        }

        private void tglAjan_Toggled(object sender, EventArgs e)
        {
            HizliSorulariAyarla();
            sohbet.MesajEkle(MesajTuru.Bilgi, AjanModu
                ? "Ajan modu açık — asistan araç çağırarak veriyi kendisi sorgular ve onayınızla işlem yapar."
                : "Sohbet modu — asistan liman verisinin güncel özetine dayanarak yanıt verir.");
        }

        private void Karsilama()
        {
            sohbet.Temizle();
            sohbet.MesajEkle(MesajTuru.Asistan,
                "Merhaba! Ben liman operasyon asistanıyım. 👋\n\n" +
                "• Ajan modunda araçlarımı kullanarak veritabanını sorgular, yerleşim önerisi alır ve onayınızla konteyner taşırım.\n" +
                "• Sohbet modunda güncel durum özetine dayanarak analiz ve rapor üretirim.\n\n" +
                "Sağdaki görevlerden birini seçin ya da aşağıya kendi sorunuzu yazın.");
        }

        private async Task Calistir(string kullaniciMetni, Func<Task<string>> islem)
        {
            if (_mesgul) return;
            if (!await ModelHazirMi()) return;
            _mesgul = true;
            MesgulGoster(true);
            sohbet.MesajEkle(MesajTuru.Kullanici, kullaniciMetni);
            sohbet.YaziyorGoster(true);
            try
            {
                var yanit = await islem();
                sohbet.YaziyorGoster(false);
                sohbet.MesajEkle(MesajTuru.Asistan, yanit, AjanModu ? "Liman Ajanı" : null);
            }
            catch (Exception ex)
            {
                sohbet.YaziyorGoster(false);
                sohbet.MesajEkle(MesajTuru.Hata, ex.Message);
            }
            finally
            {
                _mesgul = false;
                MesgulGoster(false);
                memoSoru.Focus();
            }
        }

        private async Task<bool> ModelHazirMi()
        {
            bool hazir = await ModelIndirForm.GerekirseIndir(FindForm(), OllamaIstemcisi.Model, "AI Operasyon Asistanı");
            if (hazir && btnModelIndir.Visible) Yenile();
            return hazir;
        }

        /// <summary>Soruyu seçili moda göre (ajan / sohbet) çalıştırır; ajanın araç çağrıları canlı gösterilir.</summary>
        private Task<string> Sor(string soru)
        {
            if (!AjanModu) return _asistan.SorAsync(soru);
            var gunluk = new Progress<string>(satir =>
            {
                sohbet.YaziyorGoster(false);
                sohbet.MesajEkle(MesajTuru.Arac, satir.Trim());
                sohbet.YaziyorGoster(true);
            });
            return _ajan.CalistirAsync(soru, gunluk);
        }

        private void MesgulGoster(bool mesgul)
        {
            foreach (Control c in new Control[] { btnGonder, btnRapor, btnTemizle, stackHizli, tglAjan })
                c.Enabled = !mesgul;
        }

        private static string Temiz(string s) =>
            s.Length > 2 && !char.IsLetterOrDigit(s[0]) ? s[(s.IndexOf(' ') + 1)..] : s;

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            var soru = memoSoru.Text.Trim();
            if (soru.Length == 0) return;
            memoSoru.Text = "";
            await Calistir(soru, () => Sor(soru));
        }

        private void memoSoru_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                btnGonder.PerformClick();
            }
        }

        private async void HizliSoru_Click(object sender, EventArgs e)
        {
            var soru = Temiz(((SimpleButton)sender).Text);
            await Calistir(soru, () => Sor(soru));
        }

        private async void btnRapor_Click(object sender, EventArgs e) =>
            await Calistir("Vardiya devir raporu hazırla.", () => _asistan.VardiyaRaporuAsync());

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            _asistan.GecmisiTemizle();
            _ajan.GecmisiTemizle();
            Karsilama();
        }

        private async void btnModelIndir_Click(object sender, EventArgs e)
        {
            if (await ModelIndirForm.GerekirseIndir(FindForm(), OllamaIstemcisi.Model, "AI Operasyon Asistanı")) Yenile();
        }
    }
}
