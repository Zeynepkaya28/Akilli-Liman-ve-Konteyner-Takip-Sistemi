using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout.Utils;

namespace AkilliLiman.UI.Formlar
{
    /// <summary>
    /// Konteyner hareketi (tahliye, yükleme, kapı giriş/çıkış, saha içi, gümrük) kaydı.
    /// Hedef konum için akıllı yerleşim motorundan öneri alınabilir.
    /// </summary>
    public partial class HareketForm : XtraForm
    {
        private readonly KonteynerServisi _servis = new();
        private readonly Konteyner _konteyner;
        private readonly bool _oneriIleAc;

        public HareketForm(int konteynerId, bool oneriIleAc, HareketTipi? baslangicTipi = null, string aciklama = null)
            : this(konteynerId, oneriIleAc)
        {
            if (baslangicTipi != null)
            {
                cmbTip.EditValue = baslangicTipi.Value;
                AlanlariAyarla();
            }
            if (aciklama != null) memoAciklama.Text = aciklama;
        }

        public HareketForm(int konteynerId, bool oneriIleAc)
        {
            InitializeComponent();
            _oneriIleAc = oneriIleAc;
            _konteyner = _servis.Getir(konteynerId) ?? throw new InvalidOperationException("Konteyner bulunamadı.");

            Ui.Ikonla(btnKaydet, Ui.Ikon.Kaydet);
            Ui.Ikonla(btnIptal, Ui.Ikon.Iptal);
            Ui.Ikonla(btnOneri, Ui.Ikon.YapayZeka);
            Ui.AiButonu(btnOneri);
            Ui.Birincil(btnKaydet);
            Ui.EnumDoldur<HareketTipi>(cmbTip);
            Ui.TarihSaatAyarla(dtTarih);
            dtTarih.DateTime = DateTime.Now;
            txtOperator.Text = Environment.UserName;
            cmbBlok.Properties.Items.AddRange(SahaYapisi.Bloklar.Select(b => b.Kod).ToArray());
            Ui.SecimDoldur(lkpZiyaret, new GemiServisi().ZiyaretSecenekleri(), "(seçiniz)");
            lkpZiyaret.EditValue = _konteyner.GidisZiyaretiId;

            Ui.GridHazirla(gvOneri, bulPaneli: false);
            gvOneri.OptionsView.RowAutoHeight = true;

            lblKonteyner.Text = $"{_konteyner.KonteynerNo}  •  {_konteyner.Tip.Aciklama()}  •  {_konteyner.YukDurumu.Aciklama()}  •  " +
                                $"{_konteyner.Durum.Aciklama()}  •  Konum: {_konteyner.Konum}";

            cmbTip.EditValue = VarsayilanHareket();
            AlanlariAyarla();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_oneriIleAc) btnOneri.PerformClick();
        }

        private HareketTipi VarsayilanHareket()
        {
            if (_oneriIleAc)
                return _konteyner.Durum == KonteynerDurumu.Beklenen ? HareketTipi.GemidenTahliye : HareketTipi.SahaIciTasima;
            return _konteyner.Durum switch
            {
                KonteynerDurumu.Beklenen => HareketTipi.GemidenTahliye,
                KonteynerDurumu.Gumrukte => HareketTipi.GumrukOnay,
                KonteynerDurumu.Sahada when _konteyner.Yon == TasimaYonu.Ihracat => HareketTipi.GemiyeYukleme,
                KonteynerDurumu.Sahada => HareketTipi.KapiCikis,
                _ => HareketTipi.KapiGiris,
            };
        }

        private HareketTipi SeciliTip => (HareketTipi)cmbTip.EditValue;

        private bool KonumGerekli => SeciliTip is HareketTipi.GemidenTahliye or HareketTipi.KapiGiris or HareketTipi.SahaIciTasima;

        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e) => AlanlariAyarla();

        /// <summary>Hareket tipine göre ilgili alanları gösterir / gizler.</summary>
        private void AlanlariAyarla()
        {
            var konum = KonumGerekli ? LayoutVisibility.Always : LayoutVisibility.Never;
            lciBlok.Visibility = lciBay.Visibility = lciSira.Visibility = konum;
            lciOneriBtn.Visibility = lciOneri.Visibility = konum;
            lciZiyaret.Visibility = SeciliTip == HareketTipi.GemiyeYukleme ? LayoutVisibility.Always : LayoutVisibility.Never;
        }

        private void cmbBlok_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SahaYapisi.Blok(cmbBlok.Text) is not { } b) return;
            spnBay.Properties.MaxValue = b.BaySayisi;
            spnSira.Properties.MaxValue = b.SiraSayisi;
        }

        private void btnOneri_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                var oneriler = new YerlesimServisi().Oner(_konteyner.Id, 8);
                gridOneri.DataSource = oneriler;
                gvOneri.PopulateColumns();
                foreach (var ad in new[] { nameof(YerlesimOnerisi.Blok), nameof(YerlesimOnerisi.Bay), nameof(YerlesimOnerisi.Sira), nameof(YerlesimOnerisi.Kat) })
                    if (gvOneri.Columns[ad] is { } kol) kol.Visible = false;
                gvOneri.Columns[nameof(YerlesimOnerisi.Konum)].Caption = "Konum";
                gvOneri.Columns[nameof(YerlesimOnerisi.Konum)].VisibleIndex = 0;
                gvOneri.Columns[nameof(YerlesimOnerisi.Puan)].Caption = "Puan";
                gvOneri.Columns[nameof(YerlesimOnerisi.Puan)].VisibleIndex = 1;
                gvOneri.Columns[nameof(YerlesimOnerisi.Gerekce)].Caption = "Gerekçe";
                gvOneri.Columns[nameof(YerlesimOnerisi.Gerekce)].VisibleIndex = 2;
                gvOneri.Columns[nameof(YerlesimOnerisi.Gerekce)].ColumnEdit = new DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit();
                gvOneri.OptionsView.ColumnAutoWidth = true;
                gvOneri.Columns[nameof(YerlesimOnerisi.Konum)].Width = 90;
                gvOneri.Columns[nameof(YerlesimOnerisi.Puan)].Width = 60;
                gvOneri.Columns[nameof(YerlesimOnerisi.Gerekce)].Width = 520;

                if (oneriler.Count == 0)
                    Ui.Bilgi("Bu konteyner için uygun boş konum bulunamadı (ilgili bloklar dolu olabilir).");
                else
                    OneriUygula(oneriler[0]);
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void gvOneri_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            if (gvOneri.GetFocusedRow() is YerlesimOnerisi o) OneriUygula(o);
        }

        private void OneriUygula(YerlesimOnerisi o)
        {
            cmbBlok.EditValue = o.Blok;
            spnBay.Value = o.Bay;
            spnSira.Value = o.Sira;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                _servis.HareketKaydet(new HareketGirdisi
                {
                    KonteynerId = _konteyner.Id,
                    Tip = SeciliTip,
                    Tarih = dtTarih.EditValue is DateTime t ? t : DateTime.Now,
                    HedefBlok = KonumGerekli ? cmbBlok.Text : null,
                    HedefBay = KonumGerekli ? (int)spnBay.Value : null,
                    HedefSira = KonumGerekli ? (int)spnSira.Value : null,
                    GemiZiyaretiId = SeciliTip == HareketTipi.GemiyeYukleme ? Ui.Deger(lkpZiyaret) : null,
                    Ekipman = string.IsNullOrWhiteSpace(cmbEkipman.Text) ? null : cmbEkipman.Text,
                    Operator = string.IsNullOrWhiteSpace(txtOperator.Text) ? null : txtOperator.Text.Trim(),
                    Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim(),
                });
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }
    }
}
