#nullable enable
using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using DevExpress.Images;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliLiman.UI.Yardimcilar
{
    /// <summary>Tüm formlarda ortak kullanılan arayüz yardımcıları.</summary>
    internal static class Ui
    {
        public const string TarihSaatBicimi = "dd.MM.yyyy HH:mm";

        // ---------------- İkonlar (DevExpress hazır SVG kütüphanesi) ----------------
        public static class Ikon
        {
            public const string Pano = "svgimages/business objects/bo_dashboard.svg";
            public const string Konteyner = "svgimages/icon builder/shopping_package.svg";
            public const string Gemi = "svgimages/icon builder/travel_ship.svg";
            public const string Harita = "svgimages/icon builder/travel_map.svg";
            public const string Uyari = "svgimages/icon builder/security_warning.svg";
            public const string YapayZeka = "svgimages/icon builder/business_idea.svg";
            public const string Ayarlar = "svgimages/icon builder/actions_settings.svg";
            public const string Ekle = "svgimages/icon builder/actions_add.svg";
            public const string Duzenle = "svgimages/icon builder/actions_edit.svg";
            public const string Sil = "svgimages/icon builder/actions_delete.svg";
            public const string Yenile = "svgimages/icon builder/actions_refresh.svg";
            public const string Excel = "svgimages/export/exporttoxlsx.svg";
            public const string Hareket = "svgimages/outlook inspired/shipmenttransit.svg";
            public const string Capa = "svgimages/icon builder/travel_anchor.svg";
            public const string Kalkis = "svgimages/icon builder/travel_handwheel.svg";
            public const string Sicaklik = "svgimages/icon builder/weather_temperature.svg";
            public const string Onay = "svgimages/content/checkbox.svg";
            public const string Kaydet = "svgimages/outlook inspired/save.svg";
            public const string Iptal = "svgimages/outlook inspired/cancel.svg";
            public const string Rapor = "svgimages/icon builder/business_report.svg";
            public const string Gonder = "svgimages/send/send.svg";
            public const string Musteri = "svgimages/outlook inspired/customers.svg";
            public const string Calistir = "svgimages/icon builder/security_security.svg";
            public const string Kamera = "svgimages/icon builder/security_visibility.svg";
        }

        public static SvgImage? Svg(string yol)
        {
            try
            {
                return ImageResourceCache.Default.GetSvgImage(yol)
                       ?? ImageResourceCache.Default.GetSvgImage(yol.Replace(" ", "%20"));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>Düğmeye ilk bulunan SVG ikonu atar (birden fazla yol yedek olarak verilebilir).</summary>
        public static void Ikonla(SimpleButton btn, params string[] yollar)
        {
            var svg = yollar.Select(Svg).FirstOrDefault(s => s != null);
            if (svg == null) return;
            btn.ImageOptions.SvgImage = svg;
            btn.ImageOptions.SvgImageSize = new Size(18, 18);
        }

        /// <summary>Yapay zeka işlemlerini diğer düğmelerden ayıran mor vurgu stili.</summary>
        public static void AiButonu(SimpleButton btn) => Renklendir(btn, Renk.Mor);

        /// <summary>Ekranın ana işlemi için mavi vurgu stili.</summary>
        public static void Birincil(SimpleButton btn) => Renklendir(btn, DXSkinColors.FillColors.Primary);

        private static void Renklendir(SimpleButton btn, Color renk)
        {
            btn.Appearance.BackColor = renk;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.FontStyleDelta = FontStyle.Bold;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseFont = true;
            btn.AppearanceHovered.BackColor = Renk.Acik(renk, 0.15);
            btn.AppearanceHovered.Options.UseBackColor = true;
            // İkonlar renkli zeminde kendi renkleriyle kalsın (tema boyaması zeminle aynı renge çeviriyordu)
            if (btn.ImageOptions.SvgImage != null)
                btn.ImageOptions.SvgImageColorizationMode = DevExpress.Utils.SvgImageColorizationMode.None;
        }

        // ---------------- Grid ----------------

        /// <summary>Salt-okunur listeler için modern grid ayarları.</summary>
        public static void GridHazirla(GridView gv, bool grupPaneli = false, bool bulPaneli = true)
        {
            gv.OptionsBehavior.Editable = false;
            gv.OptionsBehavior.ReadOnly = true;
            gv.OptionsView.ShowGroupPanel = grupPaneli;
            gv.OptionsView.ShowIndicator = false;
            gv.OptionsView.EnableAppearanceEvenRow = true;
            gv.OptionsView.ColumnAutoWidth = false;
            gv.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            gv.OptionsSelection.EnableAppearanceFocusedCell = false;
            gv.FocusRectStyle = DrawFocusRectStyle.RowFullFocus;
            gv.OptionsFind.AlwaysVisible = bulPaneli;
            gv.OptionsFind.FindNullPrompt = "Aramak için yazın (konteyner no, müşteri, gemi...)";
            gv.OptionsFind.ShowFindButton = false;
            gv.OptionsFind.ShowClearButton = false;
            gv.OptionsFind.FindDelay = 300;
            gv.GroupPanelText = "Gruplamak için bir sütun başlığını buraya sürükleyin";
            gv.OptionsMenu.EnableColumnMenu = true;
            gv.OptionsDetail.EnableMasterViewMode = false;
            gv.RowHeight = 30;
            gv.Appearance.HeaderPanel.FontStyleDelta = FontStyle.Bold;
            gv.Appearance.HeaderPanel.Options.UseFont = true;
            gv.ColumnPanelRowHeight = 34;
            gv.OptionsSelection.EnableAppearanceHotTrackedRow = DefaultBoolean.True;
            gv.CustomDrawEmptyForeground += (_, e) =>
            {
                if (gv.RowCount > 0) return;
                using var f = new Font("Segoe UI", 10.5f);
                using var b = new SolidBrush(DXSkinColors.ForeColors.DisabledText);
                var r = e.Bounds;
                e.Graphics.DrawString(gv.FindFilterText?.Length > 0 ? "Aramanızla eşleşen kayıt bulunamadı" : "Gösterilecek kayıt yok",
                    f, b, r, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
            };
        }

        /// <summary>Belirtilen sütunlardaki durum metinlerini yuvarlak, renkli "rozet" olarak çizer.</summary>
        public static void RozetEkle(GridView gv, params string[] alanlar)
        {
            gv.CustomDrawCell += (_, e) =>
            {
                if (!alanlar.Contains(e.Column.FieldName)) return;
                var metin = e.DisplayText;
                var renk = Renk.Rozet(metin);
                if (string.IsNullOrEmpty(metin) || renk == Color.Empty) return;

                e.Appearance.DrawBackground(e.Cache, e.Bounds);
                var g = e.Cache.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using var font = new Font(e.Appearance.Font.FontFamily, e.Appearance.Font.Size - 0.5f, FontStyle.Bold);
                var boyut = g.MeasureString(metin, font);
                var r = new RectangleF(e.Bounds.X + 4, e.Bounds.Y + (e.Bounds.Height - boyut.Height - 6) / 2f,
                                       Math.Min(boyut.Width + 18, e.Bounds.Width - 8), boyut.Height + 6);
                bool koyu = Renk.KoyuTema;
                using (var yol = Renk.Yuvarlak(r, r.Height / 2))
                using (var b = new SolidBrush(Color.FromArgb(koyu ? 70 : 32, renk)))
                    g.FillPath(b, yol);
                using (var b = new SolidBrush(koyu ? Renk.Acik(renk, 0.35) : Renk.Karistir(renk, Color.Black, 0.15)))
                    g.DrawString(metin, font, b, r.X + 9, r.Y + 3);
                e.Handled = true;
            };
        }

        /// <summary>Veriyi bağlar, tarih biçimlerini ayarlar ve odaklı satırı korur.</summary>
        public static void Bagla<T>(GridControl grid, List<T> veri, Func<T, int>? anahtar = null)
        {
            var gv = (GridView)grid.MainView;
            int? odak = anahtar != null && gv.GetFocusedRow() is T secili ? anahtar(secili) : null;
            bool ilkKez = grid.DataSource == null;

            grid.DataSource = veri;

            if (ilkKez)
            {
                foreach (DevExpress.XtraGrid.Columns.GridColumn kol in gv.Columns)
                {
                    var tip = Nullable.GetUnderlyingType(kol.ColumnType) ?? kol.ColumnType;
                    if (tip == typeof(DateTime))
                    {
                        kol.DisplayFormat.FormatType = FormatType.DateTime;
                        kol.DisplayFormat.FormatString = TarihSaatBicimi;
                    }
                    else if (tip == typeof(int) && kol.FieldName.Contains("Agirlik"))
                    {
                        kol.DisplayFormat.FormatType = FormatType.Numeric;
                        kol.DisplayFormat.FormatString = "N0";
                    }
                }
                gv.BestFitColumns();
            }

            if (odak != null && anahtar != null)
            {
                int i = veri.FindIndex(x => anahtar(x) == odak);
                if (i >= 0) gv.FocusedRowHandle = gv.GetRowHandle(i);
            }
        }

        public static T? Secili<T>(GridControl grid) where T : class =>
            ((GridView)grid.MainView).GetFocusedRow() as T;

        public static List<T> SeciliTumu<T>(GridControl grid) where T : class
        {
            var gv = (GridView)grid.MainView;
            return gv.GetSelectedRows().Select(gv.GetRow).OfType<T>().ToList();
        }

        public static void ExceleAktar(GridControl grid, string varsayilanAd)
        {
            using var dlg = new XtraSaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"{varsayilanAd}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            grid.ExportToXlsx(dlg.FileName);
            if (Soru("Dosya kaydedildi. Şimdi açılsın mı?"))
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(dlg.FileName) { UseShellExecute = true });
        }

        // ---------------- Renkler (temaya duyarlı) ----------------

        public static Color DurumRengi(string durum) => durum switch
        {
            "Kritik" => DXSkinColors.ForeColors.Critical,
            "Uyarı" => DXSkinColors.ForeColors.Warning,
            "Gümrükte" => DXSkinColors.ForeColors.Warning,
            "Rıhtımda" => DXSkinColors.ForeColors.Information,
            "Sahada" => DXSkinColors.ForeColors.Information,
            "Teslim Edildi" or "Gemiye Yüklendi" or "Ayrıldı" => DXSkinColors.ForeColors.DisabledText,
            _ => Color.Empty,
        };

        // ---------------- Editörler ----------------

        /// <summary>Enum değerlerini [Display] adlarıyla ImageComboBox'a doldurur.</summary>
        public static void EnumDoldur<TEnum>(ImageComboBoxEdit cmb) where TEnum : struct, Enum
        {
            cmb.Properties.Items.Clear();
            foreach (var d in Enum.GetValues<TEnum>())
                cmb.Properties.Items.Add(new ImageComboBoxItem(((Enum)(object)d).Aciklama(), d));
        }

        public static void SecimDoldur(LookUpEdit lkp, List<SecimOgesi> liste, string bosMetin = "")
        {
            lkp.Properties.DataSource = liste;
            lkp.Properties.ValueMember = nameof(SecimOgesi.Id);
            lkp.Properties.DisplayMember = nameof(SecimOgesi.Ad);
            lkp.Properties.Columns.Clear();
            lkp.Properties.Columns.Add(new LookUpColumnInfo(nameof(SecimOgesi.Ad), "Ad"));
            lkp.Properties.ShowHeader = false;
            lkp.Properties.ShowFooter = false;
            lkp.Properties.NullText = bosMetin;
            lkp.Properties.SearchMode = SearchMode.AutoFilter;
            lkp.Properties.AllowNullInput = DefaultBoolean.True;
        }

        public static void TarihSaatAyarla(DateEdit dt)
        {
            dt.Properties.CalendarTimeEditing = DefaultBoolean.True;
            dt.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dt.Properties.DisplayFormat.FormatString = TarihSaatBicimi;
            dt.Properties.EditFormat.FormatType = FormatType.DateTime;
            dt.Properties.EditFormat.FormatString = TarihSaatBicimi;
            dt.Properties.MaskSettings.Set("mask", TarihSaatBicimi);
            dt.Properties.AllowNullInput = DefaultBoolean.True;
        }

        public static int? Deger(LookUpEdit lkp) => lkp.EditValue is int i ? i : null;

        // ---------------- Mesajlar ----------------

        public static void Bilgi(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Akıllı Liman", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Hata(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Akıllı Liman", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Hata(Exception ex) =>
            Hata(ex is InvalidOperationException ? ex.Message : ex.InnerException?.Message ?? ex.Message);

        public static bool Soru(string mesaj) =>
            XtraMessageBox.Show(mesaj, "Akıllı Liman", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Uzun süren işlemlerde bekleme göstergesi.</summary>
        public static IDisposable Bekle(Control sahip, string mesaj = "Lütfen bekleyin...")
        {
            var handle = DevExpress.XtraSplashScreen.SplashScreenManager.ShowOverlayForm(sahip);
            return new Kapatici(() => DevExpress.XtraSplashScreen.SplashScreenManager.CloseOverlayForm(handle));
        }

        private sealed class Kapatici(Action kapat) : IDisposable
        {
            public void Dispose() => kapat();
        }
    }
}
