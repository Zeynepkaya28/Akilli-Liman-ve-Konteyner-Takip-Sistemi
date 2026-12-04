using System.IO;
using AkilliLiman.Core;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Veri;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;

namespace AkilliLiman.UI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.SetHighDpiMode(HighDpiMode.PerMonitorV2);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Modern görünüm: Windows 11 tarzı WXI teması ve Segoe UI yazı tipi
            WindowsFormsSettings.EnableFormSkins();
            WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);
            WindowsFormsSettings.ScrollUIMode = ScrollUIMode.Fluent;
            WindowsFormsSettings.AllowRoundedWindowCorners = DevExpress.Utils.DefaultBoolean.True;

            Ayarlar.Yukle(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
            UserLookAndFeel.Default.SetSkinStyle(Ayarlar.Tema, Ayarlar.Palet);

            SplashScreenManager.ShowFluentSplashScreen(
                title: "Akıllı Liman",
                subtitle: "Yapay Zeka Destekli Konteyner Takip Otomasyonu",
                leftFooter: "Veritabanı hazırlanıyor...",
                rightFooter: $"© {DateTime.Now.Year}",
                loadingIndicatorType: FluentLoadingIndicatorType.Dots);

            try
            {
                using (var db = new LimanDbContext())
                    OrnekVeri.VeritabaniHazirla(db);

                // Açılışta kural motorunu çalıştır: güncel uyarılar panoda hazır olsun
                new AnomaliServisi().Tara();
            }
            catch (Exception ex)
            {
                SplashScreenManager.CloseForm(false);
                XtraMessageBox.Show(
                    "Veritabanına bağlanılamadı.\n\n" +
                    "appsettings.json içindeki 'ConnectionStrings:LimanDb' ayarını ve SQL Server servisinin çalıştığını kontrol edin.\n\n" +
                    "Ayrıntı: " + (ex.InnerException?.Message ?? ex.Message),
                    "Akıllı Liman", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var anaForm = new AnaForm();
            anaForm.Shown += (_, _) => SplashScreenManager.CloseForm(false);
            Application.Run(anaForm);
        }
    }
}
