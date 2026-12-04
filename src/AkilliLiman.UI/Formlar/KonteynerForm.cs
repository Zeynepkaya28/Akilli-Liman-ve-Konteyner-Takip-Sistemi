using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Formlar
{
    /// <summary>Konteyner ekleme / düzenleme formu. Konum ve durum yalnızca hareketlerle değişir.</summary>
    public partial class KonteynerForm : XtraForm
    {
        private readonly KonteynerServisi _servis = new();
        private readonly int? _id;

        public KonteynerForm(int? konteynerId, string onerilenNo = null)
        {
            InitializeComponent();
            Shown += (_, _) => { if (onerilenNo != null && _id == null) txtNo.Text = onerilenNo; };
            _id = konteynerId;
            Text = _id == null ? "Yeni Konteyner" : "Konteyner Düzenle";
            Ui.Ikonla(btnKaydet, Ui.Ikon.Kaydet);
            Ui.Ikonla(btnIptal, Ui.Ikon.Iptal);
            Ui.Birincil(btnKaydet);

            Ui.EnumDoldur<KonteynerTipi>(cmbTip);
            Ui.EnumDoldur<YukDurumu>(cmbYuk);
            Ui.EnumDoldur<TasimaYonu>(cmbYon);
            Ui.SecimDoldur(lkpMusteri, _servis.MusteriSecenekleri(), "(seçilmedi)");
            var ziyaretler = new GemiServisi().ZiyaretSecenekleri(ayrilanlarDahil: true);
            Ui.SecimDoldur(lkpGelis, ziyaretler, "(yok)");
            Ui.SecimDoldur(lkpGidis, ziyaretler, "(yok)");
            Doldur();
        }

        private void Doldur()
        {
            var k = _id == null ? null : _servis.Getir(_id.Value);
            if (k == null)
            {
                cmbTip.EditValue = KonteynerTipi.DC40;
                cmbYuk.EditValue = YukDurumu.Dolu;
                cmbYon.EditValue = TasimaYonu.Ithalat;
                spnAgirlik.Value = 15000;
            }
            else
            {
                txtNo.Text = k.KonteynerNo;
                cmbTip.EditValue = k.Tip;
                cmbYuk.EditValue = k.YukDurumu;
                cmbYon.EditValue = k.Yon;
                spnAgirlik.Value = k.BrutAgirlikKg;
                lkpMusteri.EditValue = k.MusteriId;
                cmbImdg.EditValue = k.ImdgSinifi ?? "";
                spnSicaklik.Value = (decimal)(k.AyarSicaklik ?? 0);
                txtMuhur.Text = k.MuhurNo;
                lkpGelis.EditValue = k.GelisZiyaretiId;
                lkpGidis.EditValue = k.GidisZiyaretiId;
                memoAciklama.Text = k.Aciklama;
            }
            ReeferAlaniniAyarla();
        }

        private void cmbTip_SelectedIndexChanged(object sender, EventArgs e) => ReeferAlaniniAyarla();

        private void ReeferAlaniniAyarla()
        {
            bool reefer = cmbTip.EditValue is KonteynerTipi t && t.SogutmaliMi();
            spnSicaklik.Enabled = reefer;
            if (cmbTip.EditValue is KonteynerTipi tip)
                lciAgirlik.Text = $"Brüt Ağırlık (kg) * — azami {tip.AzamiBrutKg():N0}";
        }

        /// <summary>Konteyner numarasını yazarken ISO 6346 kontrol basamağını canlı doğrular.</summary>
        private void txtNo_EditValueChanged(object sender, EventArgs e)
        {
            var no = txtNo.Text.Trim();
            if (no.Length == 0)
            {
                lblNoDurum.Text = "ISO 6346: 4 harf + 6 rakam + kontrol basamağı";
                lblNoDurum.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
            }
            else if (System.Text.RegularExpressions.Regex.IsMatch(no, @"^[A-Z]{3}[UJZ]\d{6}$"))
            {
                // 10 karakter girildi: kontrol basamağını öner
                lblNoDurum.Text = $"Kontrol basamağı: {Iso6346.KontrolBasamagi(no)} → {no}{Iso6346.KontrolBasamagi(no)}";
                lblNoDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            }
            else if (Iso6346.GecerliMi(no, out var hata))
            {
                lblNoDurum.Text = "✔ Geçerli konteyner numarası";
                lblNoDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            }
            else
            {
                lblNoDurum.Text = "✖ " + hata;
                lblNoDurum.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                var tip = (KonteynerTipi)cmbTip.EditValue;
                var k = new Konteyner
                {
                    Id = _id ?? 0,
                    KonteynerNo = txtNo.Text.Trim(),
                    Tip = tip,
                    YukDurumu = (YukDurumu)cmbYuk.EditValue,
                    Yon = (TasimaYonu)cmbYon.EditValue,
                    BrutAgirlikKg = (int)spnAgirlik.Value,
                    MusteriId = Ui.Deger(lkpMusteri),
                    ImdgSinifi = string.IsNullOrWhiteSpace(cmbImdg.Text) ? null : cmbImdg.Text,
                    AyarSicaklik = tip.SogutmaliMi() ? (double)spnSicaklik.Value : null,
                    MuhurNo = string.IsNullOrWhiteSpace(txtMuhur.Text) ? null : txtMuhur.Text.Trim(),
                    GelisZiyaretiId = Ui.Deger(lkpGelis),
                    GidisZiyaretiId = Ui.Deger(lkpGidis),
                    Aciklama = string.IsNullOrWhiteSpace(memoAciklama.Text) ? null : memoAciklama.Text.Trim(),
                };
                if (k.BrutAgirlikKg > tip.AzamiBrutKg() &&
                    !Ui.Soru($"Brüt ağırlık bu tip için azami değeri ({tip.AzamiBrutKg():N0} kg) aşıyor. Yine de kaydedilsin mi?"))
                    return;

                _servis.Kaydet(k);
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }
    }
}
