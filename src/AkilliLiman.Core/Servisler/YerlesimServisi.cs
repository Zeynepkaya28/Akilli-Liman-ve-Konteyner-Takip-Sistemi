using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>
/// Akıllı saha yerleşim motoru. Bir konteyner için tüm uygun yığınları puanlar:
///  - Güvenlik kuralları (reefer → prizli blok, IMDG → tehlikeli madde bloğu) — zorunlu
///  - Yeniden elleçleme (rehandle) riski: altta, bu konteynerden ÖNCE çıkacak konteyner olmamalı
///  - Ağırlık dengesi: ağır konteyner hafifin üstüne konmamalı, ağırlar alt katlara
///  - Gruplama: aynı gemiye gidecek ihracat konteynerleri aynı bay'de toplanmalı
///  - Blok tercihi: ithalat A/B, ihracat C/D, boşlar D
/// Çıkış tahmini için <see cref="TahminServisi"/> kullanılır.
/// </summary>
public sealed class YerlesimServisi
{
    public List<YerlesimOnerisi> Oner(int konteynerId, int adet = 5)
    {
        using var db = new LimanDbContext();
        var k = db.Konteynerler.Include(x => x.GidisZiyareti).First(x => x.Id == konteynerId);
        return Oner(db, k, adet);
    }

    public List<YerlesimOnerisi> Oner(LimanDbContext db, Konteyner k, int adet = 5)
    {
        var tahmin = TahminServisi.Egit(db);
        db.GemiZiyaretleri.Include(z => z.Gemi).Include(z => z.Rihtim).Load();
        var sahadakiler = db.Konteynerler.Where(x => x.Blok != null && x.Id != k.Id).ToList();

        // Değerlendirilen konteynerin sahaya bugün girdiği varsayımıyla tahmini çıkışı
        var sanal = new Konteyner
        {
            MusteriId = k.MusteriId, Yon = k.Yon, Tip = k.Tip, YukDurumu = k.YukDurumu,
            Durum = KonteynerDurumu.Sahada, GidisZiyareti = k.GidisZiyareti,
            SahaGirisTarihi = k.SahaGirisTarihi ?? DateTime.Now,
        };
        var benimCikis = tahmin.TahminiCikis(sanal) ?? DateTime.Now.AddDays(5);

        var yiginlar = sahadakiler.GroupBy(x => (x.Blok!, x.Bay!.Value, x.Sira!.Value))
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Kat).ToList());

        bool reefer = k.Tip.SogutmaliMi() && k.YukDurumu == YukDurumu.Dolu;
        var adaylar = new List<YerlesimOnerisi>();

        foreach (var blok in SahaYapisi.Bloklar)
        {
            // Zorunlu güvenlik kuralları
            if (reefer && !blok.SogutmaliPriz) continue;
            if (k.TehlikeliMi && !blok.TehlikeliMaddeAlani) continue;
            if (!k.TehlikeliMi && blok.TehlikeliMaddeAlani) continue;
            if (!reefer && blok.SogutmaliPriz) continue; // prizli alanı reefer'lara sakla

            double blokPuani = BlokTercihPuani(k, blok.Kod);

            for (int bay = 1; bay <= blok.BaySayisi; bay++)
            for (int sira = 1; sira <= blok.SiraSayisi; sira++)
            {
                var yigin = yiginlar.GetValueOrDefault((blok.Kod, bay, sira)) ?? new List<Konteyner>();
                if (yigin.Count >= blok.AzamiKat) continue;

                int kat = yigin.Count + 1;
                double puan = 50 + blokPuani;
                var gerekce = new List<string>();
                if (blokPuani > 0) gerekce.Add($"{blok.Kod} bloğu bu konteyner türü için tercih edilen alan");

                // 1) Rehandle riski
                int erkenCikan = yigin.Count(x => (tahmin.TahminiCikis(x) ?? DateTime.MaxValue) < benimCikis.AddHours(-6));
                if (erkenCikan > 0)
                {
                    puan -= 22 * erkenCikan;
                    gerekce.Add($"⚠ altta {erkenCikan} konteyner daha önce çıkacak (rehandle riski)");
                }
                else if (yigin.Count > 0)
                {
                    puan += 8;
                    gerekce.Add("alttakiler bundan sonra çıkacak, rehandle yok");
                }

                // 2) Ağırlık dengesi
                if (yigin.Count > 0)
                {
                    var ust = yigin[^1];
                    if (k.BrutAgirlikKg > ust.BrutAgirlikKg + 6000)
                    {
                        puan -= 15;
                        gerekce.Add("⚠ alttaki konteynerden belirgin şekilde ağır");
                    }
                }
                if (k.BrutAgirlikKg > 22000 && kat > 2)
                {
                    puan -= 8 * (kat - 2);
                    gerekce.Add("ağır konteyner için yüksek kat");
                }

                // 3) Gruplama (aynı gemi / aynı müşteri aynı bay'de)
                if (k.GidisZiyaretiId != null)
                {
                    int ayniGemi = Enumerable.Range(1, blok.SiraSayisi)
                        .SelectMany(s => yiginlar.GetValueOrDefault((blok.Kod, bay, s)) ?? new List<Konteyner>())
                        .Count(x => x.GidisZiyaretiId == k.GidisZiyaretiId);
                    if (ayniGemi > 0)
                    {
                        puan += Math.Min(20, ayniGemi * 4);
                        gerekce.Add($"bay'de aynı gemiye gidecek {ayniGemi} konteyner var (yükleme verimliliği)");
                    }
                }
                else if (k.MusteriId != null && yigin.Any(x => x.MusteriId == k.MusteriId))
                {
                    puan += 5;
                    gerekce.Add("aynı müşterinin konteynerleriyle birlikte");
                }

                // 4) Boş yığınları gereksiz açmama (saha verimliliği)
                if (yigin.Count == 0) { puan -= 4; gerekce.Add("yeni (boş) yığın açılır"); }

                if (gerekce.Count == 0) gerekce.Add("uygun boş konum");
                adaylar.Add(new YerlesimOnerisi(blok.Kod, bay, sira, kat, Math.Round(puan, 1), string.Join("; ", gerekce)));
            }
        }

        return adaylar.OrderByDescending(a => a.Puan).ThenBy(a => a.Kat).Take(adet).ToList();
    }

    private static double BlokTercihPuani(Konteyner k, string blok)
    {
        if (k.YukDurumu == YukDurumu.Bos) return blok == "D" ? 15 : 0;
        return k.Yon switch
        {
            TasimaYonu.Ithalat => blok is "A" or "B" ? 15 : 0,
            TasimaYonu.Ihracat => blok is "C" or "D" ? 15 : 0,
            _ => blok is "B" or "C" ? 10 : 0, // aktarma: ithalat ve ihracat alanlarının arası
        };
    }
}
