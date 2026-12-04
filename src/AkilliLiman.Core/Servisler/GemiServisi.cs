using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>Rıhtım planı (Scheduler) için randevu kaydı.</summary>
public sealed class RihtimRandevusu
{
    public int Id { get; set; }
    public int RihtimId { get; set; }
    public DateTime Baslangic { get; set; }
    public DateTime Bitis { get; set; }
    public string Konu { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public ZiyaretDurumu Durum { get; set; }
    public int RiskYuzde { get; set; }
}

public sealed class GemiServisi
{
    public List<ZiyaretSatir> ZiyaretleriListele(bool gecmisDahil)
    {
        using var db = new LimanDbContext();
        var tahmin = TahminServisi.Egit(db);
        var sinir = DateTime.Now.AddDays(-3);
        var ziyaretler = db.GemiZiyaretleri
            .Include(z => z.Gemi).Include(z => z.Rihtim)
            .Include(z => z.GelenKonteynerler).Include(z => z.GidenKonteynerler)
            .Where(z => gecmisDahil || z.Durum != ZiyaretDurumu.Ayrildi || z.Atd > sinir)
            .AsSplitQuery()
            .OrderBy(z => z.Durum == ZiyaretDurumu.Ayrildi).ThenBy(z => z.Eta)
            .ToList();

        return ziyaretler.Select(z =>
        {
            var (saat, risk, aciklama) = tahmin.GecikmeTahmini(z);
            bool aktif = z.Durum is ZiyaretDurumu.Planlandi or ZiyaretDurumu.Rihtimda;
            return new ZiyaretSatir
            {
                Id = z.Id,
                Gemi = z.Gemi.Ad,
                SeferNo = z.SeferNo,
                Hat = z.Gemi.Operator,
                Rihtim = z.Rihtim?.Kod,
                Durum = z.Durum.Aciklama(),
                Eta = z.Eta,
                Ata = z.Ata,
                Etd = z.Etd,
                Atd = z.Atd,
                Tahliye = $"{z.PlanlananTahliye} / {z.GelenKonteynerler.Count(k => k.Durum != KonteynerDurumu.Beklenen)}",
                Yukleme = $"{z.PlanlananYukleme} / {z.GidenKonteynerler.Count(k => k.Durum == KonteynerDurumu.Yuklendi)}",
                GecikmeRiski = aktif ? risk : null,
                TahminiGecikmeSaat = aktif ? saat : null,
                RiskAciklama = aktif ? aciklama : null,
            };
        }).ToList();
    }

    public List<RihtimRandevusu> RihtimPlani(DateTime baslangic, DateTime bitis)
    {
        using var db = new LimanDbContext();
        var tahmin = TahminServisi.Egit(db);
        var liste = db.GemiZiyaretleri
            .Include(z => z.Gemi).Include(z => z.Rihtim)
            .Include(z => z.GelenKonteynerler).Include(z => z.GidenKonteynerler)
            .Where(z => z.RihtimId != null && z.Durum != ZiyaretDurumu.Iptal)
            .AsSplitQuery()
            .ToList();

        return liste.Select(z =>
            {
                var (saat, risk, aciklama) = tahmin.GecikmeTahmini(z);
                var bas = z.Ata ?? z.Eta.AddHours(z.Durum == ZiyaretDurumu.Planlandi ? saat : 0);
                var son = z.Atd ?? z.Etd.AddHours(z.Durum == ZiyaretDurumu.Ayrildi ? 0 : saat);
                if (son <= bas) son = bas.AddHours(2);
                return new RihtimRandevusu
                {
                    Id = z.Id,
                    RihtimId = z.RihtimId!.Value,
                    Baslangic = bas,
                    Bitis = son,
                    Konu = $"{z.Gemi.Ad} ({z.SeferNo})",
                    Aciklama = $"{z.Durum.Aciklama()} | ETA {z.Eta:dd.MM HH:mm} → ETD {z.Etd:dd.MM HH:mm}" +
                               (string.IsNullOrEmpty(aciklama) ? "" : $"\nAI: {aciklama}"),
                    Durum = z.Durum,
                    RiskYuzde = risk,
                };
            })
            .Where(r => r.Bitis >= baslangic && r.Baslangic <= bitis)
            .ToList();
    }

    public GemiZiyareti? ZiyaretGetir(int id)
    {
        using var db = new LimanDbContext();
        return db.GemiZiyaretleri.AsNoTracking().FirstOrDefault(z => z.Id == id);
    }

    public void ZiyaretKaydet(GemiZiyareti g)
    {
        if (g.GemiId == 0) throw new InvalidOperationException("Gemi seçilmelidir.");
        if (string.IsNullOrWhiteSpace(g.SeferNo)) throw new InvalidOperationException("Sefer numarası girilmelidir.");
        if (g.Etd <= g.Eta) throw new InvalidOperationException("ETD, ETA'dan sonra olmalıdır.");
        if (g.Atd != null && g.Ata == null) throw new InvalidOperationException("ATD girilmeden önce ATA girilmelidir.");

        using var db = new LimanDbContext();
        if (g.RihtimId != null)
        {
            var gemi = db.Gemiler.First(x => x.Id == g.GemiId);
            var rihtim = db.Rihtimlar.First(x => x.Id == g.RihtimId);
            if (gemi.UzunlukM > rihtim.UzunlukM)
                throw new InvalidOperationException($"{gemi.Ad} ({gemi.UzunlukM} m), {rihtim.Kod} rıhtımına ({rihtim.UzunlukM} m) sığmaz.");
        }

        if (g.Id == 0)
        {
            db.GemiZiyaretleri.Add(g);
        }
        else
        {
            var m = db.GemiZiyaretleri.First(x => x.Id == g.Id);
            m.GemiId = g.GemiId;
            m.RihtimId = g.RihtimId;
            m.SeferNo = g.SeferNo;
            m.Eta = g.Eta;
            m.Etd = g.Etd;
            m.Ata = g.Ata;
            m.Atd = g.Atd;
            m.Durum = g.Durum;
            m.PlanlananTahliye = g.PlanlananTahliye;
            m.PlanlananYukleme = g.PlanlananYukleme;
            m.Notlar = g.Notlar;
        }
        db.SaveChanges();
    }

    /// <summary>Gemiyi rıhtıma yanaştırır (ATA) veya rıhtımdan ayırır (ATD).</summary>
    public void DurumDegistir(int ziyaretId, ZiyaretDurumu yeni, DateTime zaman)
    {
        using var db = new LimanDbContext();
        var z = db.GemiZiyaretleri.First(x => x.Id == ziyaretId);
        switch (yeni)
        {
            case ZiyaretDurumu.Rihtimda:
                if (z.Durum != ZiyaretDurumu.Planlandi) throw new InvalidOperationException("Yalnızca planlanan gemi yanaştırılabilir.");
                if (z.RihtimId == null) throw new InvalidOperationException("Önce rıhtım atanmalıdır.");
                bool dolu = db.GemiZiyaretleri.Any(x => x.Id != z.Id && x.RihtimId == z.RihtimId && x.Durum == ZiyaretDurumu.Rihtimda);
                if (dolu) throw new InvalidOperationException("Rıhtımda şu an başka bir gemi var.");
                z.Ata = zaman;
                break;
            case ZiyaretDurumu.Ayrildi:
                if (z.Durum != ZiyaretDurumu.Rihtimda) throw new InvalidOperationException("Yalnızca rıhtımdaki gemi ayrılabilir.");
                z.Atd = zaman;
                break;
            default:
                throw new InvalidOperationException("Desteklenmeyen durum geçişi.");
        }
        z.Durum = yeni;
        db.SaveChanges();
    }

    public void ZiyaretSil(int id)
    {
        using var db = new LimanDbContext();
        var z = db.GemiZiyaretleri.Include(x => x.GelenKonteynerler).Include(x => x.GidenKonteynerler)
                                  .FirstOrDefault(x => x.Id == id);
        if (z == null) return;
        if (z.GelenKonteynerler.Count + z.GidenKonteynerler.Count > 0)
            throw new InvalidOperationException("Bu ziyarete bağlı konteynerler var. Silmek yerine 'İptal' durumuna alın.");
        foreach (var u in db.Uyarilar.Where(u => u.GemiZiyaretiId == id)) u.GemiZiyaretiId = null;
        db.GemiZiyaretleri.Remove(z);
        db.SaveChanges();
    }

    public List<SecimOgesi> GemiSecenekleri()
    {
        using var db = new LimanDbContext();
        return db.Gemiler.AsNoTracking().OrderBy(g => g.Ad)
            .Select(g => new SecimOgesi(g.Id, g.Ad + " (" + g.UzunlukM + " m)")).ToList();
    }

    public List<SecimOgesi> RihtimSecenekleri()
    {
        using var db = new LimanDbContext();
        return db.Rihtimlar.AsNoTracking().Where(r => r.AktifMi).OrderBy(r => r.Kod)
            .Select(r => new SecimOgesi(r.Id, r.Kod + " - " + r.Ad)).ToList();
    }

    public List<Rihtim> Rihtimlar()
    {
        using var db = new LimanDbContext();
        return db.Rihtimlar.AsNoTracking().OrderBy(r => r.Kod).ToList();
    }

    /// <summary>Aktif (ayrılmamış) ziyaretler — konteyner formundaki geliş / gidiş seçimi için.</summary>
    public List<SecimOgesi> ZiyaretSecenekleri(bool ayrilanlarDahil = false)
    {
        using var db = new LimanDbContext();
        return db.GemiZiyaretleri.AsNoTracking().Include(z => z.Gemi)
            .Where(z => ayrilanlarDahil || (z.Durum != ZiyaretDurumu.Ayrildi && z.Durum != ZiyaretDurumu.Iptal))
            .OrderByDescending(z => z.Eta).ToList()
            .Select(z => new SecimOgesi(z.Id, $"{z.Gemi.Ad} | {z.SeferNo} | ETA {z.Eta:dd.MM.yyyy}"))
            .ToList();
    }
}
