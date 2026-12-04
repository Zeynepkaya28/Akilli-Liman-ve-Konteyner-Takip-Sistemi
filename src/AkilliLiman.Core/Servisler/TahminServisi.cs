using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.Servisler;

/// <summary>
/// Geçmiş veriden öğrenen basit istatistiksel tahmin modeli:
///  - Konteynerin sahada kalma süresi (bekleme / dwell time)
///  - Gemi ziyaretlerinde gecikme riski
/// Model, her çağrıda veritabanındaki tamamlanmış kayıtlardan yeniden eğitilir.
/// </summary>
public sealed class TahminServisi
{
    private const int AsgariOrnek = 5;

    private readonly Dictionary<string, (double Ortalama, int Adet)> _bekleme = new();
    private readonly Dictionary<int, List<double>> _gemiVarisGecikmesi = new();
    private readonly Dictionary<int, List<double>> _gemiKalkisGecikmesi = new();
    private List<double> _tumVarisGecikmeleri = new();

    public static TahminServisi Egit(LimanDbContext db)
    {
        var s = new TahminServisi();

        // --- Bekleme süresi modeli: hiyerarşik grup ortalamaları ---
        var tamamlanan = db.Konteynerler.AsNoTracking()
            .Where(k => k.SahaGirisTarihi != null && k.SahaCikisTarihi != null)
            .Select(k => new { k.MusteriId, k.Yon, k.Tip, k.YukDurumu, k.SahaGirisTarihi, k.SahaCikisTarihi })
            .ToList();

        void Ekle(string anahtar, double gun)
        {
            s._bekleme.TryGetValue(anahtar, out var v);
            s._bekleme[anahtar] = ((v.Ortalama * v.Adet + gun) / (v.Adet + 1), v.Adet + 1);
        }

        foreach (var k in tamamlanan)
        {
            var gun = (k.SahaCikisTarihi!.Value - k.SahaGirisTarihi!.Value).TotalDays;
            if (gun < 0 || gun > 60) continue;
            bool reefer = k.Tip.SogutmaliMi();
            Ekle($"M{k.MusteriId}|{k.Yon}|{reefer}|{k.YukDurumu}", gun);
            Ekle($"M{k.MusteriId}|{k.Yon}", gun);
            Ekle($"{k.Yon}", gun);
            Ekle("*", gun);
        }

        // --- Gecikme modeli: gemi bazında geçmiş varış / kalkış sapmaları ---
        var gecmis = db.GemiZiyaretleri.AsNoTracking()
            .Where(z => z.Ata != null)
            .Select(z => new { z.GemiId, z.Eta, z.Ata, z.Etd, z.Atd })
            .ToList();
        foreach (var z in gecmis)
        {
            var varis = (z.Ata!.Value - z.Eta).TotalHours;
            s._tumVarisGecikmeleri.Add(varis);
            if (!s._gemiVarisGecikmesi.TryGetValue(z.GemiId, out var l)) s._gemiVarisGecikmesi[z.GemiId] = l = new();
            l.Add(varis);
            if (z.Atd != null)
            {
                if (!s._gemiKalkisGecikmesi.TryGetValue(z.GemiId, out var k)) s._gemiKalkisGecikmesi[z.GemiId] = k = new();
                k.Add((z.Atd.Value - z.Etd).TotalHours);
            }
        }
        return s;
    }

    /// <summary>Konteynerin sahada toplam kalacağı tahmini gün sayısı ve dayandığı grup.</summary>
    public (double Gun, string Dayanak) BeklemeTahmini(Konteyner k)
    {
        bool reefer = k.Tip.SogutmaliMi();
        string[] anahtarlar =
        {
            $"M{k.MusteriId}|{k.Yon}|{reefer}|{k.YukDurumu}",
            $"M{k.MusteriId}|{k.Yon}",
            $"{k.Yon}",
            "*"
        };
        string[] aciklamalar = { "müşteri + yön + tip geçmişi", "müşteri + yön geçmişi", "yön geçmişi", "genel ortalama" };
        for (int i = 0; i < anahtarlar.Length; i++)
            if (_bekleme.TryGetValue(anahtarlar[i], out var v) && v.Adet >= AsgariOrnek)
                return (Math.Round(v.Ortalama, 1), $"{aciklamalar[i]} ({v.Adet} örnek)");
        return (5, "varsayılan");
    }

    /// <summary>Konteynerin sahadan tahmini çıkış zamanı.</summary>
    public DateTime? TahminiCikis(Konteyner k)
    {
        if (k.Durum is not (KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte) || k.SahaGirisTarihi is null)
            return null;

        // İhracat: gidiş gemisi biliniyorsa yükleme, geminin tahmini kalkışından biraz önce olur
        if (k.GidisZiyareti != null && k.GidisZiyareti.Durum != ZiyaretDurumu.Ayrildi)
        {
            var (saat, _, _) = GecikmeTahmini(k.GidisZiyareti);
            return k.GidisZiyareti.Etd.AddHours(saat - 4);
        }

        var tahmin = k.SahaGirisTarihi.Value.AddDays(BeklemeTahmini(k).Gun);
        if (k.Durum == KonteynerDurumu.Gumrukte) tahmin = tahmin.AddDays(1);
        // Tahmin geçmişte kaldıysa konteyner gecikmiş demektir; en erken yarın çıkar varsayılır
        return tahmin < DateTime.Now ? DateTime.Now.Date.AddDays(1).AddHours(10) : tahmin;
    }

    /// <summary>
    /// Ziyaret için tahmini gecikme (saat), risk yüzdesi ve açıklaması.
    /// Planlanan gemide varış, rıhtımdaki gemide kalkış gecikmesi değerlendirilir.
    /// </summary>
    public (double Saat, int RiskYuzde, string Aciklama) GecikmeTahmini(GemiZiyareti z)
    {
        if (z.Durum is ZiyaretDurumu.Ayrildi or ZiyaretDurumu.Iptal) return (0, 0, "");

        if (z.Durum == ZiyaretDurumu.Planlandi)
        {
            var liste = _gemiVarisGecikmesi.GetValueOrDefault(z.GemiId) ?? new List<double>();
            var (ort, risk) = RiskHesapla(liste, _tumVarisGecikmeleri, 2);
            if (z.Eta < DateTime.Now)
            {
                var gecen = (DateTime.Now - z.Eta).TotalHours;
                return (Math.Round(Math.Max(ort, gecen + 1), 1), 95, $"ETA {gecen:0.#} saat önce geçti, gemi henüz yanaşmadı.");
            }
            string ac = liste.Count > 0
                ? $"Bu gemi son {liste.Count} seferde ortalama {ort:0.#} saat gecikmeli geldi."
                : "Gemiye ait geçmiş yok; liman ortalaması kullanıldı.";
            return (Math.Round(ort, 1), risk, ac);
        }

        // Rıhtımda: kalan elleçleme işine ve geçmiş kalkış sapmasına bak
        var kalkis = _gemiKalkisGecikmesi.GetValueOrDefault(z.GemiId) ?? new List<double>();
        var (kOrt, kRisk) = RiskHesapla(kalkis, kalkis.Count > 0 ? kalkis : new List<double> { 2 }, 2);

        int kalanTahliye = Math.Max(0, z.PlanlananTahliye - z.GelenKonteynerler.Count(k => k.Durum != KonteynerDurumu.Beklenen));
        int kalanYukleme = Math.Max(0, z.PlanlananYukleme - z.GidenKonteynerler.Count(k => k.Durum == KonteynerDurumu.Yuklendi));
        int vinc = Math.Max(1, z.Rihtim?.VincSayisi ?? 1);
        const double hamlePerVincSaat = 22; // vinç başına saatlik ortalama hamle
        double kalanSaat = (kalanTahliye + kalanYukleme) / (vinc * hamlePerVincSaat);
        var bitis = DateTime.Now.AddHours(kalanSaat + 1); // +1 saat: bağlama / evrak
        double operasyonGecikmesi = Math.Max(0, (bitis - z.Etd).TotalHours);

        double saat = Math.Max(kOrt, operasyonGecikmesi);
        int riskYuzde = operasyonGecikmesi > 0 ? Math.Max(kRisk, 85) : kRisk;
        string aciklama = $"Kalan {kalanTahliye + kalanYukleme} hamle, {vinc} vinçle ≈{kalanSaat:0.#} saat. " +
                          (operasyonGecikmesi > 0 ? $"ETD'yi ≈{operasyonGecikmesi:0.#} saat aşması bekleniyor." : "ETD'ye yetişmesi bekleniyor.");
        return (Math.Round(saat, 1), riskYuzde, aciklama);
    }

    /// <summary>Ortalama gecikme ve eşiği aşma olasılığı (Laplace düzeltmeli).</summary>
    private static (double Ortalama, int RiskYuzde) RiskHesapla(List<double> ornekler, List<double> genel, double esikSaat)
    {
        var kaynak = ornekler.Count >= 2 ? ornekler : genel;
        if (kaynak.Count == 0) return (0, 20);
        double ort = kaynak.Average();
        int asan = kaynak.Count(x => x > esikSaat);
        int risk = (int)Math.Round(100.0 * (asan + 1) / (kaynak.Count + 2));
        return (ort, risk);
    }
}
