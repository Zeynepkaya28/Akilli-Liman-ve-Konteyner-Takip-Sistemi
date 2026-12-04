using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.UI.Formlar;
using AkilliLiman.UI.Yardimcilar;

namespace AkilliLiman.UI.Moduller
{
    /// <summary>Saha ısı haritası, yığın içeriği ve IoT reefer sensör simülasyonu.</summary>
    public partial class SahaModulu : ModulTemel
    {
        private readonly KonteynerServisi _servis = new();
        private (string Blok, int Bay, int Sira)? _seciliYigin;

        public SahaModulu()
        {
            InitializeComponent();
            if (TasarimModu) return;
            Ui.GridHazirla(gvYigin, bulPaneli: false);
            Ui.Ikonla(btnYenile, Ui.Ikon.Yenile);
            Ui.Ikonla(btnSensor, Ui.Ikon.Sicaklik);
            Ui.Ikonla(btnHareket, Ui.Ikon.Hareket);
        }

        public override void Yenile()
        {
            if (TasarimModu) return;
            var yiginlar = _servis.Yiginlar();
            sahaHaritasi.VeriYukle(yiginlar);
            int toplam = yiginlar.Sum(y => y.Yukseklik);
            lblOzet.Text = $"Sahada {toplam} konteyner, {yiginlar.Count} dolu yığın  •  Kapasite {SahaYapisi.ToplamKapasite}  •  " +
                           $"Doluluk %{100.0 * toplam / SahaYapisi.ToplamKapasite:0.#}";
            YiginiGoster();
        }

        private void sahaHaritasi_YiginSecildi(string blok, int bay, int sira)
        {
            _seciliYigin = (blok, bay, sira);
            YiginiGoster();
        }

        private void YiginiGoster()
        {
            if (_seciliYigin is not { } y)
            {
                Ui.Bagla(gridYigin, new List<KonteynerSatir>());
                return;
            }
            var liste = _servis.YiginIcerigi(y.Blok, y.Bay, y.Sira);
            grpYigin.Text = $"{y.Blok} bloğu • Bay {y.Bay:00} • Sıra {y.Sira:00}  —  {liste.Count} konteyner (üstten alta)";
            Ui.Bagla(gridYigin, liste, k => k.Id);
            // Dar panelde yalnızca önemli sütunları göster
            string[] gorunur =
            {
                nameof(KonteynerSatir.Konum), nameof(KonteynerSatir.KonteynerNo), nameof(KonteynerSatir.Tip),
                nameof(KonteynerSatir.Musteri), nameof(KonteynerSatir.BrutAgirlikKg), nameof(KonteynerSatir.Imdg),
                nameof(KonteynerSatir.OlculenSicaklik), nameof(KonteynerSatir.Durum),
            };
            foreach (DevExpress.XtraGrid.Columns.GridColumn kol in gvYigin.Columns)
                kol.Visible = gorunur.Contains(kol.FieldName);
            for (int i = 0; i < gorunur.Length; i++)
                if (gvYigin.Columns[gorunur[i]] is { } kol) kol.VisibleIndex = i;
        }

        private void btnSensor_Click(object sender, EventArgs e)
        {
            try
            {
                int adet = _servis.SensorOlcumuSimuleEt();
                var sonuc = new AnomaliServisi().Tara();
                Yenile();
                Ui.Bilgi($"{adet} soğutmalı konteynerden yeni sıcaklık ölçümü alındı.\n" +
                         $"Anomali taraması: {sonuc.Yeni} yeni uyarı, {sonuc.OtomatikCozulen} uyarı otomatik çözüldü.");
            }
            catch (Exception ex)
            {
                Ui.Hata(ex);
            }
        }

        private void btnHareket_Click(object sender, EventArgs e)
        {
            if (Ui.Secili<KonteynerSatir>(gridYigin) is not { } k)
            {
                Ui.Bilgi("Önce haritadan bir yığın, ardından sağdaki listeden bir konteyner seçin.");
                return;
            }
            using var f = new HareketForm(k.Id, oneriIleAc: true);
            if (f.ShowDialog(this) == DialogResult.OK) Yenile();
        }

        private void btnYenile_Click(object sender, EventArgs e) => Yenile();
    }
}
