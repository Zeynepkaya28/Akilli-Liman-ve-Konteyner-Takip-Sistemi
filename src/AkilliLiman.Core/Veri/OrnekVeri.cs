using AkilliLiman.Core.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Veri;

/// <summary>
/// Boş veritabanına gerçekçi örnek veri yükler: gemiler, rıhtımlar, müşteriler,
/// geçmiş ve planlanan gemi ziyaretleri, konteynerler ve hareket geçmişi.
/// Tüm isimler kurgusaldır.
/// </summary>
public static class OrnekVeri
{
    private static readonly string[] SahipKodlari = { "ANKU", "MVHU", "PYRU", "TRKU", "EGEU", "LMNU" };
    private static readonly string[] Operatorler = { "op.ayse", "op.mehmet", "op.elif", "op.can", "op.deniz" };
    private static readonly string[] Ekipmanlar = { "STS-01", "STS-02", "STS-03", "RTG-01", "RTG-02", "RTG-03", "RS-01", "RS-02" };

    public static void VeritabaniHazirla(LimanDbContext db)
    {
        db.Database.EnsureCreated();
        if (db.Gemiler.Any()) return;
        Yukle(db);
    }

    private static void Yukle(LimanDbContext db)
    {
        var rnd = new Random(2026);
        var simdi = DateTime.Now;
        simdi = new DateTime(simdi.Year, simdi.Month, simdi.Day, simdi.Hour, 0, 0);

        // ---------- Tanımlar ----------
        var musteriler = new List<Musteri>
        {
            new() { Unvan = "Ege Tekstil Dış Ticaret A.Ş.", VergiNo = "3210456789", Telefon = "0232 555 10 10", Eposta = "lojistik@egetekstil.example" },
            new() { Unvan = "Anadolu Gıda İhracat Ltd.", VergiNo = "1029384756", Telefon = "0312 555 20 20", Eposta = "operasyon@anadolugida.example" },
            new() { Unvan = "Marmara Otomotiv Yedek Parça A.Ş.", VergiNo = "5647382910", Telefon = "0262 555 30 30", Eposta = "ithalat@marmaraoto.example" },
            new() { Unvan = "Toros Kimya Sanayi A.Ş.", VergiNo = "7788990011", Telefon = "0324 555 40 40", Eposta = "sevkiyat@toroskimya.example" },
            new() { Unvan = "Karadeniz Fındık Kooperatifi", VergiNo = "4455667788", Telefon = "0462 555 50 50", Eposta = "ihracat@kfindik.example" },
            new() { Unvan = "Başkent Elektronik İthalat Ltd.", VergiNo = "9988776655", Telefon = "0312 555 60 60", Eposta = "depo@baskentelk.example" },
            new() { Unvan = "Akdeniz Soğuk Zincir Lojistik", VergiNo = "1122334455", Telefon = "0242 555 70 70", Eposta = "reefer@akdenizsz.example" },
            new() { Unvan = "Kapadokya Mermer ve Taş A.Ş.", VergiNo = "6677889900", Telefon = "0384 555 80 80", Eposta = "satis@kapmermer.example" },
        };
        // Müşteri bazında ortalama sahada bekleme günü (tahmin modelinin öğreneceği örüntü)
        double[] musteriBekleme = { 4.5, 3.0, 7.5, 6.0, 2.5, 9.0, 3.5, 5.5 };

        var rihtimlar = new List<Rihtim>
        {
            new() { Kod = "R1", Ad = "1 No'lu Konteyner Rıhtımı", UzunlukM = 350, DerinlikM = 16, VincSayisi = 3 },
            new() { Kod = "R2", Ad = "2 No'lu Konteyner Rıhtımı", UzunlukM = 300, DerinlikM = 15, VincSayisi = 3 },
            new() { Kod = "R3", Ad = "3 No'lu Konteyner Rıhtımı", UzunlukM = 280, DerinlikM = 14, VincSayisi = 2 },
            new() { Kod = "R4", Ad = "4 No'lu Besleyici Rıhtımı", UzunlukM = 200, DerinlikM = 11, VincSayisi = 2 },
        };

        string[] gemiAdlari = { "Anadolu Yıldızı", "Marmara Ekspres", "Ege Öncü", "Karadeniz Yıldızı", "Akdeniz Köprüsü", "Boğaziçi Tüccarı", "Kapadokya", "Efes Yolcusu" };
        string[] bayraklar = { "Türkiye", "Malta", "Panama", "Liberya", "Marshall Adaları", "Türkiye", "Malta", "Panama" };
        string[] hatlar = { "Anka Line", "Mavi Hat Denizcilik", "Poyraz Shipping", "Anka Line", "Mavi Hat Denizcilik", "Poyraz Shipping", "Lodos Feeder", "Lodos Feeder" };
        double[] boylar = { 300, 260, 220, 294, 334, 240, 180, 170 };
        // Gemi bazında tarihsel ortalama gecikme (saat) — gecikme riski tahmininde kullanılır
        double[] gemiGecikme = { 2, 9, 1, 14, 4, 6, 18, 3 };

        var gemiler = new List<Gemi>();
        for (int i = 0; i < gemiAdlari.Length; i++)
        {
            gemiler.Add(new Gemi
            {
                Ad = "MV " + gemiAdlari[i],
                ImoNo = ImoUret(9300000 + rnd.Next(10000, 99999)),
                Bayrak = bayraklar[i],
                Operator = hatlar[i],
                UzunlukM = boylar[i],
                KapasiteTeu = (int)(boylar[i] * 30 + rnd.Next(-500, 500)),
            });
        }

        db.Musteriler.AddRange(musteriler);
        db.Rihtimlar.AddRange(rihtimlar);
        db.Gemiler.AddRange(gemiler);

        // ---------- Gemi ziyaretleri ----------
        var ziyaretler = new List<GemiZiyareti>();
        int seferSayac = 100;
        GemiZiyareti Ziyaret(int gemi, int? rihtim, DateTime eta, double kalisSaat, ZiyaretDurumu durum, double gecikmeSaat)
        {
            var z = new GemiZiyareti
            {
                Gemi = gemiler[gemi],
                Rihtim = rihtim.HasValue ? rihtimlar[rihtim.Value] : null,
                SeferNo = $"{gemiler[gemi].Operator![..1]}{simdi:yy}-{seferSayac++}",
                Eta = eta,
                Etd = eta.AddHours(kalisSaat),
                Durum = durum,
                PlanlananTahliye = rnd.Next(30, 60),
                PlanlananYukleme = rnd.Next(20, 45),
            };
            if (durum is ZiyaretDurumu.Rihtimda or ZiyaretDurumu.Ayrildi)
                z.Ata = eta.AddHours(gecikmeSaat);
            if (durum == ZiyaretDurumu.Ayrildi)
                z.Atd = z.Etd.AddHours(gecikmeSaat * 0.6 + rnd.NextDouble() * 3);
            ziyaretler.Add(z);
            return z;
        }

        // Geçmiş (ayrılmış) ziyaretler
        var gecmis = new List<GemiZiyareti>();
        int[] gecmisGun = { 28, 25, 21, 18, 14, 11, 8, 5, 3 };
        for (int i = 0; i < gecmisGun.Length; i++)
        {
            int g = i % gemiler.Count;
            gecmis.Add(Ziyaret(g, i % 4, simdi.AddDays(-gecmisGun[i]).AddHours(rnd.Next(0, 12)), rnd.Next(20, 40),
                ZiyaretDurumu.Ayrildi, gemiGecikme[g] * (0.5 + rnd.NextDouble())));
        }

        // Şu an rıhtımda olanlar
        var rihtimda = new List<GemiZiyareti>
        {
            Ziyaret(0, 0, simdi.AddHours(-20), 36, ZiyaretDurumu.Rihtimda, 1.5),
            Ziyaret(4, 1, simdi.AddHours(-9), 30, ZiyaretDurumu.Rihtimda, 3),
            Ziyaret(6, 3, simdi.AddHours(-5), 18, ZiyaretDurumu.Rihtimda, 0.5),
        };

        // Planlanan (beklenen) ziyaretler
        var planli = new List<GemiZiyareti>
        {
            Ziyaret(3, 2, simdi.AddHours(-6), 30, ZiyaretDurumu.Planlandi, 0),  // ETA geçti, henüz yanaşmadı -> anomali
            Ziyaret(1, 0, simdi.AddHours(20), 32, ZiyaretDurumu.Planlandi, 0),
            Ziyaret(2, 1, simdi.AddHours(30), 28, ZiyaretDurumu.Planlandi, 0),
            Ziyaret(5, 3, simdi.AddHours(10), 24, ZiyaretDurumu.Planlandi, 0),  // R4'te rıhtımdaki gemiyle çakışıyor -> anomali
            Ziyaret(7, 2, simdi.AddHours(52), 20, ZiyaretDurumu.Planlandi, 0),
        };
        db.GemiZiyaretleri.AddRange(ziyaretler);

        // ---------- Konteynerler ve hareketler ----------
        var yiginlar = new Dictionary<(string, int, int), int>();
        var konteynerler = new List<Konteyner>();
        var kullanilanNo = new HashSet<string>();

        string YeniNo()
        {
            string no;
            do no = Iso6346.Olustur(SahipKodlari[rnd.Next(SahipKodlari.Length)], rnd.Next(100000, 999999));
            while (!kullanilanNo.Add(no));
            return no;
        }

        bool Yerlestir(Konteyner k, string[] tercihBloklar)
        {
            foreach (var kod in tercihBloklar.OrderBy(_ => rnd.Next()))
            {
                var blok = SahaYapisi.Blok(kod)!;
                for (int deneme = 0; deneme < 40; deneme++)
                {
                    int bay = rnd.Next(1, blok.BaySayisi + 1), sira = rnd.Next(1, blok.SiraSayisi + 1);
                    yiginlar.TryGetValue((kod, bay, sira), out int h);
                    if (h >= blok.AzamiKat) continue;
                    yiginlar[(kod, bay, sira)] = h + 1;
                    k.Blok = kod; k.Bay = bay; k.Sira = sira; k.Kat = h + 1;
                    return true;
                }
            }
            return false;
        }

        Konteyner YeniKonteyner(TasimaYonu yon, int musteriIdx)
        {
            var tipZar = rnd.Next(100);
            var tip = tipZar switch
            {
                < 30 => KonteynerTipi.DC20,
                < 50 => KonteynerTipi.DC40,
                < 75 => KonteynerTipi.HC40,
                < 81 => KonteynerTipi.RF40,
                < 84 => KonteynerTipi.RF20,
                < 89 => KonteynerTipi.OT20,
                < 93 => KonteynerTipi.FR40,
                _ => KonteynerTipi.TK20
            };
            // Soğuk zincir müşterisi ağırlıklı reefer kullanır
            if (musteriIdx == 6 && rnd.Next(100) < 70) tip = rnd.Next(2) == 0 ? KonteynerTipi.RF40 : KonteynerTipi.RF20;

            var bos = rnd.Next(100) < 12;
            var k = new Konteyner
            {
                KonteynerNo = YeniNo(),
                Tip = tip,
                Yon = rnd.Next(100) < 6 ? TasimaYonu.Aktarma : yon,
                YukDurumu = bos ? YukDurumu.Bos : YukDurumu.Dolu,
                Musteri = musteriler[musteriIdx],
                MuhurNo = bos ? null : $"TR{rnd.Next(1000000, 9999999)}",
            };
            k.BrutAgirlikKg = bos
                ? (tip.KirkAyakMi() ? 3800 : 2250) + rnd.Next(0, 300)
                : rnd.Next(tip.KirkAyakMi() ? 9000 : 7000, tip.AzamiBrutKg() - 1500);

            if (!bos && (tip == KonteynerTipi.TK20 || (musteriIdx == 3 && rnd.Next(100) < 50)))
                k.ImdgSinifi = new[] { "3", "8", "9", "2.1", "6.1" }[rnd.Next(5)];

            if (tip.SogutmaliMi() && !bos)
            {
                k.AyarSicaklik = new[] { -18.0, -20.0, 2.0, 4.0, 13.0 }[rnd.Next(5)];
                k.OlculenSicaklik = Math.Round(k.AyarSicaklik.Value + (rnd.NextDouble() - 0.5), 1);
                k.SonOlcumZamani = simdi.AddMinutes(-rnd.Next(5, 55));
            }
            konteynerler.Add(k);
            return k;
        }

        string[] BlokTercihi(Konteyner k)
        {
            if (k.AyarSicaklik.HasValue) return new[] { "R" };
            if (k.TehlikeliMi) return new[] { "H" };
            if (k.YukDurumu == YukDurumu.Bos) return new[] { "D" };
            return k.Yon == TasimaYonu.Ihracat ? new[] { "C", "D" } : new[] { "A", "B" };
        }

        void SahayaKoy(Konteyner k)
        {
            if (!Yerlestir(k, BlokTercihi(k)))
                Yerlestir(k, new[] { "A", "B", "C", "D" });
        }

        // Geçmiş hareketlerde kullanılacak geçici konum; sahada kalanlar en sonda gerçek yığınlara yerleştirilir.
        var geciciKonumlar = new Dictionary<Konteyner, string>();
        string GeciciKonum(Konteyner k)
        {
            var tercih = BlokTercihi(k);
            var blok = SahaYapisi.Blok(tercih[rnd.Next(tercih.Length)])!;
            var konum = $"{blok.Kod}-{rnd.Next(1, blok.BaySayisi + 1):00}-{rnd.Next(1, blok.SiraSayisi + 1):00}-{rnd.Next(1, blok.AzamiKat + 1)}";
            geciciKonumlar[k] = konum;
            return konum;
        }

        void HareketEkle(Konteyner k, HareketTipi tip, DateTime tarih, string? konumdan, string? konuma, string? aciklama = null)
        {
            k.Hareketler.Add(new Hareket
            {
                Tip = tip,
                Tarih = tarih,
                Konumdan = konumdan,
                Konuma = konuma,
                Ekipman = tip is HareketTipi.GemidenTahliye or HareketTipi.GemiyeYukleme
                    ? Ekipmanlar[rnd.Next(0, 3)]
                    : Ekipmanlar[rnd.Next(3, Ekipmanlar.Length)],
                Operator = Operatorler[rnd.Next(Operatorler.Length)],
                Aciklama = aciklama,
            });
        }

        string GemiKonum(GemiZiyareti z) => $"Gemi: {z.Gemi.Ad}";

        // İthalat: gemiden tahliye -> (gümrük) -> kapı çıkış
        void IthalatOlustur(GemiZiyareti z, int adet, double tahliyeOrani)
        {
            for (int i = 0; i < adet; i++)
            {
                int m = rnd.Next(musteriler.Count);
                var k = YeniKonteyner(TasimaYonu.Ithalat, m);
                k.GelisZiyareti = z;
                if (z.Ata is null || rnd.NextDouble() > tahliyeOrani)
                {
                    k.Durum = KonteynerDurumu.Beklenen;
                    continue;
                }

                var giris = z.Ata.Value.AddHours(1 + rnd.NextDouble() * 20);
                if (giris > simdi) giris = simdi.AddMinutes(-rnd.Next(10, 120));
                var konum = GeciciKonum(k);
                k.SahaGirisTarihi = giris;
                HareketEkle(k, HareketTipi.GemidenTahliye, giris, GemiKonum(z), konum);

                // Bekleme süresi: müşteri ortalaması + tip etkisi + gürültü
                double bekleme = musteriBekleme[m] * (k.Tip.SogutmaliMi() ? 0.6 : 1.0) * (k.YukDurumu == YukDurumu.Bos ? 0.7 : 1.0)
                                 + (rnd.NextDouble() - 0.4) * 3;
                if (rnd.Next(100) < 4) bekleme += 20; // sahibi gelmeyen konteyner (uzun bekleme anomalisi)
                bekleme = Math.Max(0.5, bekleme);

                bool gumruk = k.YukDurumu == YukDurumu.Dolu && rnd.Next(100) < 25;
                if (gumruk)
                    HareketEkle(k, HareketTipi.GumrukKontrol, giris.AddHours(bekleme * 8), konum, konum, "Rutin gümrük muayenesi");

                var cikis = giris.AddDays(bekleme);
                if (cikis < simdi)
                {
                    if (gumruk) HareketEkle(k, HareketTipi.GumrukOnay, cikis.AddHours(-4), konum, konum, "Muayene tamamlandı");
                    k.SahaCikisTarihi = cikis;
                    k.Durum = KonteynerDurumu.TeslimEdildi;
                    HareketEkle(k, HareketTipi.KapiCikis, cikis, konum, $"Kapı-{rnd.Next(1, 4)}", $"Plaka 34 {(char)('A' + rnd.Next(26))}{(char)('A' + rnd.Next(26))} {rnd.Next(100, 999)}");
                }
                else
                {
                    k.Durum = gumruk && giris.AddHours(bekleme * 8) < simdi ? KonteynerDurumu.Gumrukte : KonteynerDurumu.Sahada;
                }
            }
        }

        // İhracat: kapı giriş -> sahada bekleme -> gemiye yükleme
        void IhracatOlustur(GemiZiyareti z, int adet, double yuklemeOrani)
        {
            for (int i = 0; i < adet; i++)
            {
                int m = rnd.Next(musteriler.Count);
                var k = YeniKonteyner(TasimaYonu.Ihracat, m);
                k.GidisZiyareti = z;
                var referans = z.Ata ?? z.Eta;
                var giris = referans.AddHours(-rnd.Next(12, 140));
                if (giris > simdi) giris = simdi.AddHours(-rnd.Next(1, 24));
                var konum = GeciciKonum(k);
                k.SahaGirisTarihi = giris;
                k.Durum = KonteynerDurumu.Sahada;
                HareketEkle(k, HareketTipi.KapiGiris, giris, $"Kapı-{rnd.Next(1, 4)}", konum);

                bool yuklendi = z.Durum == ZiyaretDurumu.Ayrildi || (z.Durum == ZiyaretDurumu.Rihtimda && rnd.NextDouble() < yuklemeOrani);
                if (!yuklendi) continue;

                var yukleme = z.Durum == ZiyaretDurumu.Ayrildi
                    ? z.Atd!.Value.AddHours(-rnd.Next(1, 12))
                    : simdi.AddMinutes(-rnd.Next(10, 300));
                k.SahaCikisTarihi = yukleme;
                k.Durum = KonteynerDurumu.Yuklendi;
                HareketEkle(k, HareketTipi.GemiyeYukleme, yukleme, konum, GemiKonum(z));
            }
        }

        foreach (var z in gecmis) { IthalatOlustur(z, rnd.Next(30, 42), 1.0); IhracatOlustur(z, rnd.Next(18, 26), 1.0); }
        foreach (var z in rihtimda) { IthalatOlustur(z, rnd.Next(35, 50), 0.6); IhracatOlustur(z, rnd.Next(25, 35), 0.3); }
        foreach (var z in planli) { IthalatOlustur(z, rnd.Next(25, 40), 0); IhracatOlustur(z, rnd.Next(15, 25), 0); }

        // Şu an sahada olanları giriş sırasına göre gerçek yığınlara yerleştir, hareket kayıtlarındaki konumu güncelle
        foreach (var k in konteynerler.Where(k => k.Durum is KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte)
                                      .OrderBy(k => k.SahaGirisTarihi))
        {
            SahayaKoy(k);
            if (!geciciKonumlar.TryGetValue(k, out var gecici)) continue;
            foreach (var h in k.Hareketler)
            {
                if (h.Konuma == gecici) h.Konuma = k.Konum;
                if (h.Konumdan == gecici) h.Konumdan = k.Konum;
            }
        }

        // ---------- Bilinçli anomaliler (yapay zeka / kural motoru bunları yakalamalı) ----------
        var sahadakiReefer = konteynerler.Where(k => k.Durum == KonteynerDurumu.Sahada && k.AyarSicaklik.HasValue).Take(3).ToList();
        foreach (var k in sahadakiReefer)
            k.OlculenSicaklik = Math.Round(k.AyarSicaklik!.Value + 4 + rnd.NextDouble() * 3, 1);

        var agir = konteynerler.FirstOrDefault(k => k.Durum == KonteynerDurumu.Sahada && k.Tip == KonteynerTipi.HC40 && k.YukDurumu == YukDurumu.Dolu);
        if (agir != null) agir.BrutAgirlikKg = 34650;

        var yanlisYerTehlikeli = konteynerler.FirstOrDefault(k => k.Durum == KonteynerDurumu.Sahada && !k.TehlikeliMi
                                                                 && k.YukDurumu == YukDurumu.Dolu && k.Blok is "A" or "B");
        if (yanlisYerTehlikeli != null)
        {
            yanlisYerTehlikeli.ImdgSinifi = "3";
            yanlisYerTehlikeli.Aciklama = "Beyan sonradan düzeltildi: yanıcı sıvı (IMDG 3)";
        }

        db.Konteynerler.AddRange(konteynerler);
        db.SaveChanges();
    }

    /// <summary>Geçerli kontrol basamaklı 7 haneli IMO numarası üretir.</summary>
    private static string ImoUret(int taban)
    {
        var ilkAlti = (taban / 10).ToString("000000");
        int toplam = 0;
        for (int i = 0; i < 6; i++) toplam += (ilkAlti[i] - '0') * (7 - i);
        return ilkAlti + (toplam % 10);
    }
}
