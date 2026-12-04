using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>Hareket kaydı için ekrandan gelen bilgiler.</summary>
public sealed class HareketGirdisi
{
    public int KonteynerId { get; set; }
    public HareketTipi Tip { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public string? HedefBlok { get; set; }
    public int? HedefBay { get; set; }
    public int? HedefSira { get; set; }
    public int? GemiZiyaretiId { get; set; }
    public string? Ekipman { get; set; }
    public string? Operator { get; set; }
    public string? Aciklama { get; set; }
}

public sealed class KonteynerServisi
{
    /// <summary>Konteyner listesi. sadeceAktif=true ise teslim edilen / yüklenenler hariç.</summary>
    public List<KonteynerSatir> Listele(bool sadeceAktif)
    {
        using var db = new LimanDbContext();
        var tahmin = TahminServisi.Egit(db);
        // Ziyaretleri ve tüm konteynerleri aynı context'e yükle: EF ilişkileri otomatik bağlar,
        // böylece tahmin modeli gemilerin kalan iş yükünü (tahliye/yükleme) hesaplayabilir.
        db.GemiZiyaretleri.Include(z => z.Gemi).Include(z => z.Rihtim).Load();
        var tumu = db.Konteynerler.Include(k => k.Musteri).ToList();

        var liste = tumu
            .Where(k => !sadeceAktif || (k.Durum != KonteynerDurumu.TeslimEdildi && k.Durum != KonteynerDurumu.Yuklendi))
            .OrderBy(k => k.KonteynerNo);

        var simdi = DateTime.Now;
        return liste.Select(k => new KonteynerSatir
        {
            Id = k.Id,
            KonteynerNo = k.KonteynerNo,
            Tip = k.Tip.Aciklama(),
            Yuk = k.YukDurumu.Aciklama(),
            Yon = k.Yon.Aciklama(),
            Durum = k.Durum.Aciklama(),
            Konum = k.Konum,
            Musteri = k.Musteri?.Unvan,
            BrutAgirlikKg = k.BrutAgirlikKg,
            Imdg = k.ImdgSinifi,
            AyarSicaklik = k.AyarSicaklik,
            OlculenSicaklik = k.OlculenSicaklik,
            SahaGiris = k.SahaGirisTarihi,
            BeklemeGun = k.SahaGirisTarihi == null ? null
                : Math.Round(((k.SahaCikisTarihi ?? simdi) - k.SahaGirisTarihi.Value).TotalDays, 1),
            TahminiCikis = tahmin.TahminiCikis(k),
            GelisGemi = k.GelisZiyareti?.Gemi.Ad,
            GidisGemi = k.GidisZiyareti?.Gemi.Ad,
        }).ToList();
    }

    public Konteyner? Getir(int id)
    {
        using var db = new LimanDbContext();
        return db.Konteynerler.AsNoTracking().Include(k => k.Musteri).FirstOrDefault(k => k.Id == id);
    }

    public Konteyner? NumaraIleGetir(string no)
    {
        using var db = new LimanDbContext();
        return db.Konteynerler.AsNoTracking().FirstOrDefault(k => k.KonteynerNo == no);
    }

    public List<HareketSatir> Hareketler(int konteynerId)
    {
        using var db = new LimanDbContext();
        return db.Hareketler.AsNoTracking().Where(h => h.KonteynerId == konteynerId)
            .OrderByDescending(h => h.Tarih).ToList()
            .Select(h => new HareketSatir
            {
                Tarih = h.Tarih,
                Tip = h.Tip.Aciklama(),
                Konumdan = h.Konumdan,
                Konuma = h.Konuma,
                Ekipman = h.Ekipman,
                Operator = h.Operator,
                Aciklama = h.Aciklama,
            }).ToList();
    }

    /// <summary>Konteyner ekler veya günceller. Konum ve durum yalnızca hareketlerle değişir.</summary>
    public void Kaydet(Konteyner girdi)
    {
        girdi.KonteynerNo = girdi.KonteynerNo.Trim().ToUpperInvariant();
        if (!Iso6346.GecerliMi(girdi.KonteynerNo, out var hata))
            throw new InvalidOperationException(hata);
        if (girdi.BrutAgirlikKg <= 0)
            throw new InvalidOperationException("Brüt ağırlık sıfırdan büyük olmalıdır.");

        using var db = new LimanDbContext();
        if (db.Konteynerler.Any(k => k.KonteynerNo == girdi.KonteynerNo && k.Id != girdi.Id))
            throw new InvalidOperationException($"{girdi.KonteynerNo} numaralı konteyner zaten kayıtlı.");

        if (!girdi.Tip.SogutmaliMi()) { girdi.AyarSicaklik = null; girdi.OlculenSicaklik = null; }

        if (girdi.Id == 0)
        {
            girdi.Durum = KonteynerDurumu.Beklenen;
            db.Konteynerler.Add(girdi);
        }
        else
        {
            var mevcut = db.Konteynerler.First(k => k.Id == girdi.Id);
            mevcut.KonteynerNo = girdi.KonteynerNo;
            mevcut.Tip = girdi.Tip;
            mevcut.YukDurumu = girdi.YukDurumu;
            mevcut.Yon = girdi.Yon;
            mevcut.BrutAgirlikKg = girdi.BrutAgirlikKg;
            mevcut.MusteriId = girdi.MusteriId;
            mevcut.ImdgSinifi = string.IsNullOrWhiteSpace(girdi.ImdgSinifi) ? null : girdi.ImdgSinifi;
            mevcut.AyarSicaklik = girdi.AyarSicaklik;
            mevcut.MuhurNo = girdi.MuhurNo;
            mevcut.GelisZiyaretiId = girdi.GelisZiyaretiId;
            mevcut.GidisZiyaretiId = girdi.GidisZiyaretiId;
            mevcut.Aciklama = girdi.Aciklama;
        }
        db.SaveChanges();
    }

    public void Sil(int id)
    {
        using var db = new LimanDbContext();
        var k = db.Konteynerler.FirstOrDefault(x => x.Id == id);
        if (k == null) return;
        if (k.SahadaMi && db.Konteynerler.Any(x => x.Blok == k.Blok && x.Bay == k.Bay && x.Sira == k.Sira && x.Kat > k.Kat))
            throw new InvalidOperationException("Konteynerin üzerinde başka konteyner var. Önce üsttekileri taşıyın.");
        foreach (var u in db.Uyarilar.Where(u => u.KonteynerId == id)) u.KonteynerId = null;
        db.Konteynerler.Remove(k);
        db.SaveChanges();
    }

    /// <summary>Hareketi kaydeder ve konteynerin durum / konum bilgisini günceller.</summary>
    public void HareketKaydet(HareketGirdisi g)
    {
        using var db = new LimanDbContext();
        var k = db.Konteynerler.Include(x => x.GelisZiyareti).ThenInclude(z => z!.Gemi)
                               .Include(x => x.GidisZiyareti).ThenInclude(z => z!.Gemi)
                               .First(x => x.Id == g.KonteynerId);
        string eskiKonum = k.Konum;
        string? hedef = null;

        void SahayaYerlestir()
        {
            if (string.IsNullOrEmpty(g.HedefBlok) || g.HedefBay is null || g.HedefSira is null)
                throw new InvalidOperationException("Hedef blok, bay ve sıra seçilmelidir.");
            var blok = SahaYapisi.Blok(g.HedefBlok) ?? throw new InvalidOperationException("Geçersiz blok.");
            if (g.HedefBay < 1 || g.HedefBay > blok.BaySayisi || g.HedefSira < 1 || g.HedefSira > blok.SiraSayisi)
                throw new InvalidOperationException($"{blok.Kod} bloğunda bay 1-{blok.BaySayisi}, sıra 1-{blok.SiraSayisi} aralığında olmalıdır.");
            if (k.Tip.SogutmaliMi() && k.YukDurumu == YukDurumu.Dolu && !blok.SogutmaliPriz)
                throw new InvalidOperationException("Dolu soğutmalı konteyner yalnızca prizli bloğa (R) konabilir.");
            if (k.TehlikeliMi && !blok.TehlikeliMaddeAlani)
                throw new InvalidOperationException("Tehlikeli madde (IMDG) içeren konteyner yalnızca H bloğuna konabilir.");

            int yukseklik = db.Konteynerler.Count(x => x.Id != k.Id && x.Blok == g.HedefBlok && x.Bay == g.HedefBay && x.Sira == g.HedefSira);
            if (yukseklik >= blok.AzamiKat)
                throw new InvalidOperationException($"Seçilen yığın dolu ({blok.AzamiKat} kat).");
            SahadanCikar();
            k.Blok = g.HedefBlok; k.Bay = g.HedefBay; k.Sira = g.HedefSira; k.Kat = yukseklik + 1;
            hedef = k.Konum;
        }

        void SahadanCikar()
        {
            if (!k.SahadaMi) return;
            bool ustundeVar = db.Konteynerler.Any(x => x.Id != k.Id && x.Blok == k.Blok && x.Bay == k.Bay && x.Sira == k.Sira && x.Kat > k.Kat);
            if (ustundeVar)
                throw new InvalidOperationException($"{k.Konum} konumundaki konteynerin üzerinde başka konteyner var. Önce üsttekileri taşıyın (rehandle).");
            k.Blok = null; k.Bay = null; k.Sira = null; k.Kat = null;
        }

        switch (g.Tip)
        {
            case HareketTipi.GemidenTahliye:
                if (k.Durum != KonteynerDurumu.Beklenen)
                    throw new InvalidOperationException("Yalnızca 'Beklenen' durumundaki konteyner gemiden tahliye edilebilir.");
                SahayaYerlestir();
                k.Durum = KonteynerDurumu.Sahada;
                k.SahaGirisTarihi = g.Tarih;
                k.SahaCikisTarihi = null;
                eskiKonum = k.GelisZiyareti != null ? $"Gemi: {k.GelisZiyareti.Gemi.Ad}" : "Gemi";
                break;

            case HareketTipi.KapiGiris:
                if (k.Durum is KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte)
                    throw new InvalidOperationException("Konteyner zaten sahada.");
                SahayaYerlestir();
                k.Durum = KonteynerDurumu.Sahada;
                k.SahaGirisTarihi = g.Tarih;
                k.SahaCikisTarihi = null;
                eskiKonum = "Kapı";
                break;

            case HareketTipi.SahaIciTasima:
                if (!k.SahadaMi) throw new InvalidOperationException("Konteyner sahada değil.");
                SahayaYerlestir();
                break;

            case HareketTipi.GemiyeYukleme:
                if (k.Durum != KonteynerDurumu.Sahada)
                    throw new InvalidOperationException("Yalnızca sahadaki (gümrük engeli olmayan) konteyner yüklenebilir.");
                if (g.GemiZiyaretiId != null) k.GidisZiyaretiId = g.GemiZiyaretiId;
                SahadanCikar();
                k.Durum = KonteynerDurumu.Yuklendi;
                k.SahaCikisTarihi = g.Tarih;
                var gemiAd = db.GemiZiyaretleri.Include(z => z.Gemi).FirstOrDefault(z => z.Id == k.GidisZiyaretiId)?.Gemi.Ad;
                hedef = gemiAd != null ? $"Gemi: {gemiAd}" : "Gemi";
                break;

            case HareketTipi.KapiCikis:
                if (k.Durum != KonteynerDurumu.Sahada)
                    throw new InvalidOperationException("Yalnızca sahadaki (gümrük engeli olmayan) konteyner kapıdan çıkabilir.");
                SahadanCikar();
                k.Durum = KonteynerDurumu.TeslimEdildi;
                k.SahaCikisTarihi = g.Tarih;
                hedef = "Kapı";
                break;

            case HareketTipi.GumrukKontrol:
                if (k.Durum != KonteynerDurumu.Sahada) throw new InvalidOperationException("Konteyner sahada olmalıdır.");
                k.Durum = KonteynerDurumu.Gumrukte;
                hedef = k.Konum;
                break;

            case HareketTipi.GumrukOnay:
                if (k.Durum != KonteynerDurumu.Gumrukte) throw new InvalidOperationException("Konteyner gümrükte değil.");
                k.Durum = KonteynerDurumu.Sahada;
                hedef = k.Konum;
                break;
        }

        k.Hareketler.Add(new Hareket
        {
            Tip = g.Tip,
            Tarih = g.Tarih,
            Konumdan = eskiKonum == "-" ? null : eskiKonum,
            Konuma = hedef,
            Ekipman = g.Ekipman,
            Operator = g.Operator,
            Aciklama = g.Aciklama,
        });
        db.SaveChanges();
    }

    /// <summary>Saha haritası için tüm dolu yığınların özeti.</summary>
    public List<YiginBilgisi> Yiginlar()
    {
        using var db = new LimanDbContext();
        var uyariliIdler = db.Uyarilar.Where(u => !u.CozulduMu && u.KonteynerId != null)
            .Select(u => u.KonteynerId!.Value).ToHashSet();
        return db.Konteynerler.AsNoTracking()
            .Where(k => k.Blok != null && k.Bay != null && k.Sira != null)
            .Select(k => new { k.Id, k.Blok, k.Bay, k.Sira, k.Tip, k.ImdgSinifi })
            .ToList()
            .GroupBy(k => (k.Blok!, k.Bay!.Value, k.Sira!.Value))
            .Select(g => new YiginBilgisi(g.Key.Item1, g.Key.Item2, g.Key.Item3, g.Count(),
                g.Any(x => x.Tip.SogutmaliMi()),
                g.Any(x => !string.IsNullOrEmpty(x.ImdgSinifi)),
                g.Any(x => uyariliIdler.Contains(x.Id))))
            .ToList();
    }

    public List<KonteynerSatir> YiginIcerigi(string blok, int bay, int sira)
    {
        using var db = new LimanDbContext();
        return db.Konteynerler.AsNoTracking().Include(k => k.Musteri)
            .Where(k => k.Blok == blok && k.Bay == bay && k.Sira == sira)
            .OrderByDescending(k => k.Kat).ToList()
            .Select(k => new KonteynerSatir
            {
                Id = k.Id,
                KonteynerNo = k.KonteynerNo,
                Tip = k.Tip.Aciklama(),
                Yuk = k.YukDurumu.Aciklama(),
                Yon = k.Yon.Aciklama(),
                Durum = k.Durum.Aciklama(),
                Konum = k.Konum,
                Musteri = k.Musteri?.Unvan,
                BrutAgirlikKg = k.BrutAgirlikKg,
                Imdg = k.ImdgSinifi,
                AyarSicaklik = k.AyarSicaklik,
                OlculenSicaklik = k.OlculenSicaklik,
                SahaGiris = k.SahaGirisTarihi,
            }).ToList();
    }

    public List<SecimOgesi> MusteriSecenekleri()
    {
        using var db = new LimanDbContext();
        return db.Musteriler.AsNoTracking().OrderBy(m => m.Unvan).Select(m => new SecimOgesi(m.Id, m.Unvan)).ToList();
    }

    /// <summary>
    /// IoT sensör simülasyonu: soğutmalı konteynerlere yeni sıcaklık ölçümü yazar.
    /// Gerçek sistemde bu veri reefer izleme sisteminden (RCD) gelir.
    /// </summary>
    public int SensorOlcumuSimuleEt()
    {
        using var db = new LimanDbContext();
        var rnd = new Random();
        var reeferlar = db.Konteynerler.Where(k => k.AyarSicaklik != null &&
            (k.Durum == KonteynerDurumu.Sahada || k.Durum == KonteynerDurumu.Gumrukte)).ToList();
        foreach (var k in reeferlar)
        {
            var sapma = (k.OlculenSicaklik ?? k.AyarSicaklik!.Value) - k.AyarSicaklik!.Value;
            // Sapma küçükse ayar değerine döner, büyükse (arızalı ünite) sürüklenmeye devam eder; nadiren yeni arıza
            double yeniSapma = Math.Abs(sapma) > 2.5 ? sapma + (rnd.NextDouble() - 0.3) * 0.8
                             : rnd.Next(200) == 0 ? 3 + rnd.NextDouble() * 2
                             : sapma * 0.5 + (rnd.NextDouble() - 0.5) * 0.6;
            k.OlculenSicaklik = Math.Round(k.AyarSicaklik.Value + yeniSapma, 1);
            k.SonOlcumZamani = DateTime.Now;
        }
        db.SaveChanges();
        return reeferlar.Count;
    }
}
