using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>Ana panodaki (dashboard) göstergeleri hesaplar.</summary>
public sealed class PanoServisi
{
    public PanoOzeti Ozet()
    {
        using var db = new LimanDbContext();
        var simdi = DateTime.Now;
        var bugun = simdi.Date;

        var sahadakiler = db.Konteynerler.AsNoTracking()
            .Where(k => k.Durum == KonteynerDurumu.Sahada || k.Durum == KonteynerDurumu.Gumrukte)
            .Select(k => new { k.Tip, k.Blok, k.SahaGirisTarihi, k.AyarSicaklik })
            .ToList();

        var durumlar = db.Konteynerler.AsNoTracking()
            .Where(k => k.Durum != KonteynerDurumu.TeslimEdildi && k.Durum != KonteynerDurumu.Yuklendi)
            .GroupBy(k => k.Durum).Select(g => new { g.Key, Adet = g.Count() }).ToList();

        var blokSayim = sahadakiler.Where(k => k.Blok != null).GroupBy(k => k.Blok!).ToDictionary(g => g.Key, g => g.Count());

        var basla = bugun.AddDays(-6);
        var hareketler = db.Hareketler.AsNoTracking().Where(h => h.Tarih >= basla)
            .Select(h => new { h.Tarih, h.Tip }).ToList();

        var son7 = new List<GunlukHareket>();
        for (int i = 0; i < 7; i++)
        {
            var gun = basla.AddDays(i);
            var o = hareketler.Where(h => h.Tarih.Date == gun).ToList();
            son7.Add(new GunlukHareket(gun, "Sahaya Giriş", o.Count(h => h.Tip is HareketTipi.GemidenTahliye or HareketTipi.KapiGiris)));
            son7.Add(new GunlukHareket(gun, "Sahadan Çıkış", o.Count(h => h.Tip is HareketTipi.GemiyeYukleme or HareketTipi.KapiCikis)));
        }

        return new PanoOzeti
        {
            SahadakiKonteyner = sahadakiler.Count,
            SahadakiTeu = sahadakiler.Sum(k => k.Tip.Teu()),
            SahaDolulukYuzde = Math.Round(100.0 * sahadakiler.Count(k => k.Blok != null) / SahaYapisi.ToplamKapasite, 1),
            RihtimdakiGemi = db.GemiZiyaretleri.Count(z => z.Durum == ZiyaretDurumu.Rihtimda),
            Beklenen48SaatGemi = db.GemiZiyaretleri.Count(z => z.Durum == ZiyaretDurumu.Planlandi && z.Eta <= simdi.AddHours(48)),
            AcikKritikUyari = db.Uyarilar.Count(u => !u.CozulduMu && u.Seviye == UyariSeviyesi.Kritik),
            AcikUyari = db.Uyarilar.Count(u => !u.CozulduMu),
            BugunkuHareket = hareketler.Count(h => h.Tarih >= bugun),
            OrtalamaBeklemeGun = sahadakiler.Count == 0 ? 0
                : Math.Round(sahadakiler.Where(k => k.SahaGirisTarihi != null).Average(k => (simdi - k.SahaGirisTarihi!.Value).TotalDays), 1),
            SogutmaliSahada = sahadakiler.Count(k => k.AyarSicaklik != null),
            DurumDagilimi = durumlar.OrderBy(d => d.Key).Select(d => new GrafikNoktasi(d.Key.Aciklama(), d.Adet)).ToList(),
            BlokDoluluk = SahaYapisi.Bloklar
                .Select(b => new GrafikNoktasi(b.Kod + " Bloğu", Math.Round(100.0 * blokSayim.GetValueOrDefault(b.Kod) / b.Kapasite, 1)))
                .ToList(),
            Son7Gun = son7,
        };
    }
}
