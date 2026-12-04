using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Formlar
{
    /// <summary>Gemi ziyareti (sefer) ekleme / düzenleme formu.</summary>
    public partial class GemiZiyaretForm : XtraForm
    {
        private readonly GemiServisi _servis = new();
        private readonly int? _id;

        public GemiZiyaretForm(int? ziyaretId)
        {
            InitializeComponent();
            _id = ziyaretId;
            Text = _id == null ? "Yeni Gemi Ziyareti" : "Gemi Ziyareti Düzenle";
            Ui.Ikonla(btnKaydet, Ui.Ikon.Kaydet);
            Ui.Ikonla(btnIptal, Ui.Ikon.Iptal);
            Ui.Birincil(btnKaydet);

            Ui.SecimDoldur(lkpGemi, _servis.GemiSecenekleri(), "(gemi seçin)");
            Ui.SecimDoldur(lkpRihtim, _servis.RihtimSecenekleri(), "(atanmadı)");
            Ui.EnumDoldur<ZiyaretDurumu>(cmbDurum);
            foreach (var dt in new[] { dtEta, dtEtd, dtAta, dtAtd }) Ui.TarihSaatAyarla(dt);
            Doldur();
        }

        private void Doldur()
        {
            var z = _id == null ? null : _servis.ZiyaretGetir(_id.Value);
            if (z == null)
            {
                var eta = DateTime.Now.Date.AddDays(1).AddHours(8);
                dtEta.DateTime = eta;
                dtEtd.DateTime = eta.AddHours(24);
                cmbDurum.EditValue = ZiyaretDurumu.Planlandi;
                txtSefer.Text = $"S{DateTime.Now:yyMMdd}-{Random.Shared.Next(100, 999)}";
                spnTahliye.Value = 40;
                spnYukleme.Value = 30;
                return;
            }
            lkpGemi.EditValue = z.GemiId;
            txtSefer.Text = z.SeferNo;
            lkpRihtim.EditValue = z.RihtimId;
            cmbDurum.EditValue = z.Durum;
            dtEta.DateTime = z.Eta;
            dtEtd.DateTime = z.Etd;
            dtAta.EditValue = z.Ata;
            dtAtd.EditValue = z.Atd;
            spnTahliye.Value = z.PlanlananTahliye;
            spnYukleme.Value = z.PlanlananYukleme;
            memoNot.Text = z.Notlar;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                if (dtEta.EditValue is not DateTime eta || dtEtd.EditValue is not DateTime etd)
                    throw new InvalidOperationException("ETA ve ETD girilmelidir.");

                _servis.ZiyaretKaydet(new GemiZiyareti
                {
                    Id = _id ?? 0,
                    GemiId = Ui.Deger(lkpGemi) ?? 0,
                    SeferNo = txtSefer.Text.Trim(),
                    RihtimId = Ui.Deger(lkpRihtim),
                    Durum = (ZiyaretDurumu)cmbDurum.EditValue,
                    Eta = eta,
                    Etd = etd,
                    Ata = dtAta.EditValue as DateTime?,
                    Atd = dtAtd.EditValue as DateTime?,
                    PlanlananTahliye = (int)spnTahliye.Value,
                    PlanlananYukleme = (int)spnYukleme.Value,
                    Notlar = string.IsNullOrWhiteSpace(memoNot.Text) ? null : memoNot.Text.Trim(),
                });
                new AnomaliServisi().Tara();
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }
    }
}
