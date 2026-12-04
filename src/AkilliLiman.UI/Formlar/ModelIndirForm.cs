using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Formlar
{
    /// <summary>Ollama modelini uygulama içinden, ilerleme çubuğuyla indirir.</summary>
    public partial class ModelIndirForm : XtraForm
    {
        private readonly string _model;
        private CancellationTokenSource _iptal;

        public ModelIndirForm(string model, string amac)
        {
            InitializeComponent();
            _model = model;
            lblBaslik.Text = $"'{model}' modelini indir";
            lblAciklama.Text = $"{amac} için bu yerel yapay zeka modeli gerekiyor. Model Ollama kütüphanesinden bir kez indirilir " +
                               "(boyutu birkaç GB olabilir), sonrasında internet olmadan bilgisayarınızda çalışır.";
            Ui.Ikonla(btnBaslat, Ui.Ikon.Ekle);
        }

        /// <summary>Model yüklü değilse indirme penceresini açar. Model hazırsa / indirildiyse true döner.</summary>
        public static async Task<bool> GerekirseIndir(IWin32Window sahip, string model, string amac)
        {
            var (calisiyor, modeller, _) = await new OllamaIstemcisi().DurumAsync();
            if (!calisiyor)
            {
                Ui.Hata($"Ollama sunucusuna ulaşılamıyor ({OllamaIstemcisi.Adres}).\nBaşlat menüsünden Ollama uygulamasını açıp tekrar deneyin.");
                return false;
            }
            if (OllamaIstemcisi.ModelYukluMu(modeller, model)) return true;
            using var f = new ModelIndirForm(model, amac);
            return f.ShowDialog(sahip) == DialogResult.OK;
        }

        private async void btnBaslat_Click(object sender, EventArgs e)
        {
            btnBaslat.Enabled = false;
            btnIptal.Text = "İptal";
            _iptal = new CancellationTokenSource();
            var ilerleme = new Progress<(string Durum, double Oran)>(d =>
            {
                lblDurum.Text = d.Durum;
                if (d.Oran >= 0) progressBar.Position = (int)(d.Oran * 100);
            });
            try
            {
                await new OllamaIstemcisi().ModelIndirAsync(_model, ilerleme, _iptal.Token);
                progressBar.Position = 100;
                Ui.Bilgi($"'{_model}' modeli indirildi ve kullanıma hazır.");
                DialogResult = DialogResult.OK;
            }
            catch (OperationCanceledException)
            {
                lblDurum.Text = "İndirme iptal edildi.";
            }
            catch (Exception ex)
            {
                lblDurum.Text = "Hata: " + ex.Message;
            }
            finally
            {
                btnBaslat.Enabled = true;
                btnIptal.Text = "Kapat";
                _iptal = null;
            }
        }

        private void btnIptal_Click(object sender, EventArgs e)
        {
            if (_iptal != null) _iptal.Cancel();
            else Close();
        }
    }
}
