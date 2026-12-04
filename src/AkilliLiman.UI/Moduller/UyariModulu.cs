using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>Kural motorunun ürettiği uyarılar ve yapay zeka ile kök neden analizi.</summary>
    public partial class UyariModulu : ModulTemel
    {
        private readonly AnomaliServisi _servis = new();
        private readonly LimanAsistani _asistan = new();

        public UyariModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.GridHazirla(gvUyari, grupPaneli: true);
            gvUyari.OptionsSelection.MultiSelect = true;
            Ui.RozetEkle(gvUyari, nameof(UyariSatir.Seviye));
            Ui.Ikonla(btnTara, Ui.Ikon.Calistir);
            Ui.Ikonla(btnCozuldu, Ui.Ikon.Onay);
            Ui.Ikonla(btnAiYorum, Ui.Ikon.YapayZeka);
            Ui.Ikonla(btnExcel, Ui.Ikon.Excel);
            Ui.Birincil(btnTara);
            Ui.AiButonu(btnAiYorum);
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            Ui.Bagla(gridUyari, _servis.Listele(chkCozulen.Checked), u => u.Id);
            if (gvUyari.Columns[nameof(UyariSatir.Detay)] is { } kol) kol.Width = 480;
        }

        private void gvUyari_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (gvUyari.GetRow(e.RowHandle) is not UyariSatir u) return;
            if (u.Cozuldu)
            {
                e.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
                return;
            }
            if (e.Column.FieldName is nameof(UyariSatir.Seviye) or nameof(UyariSatir.Baslik))
            {
                var renk = Ui.DurumRengi(u.Seviye);
                if (renk != Color.Empty) e.Appearance.ForeColor = renk;
                if (u.Seviye == "Kritik") e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        }

        private void btnTara_Click(object sender, EventArgs e)
        {
            try
            {
                var s = _servis.Tara();
                Yenile();
                Ui.Bilgi($"Tarama tamamlandı.\n\n• Yeni uyarı: {s.Yeni}\n• Koşulu ortadan kalktığı için otomatik çözülen: {s.OtomatikCozulen}\n• Toplam açık uyarı: {s.ToplamAcik}");
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }

        private void btnCozuldu_Click(object sender, EventArgs e)
        {
            var secilenler = Ui.SeciliTumu<UyariSatir>(gridUyari).Where(u => !u.Cozuldu).ToList();
            if (secilenler.Count == 0) { Ui.Bilgi("Lütfen açık uyarı(lar) seçin."); return; }
            _servis.CozulduIsaretle(secilenler.Select(u => u.Id));
            Yenile();
        }

        private async void btnAiYorum_Click(object sender, EventArgs e)
        {
            if (Ui.Secili<UyariSatir>(gridUyari) is not { } u) { Ui.Bilgi("Lütfen bir uyarı seçin."); return; }
            btnAiYorum.Enabled = false;
            grpAi.Text = $"Yapay Zeka Değerlendirmesi — {u.Baslik}";
            memoAi.Text = "Yapay zeka uyarıyı ve ilgili liman verisini inceliyor...";
            try
            {
                var yanit = await _asistan.UyariYorumlaAsync(u.Id);
                memoAi.Text = yanit.Replace("\n", Environment.NewLine);
            }
            catch (Exception ex)
            {
                memoAi.Text = "";
                Ui.Hata(ex);
            }
            finally
            {
                btnAiYorum.Enabled = true;
            }
        }

        private void btnExcel_Click(object sender, EventArgs e) => Ui.ExceleAktar(gridUyari, "Uyarilar");
        private void chkCozulen_CheckedChanged(object sender, EventArgs e) => Yenile();
    }
}
