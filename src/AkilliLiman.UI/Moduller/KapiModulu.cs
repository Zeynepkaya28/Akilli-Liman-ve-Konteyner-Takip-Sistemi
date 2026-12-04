using System.Drawing.Imaging;
using System.IO;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using AkilliLiman.Core.YapayZeka;
using AkilliLiman.UI.Formlar;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>
    /// Akıllı Kapı: kapı kamerası görüntüsünden görsel yapay zeka ile konteyner numarası okuma (OCR),
    /// ISO 6346 doğrulama / düzeltme, hasar tespiti ve tek tıkla kapı girişi.
    /// </summary>
    public partial class KapiModulu : ModulTemel
    {
        private readonly KapiGorselAnalizi _analiz = new();
        private GorselAnalizSonucu _sonuc;

        public KapiModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.Ikonla(btnYukle, Ui.Ikon.Ekle);
            Ui.Ikonla(btnOrnek, Ui.Ikon.Kamera);
            Ui.Ikonla(btnAnaliz, Ui.Ikon.YapayZeka);
            Ui.Ikonla(btnGiris, Ui.Ikon.Capa);
            Ui.AiButonu(btnAnaliz);
            Ui.Birincil(btnGiris);
            Ui.GridHazirla(gvHasar, bulPaneli: false);
            gvHasar.OptionsView.RowAutoHeight = true;
            gvHasar.OptionsView.ColumnAutoWidth = true;
            Temizle();
        }

        public override void Yenile() { }

        private void Temizle()
        {
            _sonuc = null;
            lblNo.Text = "— — — —";
            lblNo.Appearance.ForeColor = Color.Empty;
            lblNoDurum.Text = $"Henüz analiz yapılmadı. Görsel model: {OllamaIstemcisi.GorselModel}";
            lblEslesme.Text = "";
            lblGenel.Text = "";
            memoNot.Text = "";
            gridHasar.DataSource = null;
            btnGiris.Enabled = false;
        }

        private void btnYukle_Click(object sender, EventArgs e)
        {
            using var dlg = new XtraOpenFileDialog { Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.webp" };
            if (dlg.ShowDialog() != DialogResult.OK) return;
            using var akis = File.OpenRead(dlg.FileName);
            using var img = Image.FromStream(akis);
            picFoto.Image = new Bitmap(img);
            Temizle();
        }

        /// <summary>Sistemdeki gerçek bir konteynerin numarasıyla sentetik kapı kamerası görüntüsü üretir.</summary>
        private void btnOrnek_Click(object sender, EventArgs e)
        {
            using var db = new LimanDbContext();
            var adaylar = db.Konteynerler.AsNoTracking()
                .Where(k => k.Durum == KonteynerDurumu.TeslimEdildi || k.Durum == KonteynerDurumu.Yuklendi || k.Durum == KonteynerDurumu.Beklenen)
                .Select(k => new { k.KonteynerNo, k.Tip }).Take(300).ToList();
            if (adaylar.Count == 0) { Ui.Bilgi("Uygun konteyner bulunamadı."); return; }

            var rnd = new Random();
            var secilen = adaylar[rnd.Next(adaylar.Count)];
            var iso = secilen.Tip switch
            {
                KonteynerTipi.DC20 => "22G1", KonteynerTipi.DC40 => "42G1", KonteynerTipi.HC40 => "45G1",
                KonteynerTipi.RF20 => "22R1", KonteynerTipi.RF40 => "45R1", KonteynerTipi.OT20 => "22U1",
                KonteynerTipi.FR40 => "45P3", _ => "22T6",
            };
            picFoto.Image = OrnekKameraGoruntusu.Olustur(secilen.KonteynerNo, iso, hasarli: rnd.Next(2) == 0, rnd);
            Temizle();
            lblNoDurum.Text = "Örnek görüntü oluşturuldu. Şimdi 'AI ile Analiz Et' düğmesine basın.";
        }

        private async void btnAnaliz_Click(object sender, EventArgs e)
        {
            if (picFoto.Image == null) { Ui.Bilgi("Önce bir fotoğraf yükleyin veya örnek görüntü oluşturun."); return; }
            if (!await ModelIndirForm.GerekirseIndir(FindForm(), OllamaIstemcisi.GorselModel, "Akıllı Kapı görüntü analizi")) return;

            Mesgul(true);
            try
            {
                _sonuc = await _analiz.AnalizEtAsync(JpegBaytlari(picFoto.Image, 1280));
                SonucuGoster(_sonuc);
                HasarUyarisiUret(_sonuc);
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
            finally
            {
                Mesgul(false);
            }
        }

        private void SonucuGoster(GorselAnalizSonucu s)
        {
            lblNo.Text = s.DogrulanmisNo ?? (string.IsNullOrEmpty(s.OkunanNo) ? "okunamadı" : s.OkunanNo);
            lblNo.Appearance.ForeColor = s.DogrulanmisNo != null ? Renk.Yesil : Renk.Kirmizi;
            lblNoDurum.Text = $"{s.NoDurumu}\nISO tip kodu: {(string.IsNullOrEmpty(s.IsoTipKodu) ? "-" : s.IsoTipKodu)}   •   " +
                              $"Mühür: {(s.MuhurGorunuyor ? "görünüyor" : "görünmüyor")}   •   Güven: %{s.GuvenYuzde}   •   {s.SureSaniye:0.0} sn";

            if (s.EslesenKonteyner is { } k)
            {
                lblEslesme.Text = $"Sistem kaydı: {k.Tip.Aciklama()}, {k.Durum.Aciklama()}, müşteri {k.Musteri?.Unvan ?? "-"}";
                lblEslesme.Appearance.ForeColor = DXSkinColors.ForeColors.Information;
            }
            else
            {
                lblEslesme.Text = s.DogrulanmisNo != null
                    ? "Bu numara sistemde kayıtlı değil — 'Kapı Girişini Kaydet' ile yeni konteyner olarak eklenebilir."
                    : "Numara doğrulanamadı; kayıt eşleştirilemedi.";
                lblEslesme.Appearance.ForeColor = DXSkinColors.ForeColors.Warning;
            }

            lblGenel.Text = $"Genel durum: {s.GenelDurum}" + (s.Hasarlar.Count > 0 ? $"  ({s.Hasarlar.Count} bulgu)" : "");
            lblGenel.Appearance.ForeColor = s.AgirHasar ? Renk.Kirmizi : s.Hasarlar.Count > 0 ? Renk.Turuncu : Renk.Yesil;

            gridHasar.DataSource = s.Hasarlar.Select(h => new { Bölge = h.Bolge, Tür = h.Tur, Şiddet = h.Siddet, Açıklama = h.Aciklama }).ToList();
            gvHasar.PopulateColumns();
            memoNot.Text = s.Notlar;
            btnGiris.Enabled = s.DogrulanmisNo != null;
        }

        /// <summary>Ağır hasar tespit edilen kayıtlı konteyner için otomatik uyarı oluşturur.</summary>
        private void HasarUyarisiUret(GorselAnalizSonucu s)
        {
            if (s.Hasarlar.Count == 0 || s.EslesenKonteyner == null) return;
            var ozet = string.Join("; ", s.Hasarlar.Select(h => $"{h.Bolge}: {h.Tur} ({h.Siddet})"));
            new AnomaliServisi().UyariEkle(s.AgirHasar ? UyariSeviyesi.Kritik : UyariSeviyesi.Uyari, "Hasar Tespiti",
                $"{s.EslesenKonteyner.KonteynerNo} kapıda hasarlı görüldü", $"Görüntü AI bulguları: {ozet}. EIR (ekipman değişim raporu) düzenlenmeli.",
                s.EslesenKonteyner.Id, "Görüntü AI");
            lblGenel.Text += "\n→ Uyarılar ekranına hasar kaydı eklendi.";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (_sonuc?.DogrulanmisNo is not { } no) return;
            var hasar = _sonuc.Hasarlar.Count == 0 ? "Görüntü AI: hasar yok"
                : "Görüntü AI hasar: " + string.Join("; ", _sonuc.Hasarlar.Select(h => $"{h.Bolge} {h.Tur}"));

            var k = new KonteynerServisi().NumaraIleGetir(no);
            if (k == null)
            {
                if (!Ui.Soru($"{no} sistemde kayıtlı değil. Önce yeni konteyner olarak kaydedilsin mi?")) return;
                using var kf = new KonteynerForm(null, no);
                if (kf.ShowDialog(this) != DialogResult.OK) return;
                k = new KonteynerServisi().NumaraIleGetir(no);
                if (k == null) return;
            }
            if (k.Durum is KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte)
            {
                Ui.Bilgi($"{no} zaten sahada ({k.Konum}).");
                return;
            }
            var tip = k.Durum == KonteynerDurumu.Beklenen ? HareketTipi.GemidenTahliye : HareketTipi.KapiGiris;
            using var f = new HareketForm(k.Id, oneriIleAc: true, baslangicTipi: tip, aciklama: hasar);
            if (f.ShowDialog(this) == DialogResult.OK)
            {
                Ui.Bilgi($"{no} için {tip.Aciklama().ToLower()} kaydedildi.");
                btnGiris.Enabled = false;
            }
        }

        private void Mesgul(bool mesgul)
        {
            progress.Visible = mesgul;
            btnAnaliz.Enabled = btnYukle.Enabled = btnOrnek.Enabled = !mesgul;
            if (mesgul) btnGiris.Enabled = false;
        }

        private static byte[] JpegBaytlari(Image img, int azamiKenar)
        {
            double oran = Math.Min(1.0, (double)azamiKenar / Math.Max(img.Width, img.Height));
            using var kucuk = new Bitmap(img, (int)(img.Width * oran), (int)(img.Height * oran));
            using var ms = new MemoryStream();
            kucuk.Save(ms, ImageFormat.Jpeg);
            return ms.ToArray();
        }
    }
}
