using AkilliLiman.Core.Veri;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>
    /// Ana tanımlar (gemi, rıhtım, müşteri). Grid'ler doğrudan EF Core'un yerel koleksiyonlarına bağlıdır;
    /// "Değişiklikleri Kaydet" ile tüm ekleme / güncelleme / silmeler tek seferde veritabanına yazılır.
    /// </summary>
    public partial class TanimlarModulu : ModulTemel
    {
        private LimanDbContext _db;

        public TanimlarModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            foreach (var gv in new[] { gvGemi, gvRihtim, gvMusteri })
            {
                Ui.GridHazirla(gv, bulPaneli: true);
                gv.OptionsBehavior.Editable = true;
                gv.OptionsBehavior.ReadOnly = false;
                gv.OptionsSelection.EnableAppearanceFocusedCell = true;
                gv.OptionsView.NewItemRowPosition = NewItemRowPosition.Top;
                gv.OptionsView.ColumnAutoWidth = true;
                gv.FocusRectStyle = DrawFocusRectStyle.CellFocus;
            }
            Ui.Ikonla(btnKaydet, Ui.Ikon.Kaydet);
            Ui.Ikonla(btnSil, Ui.Ikon.Sil);
            Ui.Ikonla(btnYenile, Ui.Ikon.Iptal);
            Disposed += (_, _) => _db?.Dispose();
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            if (_db != null && _db.ChangeTracker.HasChanges()) return; // kaydedilmemiş değişiklikleri koru
            Yukle();
        }

        private void Yukle()
        {
            _db?.Dispose();
            _db = new LimanDbContext();
            _db.Gemiler.OrderBy(g => g.Ad).Load();
            _db.Rihtimlar.OrderBy(r => r.Kod).Load();
            _db.Musteriler.OrderBy(m => m.Unvan).Load();
            Bagla(gridGemi, _db.Gemiler.Local.ToBindingList());
            Bagla(gridRihtim, _db.Rihtimlar.Local.ToBindingList());
            Bagla(gridMusteri, _db.Musteriler.Local.ToBindingList());
        }

        private static void Bagla(GridControl grid, object kaynak)
        {
            grid.DataSource = kaynak;
            ((GridView)grid.MainView).BestFitColumns();
        }

        private GridView AktifGorunum =>
            tabControl.SelectedTabPage == tabRihtim ? gvRihtim
            : tabControl.SelectedTabPage == tabMusteri ? gvMusteri
            : gvGemi;

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                foreach (var gv in new[] { gvGemi, gvRihtim, gvMusteri })
                {
                    gv.CloseEditor();
                    gv.UpdateCurrentRow();
                }
                int adet = _db.SaveChanges();
                Ui.Bilgi($"{adet} kayıt değişikliği kaydedildi.");
            }
            catch (DbUpdateException ex)
            {
                Ui.Hata("Kayıt sırasında hata oluştu. Silinmek istenen kayda bağlı ziyaret / konteyner olabilir " +
                        "ya da zorunlu bir alan boş bırakılmış olabilir.\n\nAyrıntı: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            var gv = AktifGorunum;
            if (gv.FocusedRowHandle < 0) { Ui.Bilgi("Silinecek satırı seçin."); return; }
            if (!Ui.Soru("Seçili kayıt silinecek (kalıcı olması için ardından 'Değişiklikleri Kaydet'e basın). Devam edilsin mi?")) return;
            gv.DeleteSelectedRows();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            if (_db.ChangeTracker.HasChanges() && !Ui.Soru("Kaydedilmemiş değişiklikler geri alınacak. Emin misiniz?")) return;
            Yukle();
        }
    }
}
