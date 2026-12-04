using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Formlar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>Konteyner listesi, hareket geçmişi, hareket kaydı ve AI yerleşim önerisi.</summary>
    public partial class KonteynerModulu : ModulTemel
    {
        private readonly KonteynerServisi _servis = new();

        public KonteynerModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.GridHazirla(gvKonteyner, grupPaneli: true);
            Ui.GridHazirla(gvHareket, bulPaneli: false);
            gvKonteyner.OptionsSelection.MultiSelect = true;
            Ui.RozetEkle(gvKonteyner, nameof(KonteynerSatir.Durum));
            Ui.Ikonla(btnYeni, Ui.Ikon.Ekle);
            Ui.Ikonla(btnDuzenle, Ui.Ikon.Duzenle);
            Ui.Ikonla(btnSil, Ui.Ikon.Sil);
            Ui.Ikonla(btnHareket, Ui.Ikon.Hareket);
            Ui.Ikonla(btnYerlesim, Ui.Ikon.YapayZeka);
            Ui.Ikonla(btnExcel, Ui.Ikon.Excel);
            Ui.Ikonla(btnYenile, Ui.Ikon.Yenile);
            Ui.Birincil(btnYeni);
            Ui.AiButonu(btnYerlesim);
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            Ui.Bagla(gridKonteyner, _servis.Listele(!chkTumu.Checked), k => k.Id);
            HareketleriGoster();
        }

        private KonteynerSatir Secili => Ui.Secili<KonteynerSatir>(gridKonteyner);

        private void HareketleriGoster()
        {
            var k = Secili;
            grpHareket.Text = k == null ? "Hareket Geçmişi" : $"Hareket Geçmişi — {k.KonteynerNo} ({k.Durum}, {k.Konum})";
            Ui.Bagla(gridHareket, k == null ? new List<HareketSatir>() : _servis.Hareketler(k.Id));
        }

        private void gvKonteyner_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e) =>
            HareketleriGoster();

        private void gvKonteyner_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (gvKonteyner.GetRow(e.RowHandle) is not KonteynerSatir k) return;
            switch (e.Column.FieldName)
            {
                case nameof(KonteynerSatir.Durum):
                    var renk = Ui.DurumRengi(k.Durum);
                    if (renk != Color.Empty) e.Appearance.ForeColor = renk;
                    break;
                case nameof(KonteynerSatir.OlculenSicaklik) when k.AyarSicaklik != null && k.OlculenSicaklik != null
                                                               && Math.Abs(k.OlculenSicaklik.Value - k.AyarSicaklik.Value) > 2.5:
                case nameof(KonteynerSatir.Imdg) when !string.IsNullOrEmpty(k.Imdg):
                    e.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
                    break;
                case nameof(KonteynerSatir.BeklemeGun) when k.BeklemeGun > 14 && k.Durum is "Sahada" or "Gümrükte":
                    e.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
                    e.Appearance.FontStyleDelta = FontStyle.Bold;
                    break;
            }
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            using var f = new KonteynerForm(null);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (Secili is not { } k) { Ui.Bilgi("Lütfen bir konteyner seçin."); return; }
            using var f = new KonteynerForm(k.Id);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void gvKonteyner_DoubleClick(object sender, EventArgs e)
        {
            var bilgi = gvKonteyner.CalcHitInfo(gridKonteyner.PointToClient(MousePosition));
            if (bilgi.InRow) btnDuzenle_Click(sender, e);
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var secilenler = Ui.SeciliTumu<KonteynerSatir>(gridKonteyner);
            if (secilenler.Count == 0) { Ui.Bilgi("Lütfen silinecek konteyner(ler)i seçin."); return; }
            if (!Ui.Soru($"{secilenler.Count} konteyner ve tüm hareket geçmişi silinecek. Emin misiniz?")) return;
            try
            {
                foreach (var k in secilenler) _servis.Sil(k.Id);
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
            Yenile();
        }

        private void btnHareket_Click(object sender, EventArgs e)
        {
            if (Secili is not { } k) { Ui.Bilgi("Lütfen bir konteyner seçin."); return; }
            using var f = new HareketForm(k.Id, oneriIleAc: false);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void btnYerlesim_Click(object sender, EventArgs e)
        {
            if (Secili is not { } k) { Ui.Bilgi("Lütfen bir konteyner seçin."); return; }
            if (k.Durum is "Gemiye Yüklendi" or "Teslim Edildi")
            {
                Ui.Bilgi("Bu konteyner limandan ayrılmış; yerleşim önerisi yapılamaz.");
                return;
            }
            using var f = new HareketForm(k.Id, oneriIleAc: true);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void btnExcel_Click(object sender, EventArgs e) => Ui.ExceleAktar(gridKonteyner, "Konteynerler");
        private void btnYenile_Click(object sender, EventArgs e) => Yenile();
        private void chkTumu_CheckedChanged(object sender, EventArgs e) => Yenile();
    }
}
