using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>
/// Kural tabanlı anomali tespit motoru. Tüm liman verisini tarar, yeni uyarılar üretir,
/// koşulu ortadan kalkan uyarıları otomatik olarak "çözüldü" işaretler.
/// </summary>
public sealed class AnomaliServisi
{
    public const string KaynakKural = "Kural Motoru";

    public sealed record TaramaSonucu(int Yeni, int OtomatikCozulen, int ToplamAcik);

    private sealed record Bulgu(string Anahtar, UyariSeviyesi Seviye, string Kategori, string Baslik, string Detay,
        int? KonteynerId = null, int? ZiyaretId = null);

    public TaramaSonucu Tara()
    {
        using var db = new LimanDbContext();
        var tahmin = TahminServisi.Egit(db);
        var simdi = DateTime.Now;
        var bulgular = new List<Bulgu>();

        var ziyaretler = db.GemiZiyaretleri.Include(z => z.Gemi).Include(z => z.Rihtim).ToList();
        var aktifKonteynerler = db.Konteynerler
            .Where(k => k.Durum != KonteynerDurumu.TeslimEdildi && k.Durum != KonteynerDurumu.Yuklendi)
            .ToList();

        foreach (var k in aktifKonteynerler)
        {
            bool sahada = k.Durum is KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte;

            // 1) Reefer sıcaklık sapması
            if (sahada && k.AyarSicaklik != null && k.OlculenSicaklik != null)
            {
                double sapma = k.OlculenSicaklik.Value - k.AyarSicaklik.Value;
                if (Math.Abs(sapma) > 2.5)
                    bulgular.Add(new Bulgu($"SICAKLIK-{k.Id}",
                        Math.Abs(sapma) > 4 ? UyariSeviyesi.Kritik : UyariSeviyesi.Uyari,
                        "Soğuk Zincir", $"{k.KonteynerNo} sıcaklık sapması {sapma:+0.0;-0.0} °C",
                        $"Ayar {k.AyarSicaklik:0.0} °C, ölçülen {k.OlculenSicaklik:0.0} °C (konum {k.Konum}). " +
                        "Reefer ünitesi ve priz bağlantısı kontrol edilmeli, yük sahibine bilgi verilmeli.", k.Id));
            }

            // 2) Reefer prizsiz alanda
            if (sahada && k.SahadaMi && k.Tip.SogutmaliMi() && k.YukDurumu == YukDurumu.Dolu
                && !(SahaYapisi.Blok(k.Blok)?.SogutmaliPriz ?? false))
                bulgular.Add(new Bulgu($"PRIZ-{k.Id}", UyariSeviyesi.Uyari, "Soğuk Zincir",
                    $"{k.KonteynerNo} prizsiz alanda", $"Dolu soğutmalı konteyner {k.Konum} konumunda; R bloğuna taşınmalı.", k.Id));

            // 3) Tehlikeli madde ayrıştırma
            if (sahada && k.SahadaMi && k.TehlikeliMi && !(SahaYapisi.Blok(k.Blok)?.TehlikeliMaddeAlani ?? false))
                bulgular.Add(new Bulgu($"IMDG-{k.Id}", UyariSeviyesi.Kritik, "Tehlikeli Madde",
                    $"{k.KonteynerNo} (IMDG {k.ImdgSinifi}) tehlikeli madde alanı dışında",
                    $"Konteyner {k.Konum} konumunda. IMDG ayrıştırma kurallarına göre derhal H bloğuna taşınmalı.", k.Id));

            // 4) Aşırı ağırlık
            if (k.BrutAgirlikKg > k.Tip.AzamiBrutKg())
                bulgular.Add(new Bulgu($"AGIRLIK-{k.Id}", UyariSeviyesi.Kritik, "Güvenlik",
                    $"{k.KonteynerNo} azami brüt ağırlığı aşıyor",
                    $"Beyan {k.BrutAgirlikKg:N0} kg, izin verilen {k.Tip.AzamiBrutKg():N0} kg. VGM tekrar doğrulanmalı.", k.Id));

            // 5) Uzun bekleme
            if (sahada && k.SahaGirisTarihi != null)
            {
                double gun = (simdi - k.SahaGirisTarihi.Value).TotalDays;
                var (beklenen, _) = tahmin.BeklemeTahmini(k);
                double esik = Math.Max(14, beklenen * 2.5);
                if (gun > esik)
                    bulgular.Add(new Bulgu($"BEKLEME-{k.Id}", gun > 25 ? UyariSeviyesi.Uyari : UyariSeviyesi.Bilgi, "Saha Verimliliği",
                        $"{k.KonteynerNo} {gun:0} gündür sahada",
                        $"Benzer konteynerler ortalama {beklenen:0.#} günde çıkıyor. Müşteriye ardiye bildirimi yapılmalı.", k.Id));
            }

            // 6) Gemi ayrıldı ama konteyner tahliye edilmedi (ROB)
            if (k.Durum == KonteynerDurumu.Beklenen && k.GelisZiyaretiId != null)
            {
                var z = ziyaretler.First(x => x.Id == k.GelisZiyaretiId);
                if (z.Durum == ZiyaretDurumu.Ayrildi)
                    bulgular.Add(new Bulgu($"ROB-{k.Id}", UyariSeviyesi.Uyari, "Operasyon",
                        $"{k.KonteynerNo} tahliye edilmeden gemi ayrıldı",
                        $"{z.Gemi.Ad} ({z.SeferNo}) {z.Atd:dd.MM HH:mm} tarihinde ayrıldı. Manifest kontrol edilmeli.", k.Id, z.Id));
            }

            // 7) İhracat konteyneri gemisini kaçırdı
            if (sahada && k.GidisZiyaretiId != null)
            {
                var z = ziyaretler.First(x => x.Id == k.GidisZiyaretiId);
                if (z.Durum == ZiyaretDurumu.Ayrildi)
                    bulgular.Add(new Bulgu($"KACIRDI-{k.Id}", UyariSeviyesi.Uyari, "Operasyon",
                        $"{k.KonteynerNo} gemisini kaçırdı",
                        $"{z.Gemi.Ad} ayrıldı ancak konteyner hâlâ sahada ({k.Konum}). Yeni sefere atanmalı.", k.Id, z.Id));
            }
        }

        foreach (var z in ziyaretler.Where(z => z.Durum is ZiyaretDurumu.Planlandi or ZiyaretDurumu.Rihtimda))
        {
            // 8) ETA geçti, gemi gelmedi
            if (z.Durum == ZiyaretDurumu.Planlandi && z.Eta < simdi.AddHours(-2))
                bulgular.Add(new Bulgu($"ETA-{z.Id}", UyariSeviyesi.Uyari, "Gemi Trafiği",
                    $"{z.Gemi.Ad} ETA'yı {(simdi - z.Eta).TotalHours:0} saat aştı",
                    $"Beklenen varış {z.Eta:dd.MM HH:mm}. Acente ile iletişime geçilip yeni ETA alınmalı; rıhtım planı güncellenmeli.", null, z.Id));

            // 9) ETD geçti, gemi hâlâ rıhtımda
            if (z.Durum == ZiyaretDurumu.Rihtimda && z.Etd < simdi)
                bulgular.Add(new Bulgu($"ETD-{z.Id}", UyariSeviyesi.Uyari, "Gemi Trafiği",
                    $"{z.Gemi.Ad} kalkış saatini aştı",
                    $"ETD {z.Etd:dd.MM HH:mm}. Sonraki rıhtım planlaması etkilenebilir.", null, z.Id));

            // 10) Rıhtım çakışması
            if (z.RihtimId == null) continue;
            var (zBas, zSon) = Aralik(z);
            foreach (var d in ziyaretler.Where(d => d.Id > z.Id && d.RihtimId == z.RihtimId
                                                   && d.Durum is ZiyaretDurumu.Planlandi or ZiyaretDurumu.Rihtimda))
            {
                var (dBas, dSon) = Aralik(d);
                if (zBas < dSon && dBas < zSon)
                    bulgular.Add(new Bulgu($"CAKISMA-{Math.Min(z.Id, d.Id)}-{Math.Max(z.Id, d.Id)}", UyariSeviyesi.Kritik, "Rıhtım Planı",
                        $"{z.Rihtim!.Kod} rıhtımında çakışma: {z.Gemi.Ad} / {d.Gemi.Ad}",
                        $"{z.Gemi.Ad}: {zBas:dd.MM HH:mm}-{zSon:dd.MM HH:mm}, {d.Gemi.Ad}: {dBas:dd.MM HH:mm}-{dSon:dd.MM HH:mm}. " +
                        "Gemilerden biri başka rıhtıma alınmalı veya saati kaydırılmalı.", null, z.Id));
            }
        }

        // 11) Blok doluluğu
        var dolulukSayim = aktifKonteynerler.Where(k => k.Blok != null).GroupBy(k => k.Blok!).ToDictionary(g => g.Key, g => g.Count());
        foreach (var b in SahaYapisi.Bloklar)
        {
            double oran = dolulukSayim.GetValueOrDefault(b.Kod) / (double)b.Kapasite;
            if (oran >= 0.85)
                bulgular.Add(new Bulgu($"DOLULUK-{b.Kod}", oran >= 0.95 ? UyariSeviyesi.Kritik : UyariSeviyesi.Uyari, "Saha Kapasitesi",
                    $"{b.Ad} %{oran * 100:0} dolu", "Yeni gelen konteynerler için alternatif blok planlanmalı.", null, null));
        }

        // --- Uyarı tablosunu güncelle ---
        var acikKural = db.Uyarilar.Where(u => !u.CozulduMu && u.Kaynak == KaynakKural).ToList();
        var acikAnahtarlar = acikKural.Select(u => u.Anahtar).ToHashSet();
        var guncelAnahtarlar = bulgular.Select(b => b.Anahtar).ToHashSet();

        int yeni = 0;
        foreach (var b in bulgular.DistinctBy(b => b.Anahtar).Where(b => !acikAnahtarlar.Contains(b.Anahtar)))
        {
            db.Uyarilar.Add(new Uyari
            {
                Tarih = simdi, Seviye = b.Seviye, Kategori = b.Kategori, Baslik = b.Baslik, Detay = b.Detay,
                KonteynerId = b.KonteynerId, GemiZiyaretiId = b.ZiyaretId, Kaynak = KaynakKural, Anahtar = b.Anahtar,
            });
            yeni++;
        }

        int cozulen = 0;
        foreach (var u in acikKural.Where(u => !guncelAnahtarlar.Contains(u.Anahtar)))
        {
            u.CozulduMu = true;
            u.CozulmeTarihi = simdi;
            cozulen++;
        }

        db.SaveChanges();
        return new TaramaSonucu(yeni, cozulen, db.Uyarilar.Count(u => !u.CozulduMu));
    }

    private static (DateTime, DateTime) Aralik(GemiZiyareti z) => (z.Ata ?? z.Eta, z.Atd ?? z.Etd);

    public List<UyariSatir> Listele(bool cozulenlerDahil)
    {
        using var db = new LimanDbContext();
        return db.Uyarilar.AsNoTracking()
            .Include(u => u.Konteyner).Include(u => u.GemiZiyareti).ThenInclude(z => z!.Gemi)
            .Where(u => cozulenlerDahil || !u.CozulduMu)
            .OrderBy(u => u.CozulduMu).ThenByDescending(u => u.Seviye).ThenByDescending(u => u.Tarih)
            .ToList()
            .Select(u => new UyariSatir
            {
                Id = u.Id,
                Tarih = u.Tarih,
                Seviye = u.Seviye.Aciklama(),
                Kategori = u.Kategori,
                Baslik = u.Baslik,
                Detay = u.Detay,
                Ilgili = u.Konteyner?.KonteynerNo ?? u.GemiZiyareti?.Gemi.Ad,
                Kaynak = u.Kaynak,
                Cozuldu = u.CozulduMu,
            }).ToList();
    }

    public Uyari? Getir(int id)
    {
        using var db = new LimanDbContext();
        return db.Uyarilar.AsNoTracking().Include(u => u.Konteyner).Include(u => u.GemiZiyareti).ThenInclude(z => z!.Gemi)
            .FirstOrDefault(u => u.Id == id);
    }

    /// <summary>Kural motoru dışındaki kaynaklardan (ör. Görüntü AI) gelen uyarıyı ekler.</summary>
    public void UyariEkle(UyariSeviyesi seviye, string kategori, string baslik, string detay, int? konteynerId, string kaynak)
    {
        using var db = new LimanDbContext();
        var anahtar = $"{kaynak}-{kategori}-{konteynerId}-{DateTime.Now:yyyyMMddHHmm}";
        db.Uyarilar.Add(new Uyari
        {
            Tarih = DateTime.Now, Seviye = seviye, Kategori = kategori, Baslik = baslik, Detay = detay,
            KonteynerId = konteynerId, Kaynak = kaynak, Anahtar = anahtar.Length > 100 ? anahtar[..100] : anahtar,
        });
        db.SaveChanges();
    }

    public void CozulduIsaretle(IEnumerable<int> idler)
    {
        using var db = new LimanDbContext();
        var liste = idler.ToList();
        foreach (var u in db.Uyarilar.Where(u => liste.Contains(u.Id)))
        {
            u.CozulduMu = true;
            u.CozulmeTarihi = DateTime.Now;
        }
        db.SaveChanges();
    }
}
