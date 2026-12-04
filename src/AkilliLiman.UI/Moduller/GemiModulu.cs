using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Formlar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraScheduler;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>Gemi ziyaretleri listesi ve rıhtım zaman çizelgesi (AI gecikme riski ile).</summary>
    public partial class GemiModulu : ModulTemel
    {
        private readonly GemiServisi _servis = new();
        private Dictionary<int, RihtimRandevusu> _randevular = new();

        public GemiModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.GridHazirla(gvZiyaret);
            Ui.RozetEkle(gvZiyaret, nameof(ZiyaretSatir.Durum));
            Ui.Ikonla(btnYeni, Ui.Ikon.Ekle);
            Ui.Ikonla(btnDuzenle, Ui.Ikon.Duzenle);
            Ui.Ikonla(btnYanasti, Ui.Ikon.Capa);
            Ui.Ikonla(btnAyrildi, Ui.Ikon.Kalkis);
            Ui.Ikonla(btnSil, Ui.Ikon.Sil);
            Ui.Ikonla(btnExcel, Ui.Ikon.Excel);
            Ui.Ikonla(btnYenile, Ui.Ikon.Yenile);
            Ui.Birincil(btnYeni);
            ZamanCizelgesiHazirla();
        }

        private void ZamanCizelgesiHazirla()
        {
            schedulerStorage.Resources.Mappings.Id = "Id";
            schedulerStorage.Resources.Mappings.Caption = "Ad";
            var m = schedulerStorage.Appointments.Mappings;
            m.AppointmentId = nameof(RihtimRandevusu.Id);
            m.Start = nameof(RihtimRandevusu.Baslangic);
            m.End = nameof(RihtimRandevusu.Bitis);
            m.Subject = nameof(RihtimRandevusu.Konu);
            m.Description = nameof(RihtimRandevusu.Aciklama);
            m.ResourceId = nameof(RihtimRandevusu.RihtimId);

            scheduler.ActiveViewType = SchedulerViewType.Timeline;
            scheduler.GroupType = SchedulerGroupType.Resource;
            scheduler.Start = DateTime.Today.AddDays(-1);
            var tv = scheduler.TimelineView;
            tv.Scales.Clear();
            tv.Scales.Add(new TimeScaleDay());
            tv.Scales.Add(new TimeScaleFixedInterval(TimeSpan.FromHours(6)));
            tv.AppointmentDisplayOptions.AppointmentAutoHeight = true;
            tv.ResourcesPerPage = 4;

            var o = scheduler.OptionsCustomization;
            o.AllowAppointmentCreate = UsedAppointmentType.None;
            o.AllowAppointmentDelete = UsedAppointmentType.None;
            o.AllowAppointmentDrag = UsedAppointmentType.None;
            o.AllowAppointmentResize = UsedAppointmentType.None;
            o.AllowAppointmentCopy = UsedAppointmentType.None;
            o.AllowAppointmentDragBetweenResources = UsedAppointmentType.None;
            o.AllowInplaceEditor = UsedAppointmentType.None;
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            Ui.Bagla(gridZiyaret, _servis.ZiyaretleriListele(chkGecmis.Checked), z => z.Id);
            if (gvZiyaret.Columns[nameof(ZiyaretSatir.RiskAciklama)] is { } kol) kol.Width = 360;
            if (tabControl.SelectedTabPage == tabPlan) PlaniYenile();
        }

        private void PlaniYenile()
        {
            var bas = DateTime.Today.AddDays(-7);
            var son = DateTime.Today.AddDays(14);
            schedulerStorage.Resources.DataSource = _servis.Rihtimlar()
                .Select(r => new { r.Id, Ad = $"{r.Kod} • {r.UzunlukM:0} m • {r.VincSayisi} vinç" }).ToList();
            var liste = _servis.RihtimPlani(bas, son);
            _randevular = liste.ToDictionary(r => r.Id);
            schedulerStorage.Appointments.DataSource = liste;
            scheduler.RefreshData();
        }

        private ZiyaretSatir Secili => Ui.Secili<ZiyaretSatir>(gridZiyaret);

        private void gvZiyaret_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (gvZiyaret.GetRow(e.RowHandle) is not ZiyaretSatir z) return;
            if (e.Column.FieldName == nameof(ZiyaretSatir.Durum))
            {
                var renk = Ui.DurumRengi(z.Durum);
                if (renk != Color.Empty) e.Appearance.ForeColor = renk;
            }
            else if (e.Column.FieldName is nameof(ZiyaretSatir.GecikmeRiski) or nameof(ZiyaretSatir.TahminiGecikmeSaat) && z.GecikmeRiski is int risk)
            {
                e.Appearance.ForeColor = risk >= 70 ? DXSkinColors.ForeColors.Critical
                                       : risk >= 40 ? DXSkinColors.ForeColors.Warning
                                       : DXSkinColors.ForeColors.Information;
                e.Appearance.FontStyleDelta = FontStyle.Bold;
            }
        }

        private void scheduler_AppointmentViewInfoCustomizing(object sender, AppointmentViewInfoCustomizingEventArgs e)
        {
            if (e.ViewInfo.Appointment.Id is not int id || !_randevular.TryGetValue(id, out var r)) return;
            e.ViewInfo.Appearance.BackColor = r.Durum switch
            {
                ZiyaretDurumu.Ayrildi => Color.FromArgb(160, 160, 160),
                ZiyaretDurumu.Rihtimda when r.RiskYuzde >= 70 => Color.FromArgb(230, 120, 40),
                ZiyaretDurumu.Rihtimda => Color.FromArgb(16, 137, 62),
                _ when r.RiskYuzde >= 70 => Color.FromArgb(209, 52, 56),
                _ => Color.FromArgb(0, 120, 212),
            };
            e.ViewInfo.Appearance.ForeColor = Color.White;
        }

        private void scheduler_EditAppointmentFormShowing(object sender, AppointmentFormEventArgs e)
        {
            e.Handled = true;
            if (e.Appointment.Id is int id) ZiyaretDuzenle(id);
        }

        private void ZiyaretDuzenle(int? id)
        {
            using var f = new GemiZiyaretForm(id);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void btnYeni_Click(object sender, EventArgs e) => ZiyaretDuzenle(null);

        private void btnDuzenle_Click(object sender, EventArgs e)
        {
            if (Secili is not { } z) { Ui.Bilgi("Lütfen bir gemi ziyareti seçin."); return; }
            ZiyaretDuzenle(z.Id);
        }

        private void gvZiyaret_DoubleClick(object sender, EventArgs e)
        {
            var bilgi = gvZiyaret.CalcHitInfo(gridZiyaret.PointToClient(MousePosition));
            if (bilgi.InRow) btnDuzenle_Click(sender, e);
        }

        private void DurumDegistir(ZiyaretDurumu yeni, string soru)
        {
            if (Secili is not { } z) { Ui.Bilgi("Lütfen bir gemi ziyareti seçin."); return; }
            if (!Ui.Soru(string.Format(soru, z.Gemi))) return;
            try
            {
                _servis.DurumDegistir(z.Id, yeni, DateTime.Now);
                new AnomaliServisi().Tara();
                Yenile();
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }

        private void btnYanasti_Click(object sender, EventArgs e) =>
            DurumDegistir(ZiyaretDurumu.Rihtimda, "{0} şu an rıhtıma yanaştı olarak kaydedilsin mi?");

        private void btnAyrildi_Click(object sender, EventArgs e) =>
            DurumDegistir(ZiyaretDurumu.Ayrildi, "{0} şu an rıhtımdan ayrıldı olarak kaydedilsin mi?");

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (Secili is not { } z) { Ui.Bilgi("Lütfen bir gemi ziyareti seçin."); return; }
            if (!Ui.Soru($"{z.Gemi} ({z.SeferNo}) ziyareti silinsin mi?")) return;
            try
            {
                _servis.ZiyaretSil(z.Id);
                Yenile();
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }

        private void tabControl_SelectedPageChanged(object sender, DevExpress.XtraTab.TabPageChangedEventArgs e)
        {
            if (e.Page == tabPlan) PlaniYenile();
        }

        private void btnExcel_Click(object sender, EventArgs e) => Ui.ExceleAktar(gridZiyaret, "GemiZiyaretleri");
        private void btnYenile_Click(object sender, EventArgs e) => Yenile();
        private void chkGecmis_CheckedChanged(object sender, EventArgs e) => Yenile();
    }
}
