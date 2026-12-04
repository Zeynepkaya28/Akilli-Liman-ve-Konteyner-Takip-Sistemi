using System.Text;
using System.Text.RegularExpressions;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.YapayZeka;

/// <summary>
/// Liman verisini özetleyip yerel dil modeline (Ollama) bağlam olarak veren yapay zeka asistanı.
/// Model veriyi doğrudan sorgulamaz; her soruda güncel durum özeti + soruyla ilgili ayrıntılar gönderilir (RAG yaklaşımı).
/// </summary>
public sealed partial class LimanAsistani
{
    private readonly OllamaIstemcisi _ollama = new();
    private readonly List<SohbetMesaji> _gecmis = new();

    private const string SistemTalimati =
        """
        Sen "Akıllı Liman ve Konteyner Takip Otomasyonu"nun yapay zeka operasyon asistanısın.
        Liman operasyon planlamacılarına, saha şeflerine ve yöneticilere yardım ediyorsun.
        Kurallar:
        - Yalnızca sana verilen LİMAN VERİSİ bölümündeki bilgilere dayan. Veride olmayan sayı, gemi veya konteyner uydurma.
        - Bilgi yetersizse bunu açıkça söyle ve hangi ekrandan bakılabileceğini öner.
        - Türkçe, net ve kısa yanıt ver. Uygun olduğunda madde işaretleri kullan.
        - Risk ve uyarılarda önce en kritik olanı belirt, ardından somut eylem öner (kim, ne yapmalı).
        - Konteyner numaralarını, gemi adlarını ve konumları (Blok-Bay-Sıra-Kat) verideki gibi yaz.
        """;

    public void GecmisiTemizle() => _gecmis.Clear();

    public Task<(bool Calisiyor, List<string> Modeller, string? Hata)> DurumAsync() => _ollama.DurumAsync();

    /// <summary>Serbest soru-cevap (sohbet geçmişi korunur).</summary>
    public async Task<string> SorAsync(string soru, CancellationToken ct = default)
    {
        var baglam = await Task.Run(() => BaglamOlustur(soru), ct);
        var mesajlar = new List<SohbetMesaji> { SohbetMesaji.Sistem(SistemTalimati + "\n\n" + baglam) };
        mesajlar.AddRange(_gecmis.TakeLast(8));
        mesajlar.Add(SohbetMesaji.Kullanici(soru));

        var yanit = await _ollama.SohbetAsync(mesajlar, ct);
        _gecmis.Add(SohbetMesaji.Kullanici(soru));
        _gecmis.Add(SohbetMesaji.Asistan(yanit));
        return yanit;
    }

    /// <summary>Vardiya devir raporu üretir.</summary>
    public async Task<string> VardiyaRaporuAsync(CancellationToken ct = default)
    {
        var baglam = await Task.Run(() => BaglamOlustur(null), ct);
        var mesajlar = new[]
        {
            SohbetMesaji.Sistem(SistemTalimati + "\n\n" + baglam),
            SohbetMesaji.Kullanici(
                """
                Bir sonraki vardiyaya devredilecek bir VARDİYA DEVİR RAPORU hazırla. Bölümler:
                1. Genel Durum (saha doluluğu, rıhtımlar, son 24 saat hareketleri)
                2. Gemi Trafiği (rıhtımdaki ve 48 saat içinde beklenen gemiler, gecikme riskleri)
                3. Kritik Uyarılar ve Önerilen Aksiyonlar (öncelik sırasıyla)
                4. Soğuk Zincir ve Tehlikeli Madde Durumu
                5. Sonraki Vardiya İçin Öneriler
                Kısa ve uygulanabilir yaz.
                """),
        };
        return await _ollama.SohbetAsync(mesajlar, ct);
    }

    /// <summary>Tek bir uyarıyı yorumlar: kök neden ve adım adım aksiyon önerir.</summary>
    public async Task<string> UyariYorumlaAsync(int uyariId, CancellationToken ct = default)
    {
        var (uyariMetni, baglam) = await Task.Run(() =>
        {
            using var db = new LimanDbContext();
            var u = db.Uyarilar.AsNoTracking().Include(x => x.Konteyner).Include(x => x.GemiZiyareti).ThenInclude(z => z!.Gemi)
                .First(x => x.Id == uyariId);
            var sb = new StringBuilder(BaglamOlustur(null));
            if (u.Konteyner != null) KonteynerAyrintisi(db, u.Konteyner.KonteynerNo, sb);
            if (u.GemiZiyareti != null) GemiAyrintisi(db, u.GemiZiyareti.Gemi.Ad, sb);
            return ($"[{u.Seviye.Aciklama()}] {u.Kategori}: {u.Baslik}\n{u.Detay}", sb.ToString());
        }, ct);

        var mesajlar = new[]
        {
            SohbetMesaji.Sistem(SistemTalimati + "\n\n" + baglam),
            SohbetMesaji.Kullanici(
                $"""
                Aşağıdaki uyarıyı değerlendir:
                {uyariMetni}

                Yanıtında şunlar olsun:
                - Olası kök neden(ler)
                - Operasyonel / ticari etki
                - Adım adım yapılması gerekenler (sorumlu birimle birlikte)
                - Tekrarını önlemek için öneri
                """),
        };
        return await _ollama.SohbetAsync(mesajlar, ct);
    }

    // ------------------------------------------------------------------
    //  Bağlam (RAG) — liman verisinin metin özeti
    // ------------------------------------------------------------------

    [GeneratedRegex(@"\b[A-Z]{3}[UJZ]\d{7}\b")]
    private static partial Regex KonteynerNoRegex();

    public string BaglamOlustur(string? soru)
    {
        using var db = new LimanDbContext();
        var tahmin = TahminServisi.Egit(db);
        var simdi = DateTime.Now;
        var sb = new StringBuilder();
        sb.AppendLine($"=== LİMAN VERİSİ ({simdi:dd.MM.yyyy HH:mm} itibarıyla) ===");

        // Saha
        var ozet = new PanoServisi().Ozet();
        sb.AppendLine($"Saha: {ozet.SahadakiKonteyner} konteyner ({ozet.SahadakiTeu} TEU), doluluk %{ozet.SahaDolulukYuzde}, " +
                      $"ortalama bekleme {ozet.OrtalamaBeklemeGun} gün, sahada {ozet.SogutmaliSahada} soğutmalı.");
        sb.AppendLine("Blok doluluk: " + string.Join(", ", ozet.BlokDoluluk.Select(b => $"{b.Etiket} %{b.Deger}")));
        sb.AppendLine("Konteyner durumları: " + string.Join(", ", ozet.DurumDagilimi.Select(d => $"{d.Etiket}: {d.Deger}")));
        var dun = simdi.AddHours(-24);
        var son24 = db.Hareketler.AsNoTracking().Where(h => h.Tarih >= dun).GroupBy(h => h.Tip)
            .Select(g => new { g.Key, Adet = g.Count() }).ToList();
        sb.AppendLine("Son 24 saat hareketler: " + (son24.Count == 0 ? "yok"
            : string.Join(", ", son24.Select(h => $"{h.Key.Aciklama()} {h.Adet}"))));

        // Gemiler
        sb.AppendLine();
        sb.AppendLine("--- Gemi ziyaretleri (rıhtımda + planlanan) ---");
        var ziyaretler = db.GemiZiyaretleri.Include(z => z.Gemi).Include(z => z.Rihtim)
            .Include(z => z.GelenKonteynerler).Include(z => z.GidenKonteynerler).AsSplitQuery()
            .Where(z => z.Durum == ZiyaretDurumu.Rihtimda || z.Durum == ZiyaretDurumu.Planlandi)
            .OrderBy(z => z.Eta).ToList();
        foreach (var z in ziyaretler)
        {
            var (saat, risk, ac) = tahmin.GecikmeTahmini(z);
            sb.AppendLine($"- {z.Gemi.Ad} [{z.SeferNo}, {z.Gemi.Operator}] durum={z.Durum.Aciklama()}, rıhtım={z.Rihtim?.Kod ?? "atanmadı"}, " +
                          $"ETA {z.Eta:dd.MM HH:mm}{(z.Ata != null ? $", ATA {z.Ata:dd.MM HH:mm}" : "")}, ETD {z.Etd:dd.MM HH:mm}; " +
                          $"tahliye {z.GelenKonteynerler.Count(k => k.Durum != KonteynerDurumu.Beklenen)}/{z.PlanlananTahliye}, " +
                          $"yükleme {z.GidenKonteynerler.Count(k => k.Durum == KonteynerDurumu.Yuklendi)}/{z.PlanlananYukleme}; " +
                          $"AI gecikme riski %{risk} (≈{saat} sa) — {ac}");
        }

        // Uyarılar
        sb.AppendLine();
        sb.AppendLine("--- Açık uyarılar (önem sırasına göre, en fazla 20) ---");
        var uyarilar = db.Uyarilar.AsNoTracking().Where(u => !u.CozulduMu)
            .OrderByDescending(u => u.Seviye).ThenByDescending(u => u.Tarih).Take(20).ToList();
        if (uyarilar.Count == 0) sb.AppendLine("Açık uyarı yok.");
        foreach (var u in uyarilar)
            sb.AppendLine($"- [{u.Seviye.Aciklama()}] {u.Kategori}: {u.Baslik}. {u.Detay}");

        // En uzun bekleyenler
        sb.AppendLine();
        sb.AppendLine("--- Sahada en uzun bekleyen 5 konteyner ---");
        var uzun = db.Konteynerler.AsNoTracking().Include(k => k.Musteri)
            .Where(k => (k.Durum == KonteynerDurumu.Sahada || k.Durum == KonteynerDurumu.Gumrukte) && k.SahaGirisTarihi != null)
            .OrderBy(k => k.SahaGirisTarihi).Take(5).ToList();
        foreach (var k in uzun)
            sb.AppendLine($"- {k.KonteynerNo} {k.Tip.Aciklama()}, {k.Musteri?.Unvan}, konum {k.Konum}, " +
                          $"{(simdi - k.SahaGirisTarihi!.Value).TotalDays:0.#} gündür sahada");

        // Soruya özel ayrıntılar
        if (!string.IsNullOrWhiteSpace(soru))
        {
            foreach (Match m in KonteynerNoRegex().Matches(soru.ToUpperInvariant()))
                KonteynerAyrintisi(db, m.Value, sb);

            var gemiler = db.Gemiler.AsNoTracking().Select(g => g.Ad).ToList();
            foreach (var ad in gemiler.Where(ad => IcerirMi(soru, ad)))
                GemiAyrintisi(db, ad, sb);

            var musteriler = db.Musteriler.AsNoTracking().ToList();
            foreach (var mu in musteriler.Where(mu => IcerirMi(soru, mu.Unvan.Split(' ')[0])))
                MusteriAyrintisi(db, mu, sb);
        }

        return sb.ToString();
    }

    private static bool IcerirMi(string soru, string ad)
    {
        var anahtar = ad.Replace("MV ", "", StringComparison.OrdinalIgnoreCase).Trim();
        return anahtar.Length >= 3 && soru.Contains(anahtar, StringComparison.CurrentCultureIgnoreCase);
    }

    internal static void KonteynerAyrintisi(LimanDbContext db, string no, StringBuilder sb)
    {
        var k = db.Konteynerler.AsNoTracking().Include(x => x.Musteri)
            .Include(x => x.GelisZiyareti).ThenInclude(z => z!.Gemi)
            .Include(x => x.GidisZiyareti).ThenInclude(z => z!.Gemi)
            .FirstOrDefault(x => x.KonteynerNo == no);
        sb.AppendLine();
        if (k == null) { sb.AppendLine($"--- {no}: sistemde kayıtlı değil ---"); return; }
        sb.AppendLine($"--- Konteyner {k.KonteynerNo} ayrıntısı ---");
        sb.AppendLine($"Tip {k.Tip.Aciklama()}, {k.YukDurumu.Aciklama()}, {k.Yon.Aciklama()}, durum {k.Durum.Aciklama()}, konum {k.Konum}, " +
                      $"brüt {k.BrutAgirlikKg} kg, müşteri {k.Musteri?.Unvan ?? "-"}, IMDG {k.ImdgSinifi ?? "yok"}, " +
                      $"sıcaklık ayar/ölçülen {k.AyarSicaklik?.ToString("0.0") ?? "-"}/{k.OlculenSicaklik?.ToString("0.0") ?? "-"} °C, " +
                      $"geliş gemisi {k.GelisZiyareti?.Gemi.Ad ?? "-"}, gidiş gemisi {k.GidisZiyareti?.Gemi.Ad ?? "-"}, " +
                      $"saha giriş {k.SahaGirisTarihi?.ToString("dd.MM.yyyy HH:mm") ?? "-"}.");
        var tahmin = TahminServisi.Egit(db);
        var (gun, dayanak) = tahmin.BeklemeTahmini(k);
        sb.AppendLine($"AI bekleme tahmini: {gun} gün ({dayanak}).");
        var hareketler = db.Hareketler.AsNoTracking().Where(h => h.KonteynerId == k.Id).OrderBy(h => h.Tarih).ToList();
        foreach (var h in hareketler)
            sb.AppendLine($"  {h.Tarih:dd.MM.yyyy HH:mm} {h.Tip.Aciklama()} {h.Konumdan} → {h.Konuma} ({h.Ekipman}, {h.Operator}) {h.Aciklama}");
    }

    private static void GemiAyrintisi(LimanDbContext db, string gemiAdi, StringBuilder sb)
    {
        var g = db.Gemiler.AsNoTracking().Include(x => x.Ziyaretler).ThenInclude(z => z.Rihtim)
            .FirstOrDefault(x => x.Ad == gemiAdi);
        if (g == null) return;
        sb.AppendLine();
        sb.AppendLine($"--- Gemi {g.Ad} ayrıntısı ---");
        sb.AppendLine($"IMO {g.ImoNo}, bayrak {g.Bayrak}, hat {g.Operator}, boy {g.UzunlukM} m, kapasite {g.KapasiteTeu} TEU.");
        foreach (var z in g.Ziyaretler.OrderByDescending(z => z.Eta).Take(6))
        {
            var gecikme = z.Ata != null ? $", varış sapması {(z.Ata.Value - z.Eta).TotalHours:+0.0;-0.0} sa" : "";
            sb.AppendLine($"  Sefer {z.SeferNo}: {z.Durum.Aciklama()}, rıhtım {z.Rihtim?.Kod ?? "-"}, ETA {z.Eta:dd.MM HH:mm}, ETD {z.Etd:dd.MM HH:mm}{gecikme}");
        }
    }

    private static void MusteriAyrintisi(LimanDbContext db, Musteri m, StringBuilder sb)
    {
        var konteynerler = db.Konteynerler.AsNoTracking().Where(k => k.MusteriId == m.Id).ToList();
        var aktif = konteynerler.Where(k => k.Durum is KonteynerDurumu.Sahada or KonteynerDurumu.Gumrukte or KonteynerDurumu.Beklenen).ToList();
        sb.AppendLine();
        sb.AppendLine($"--- Müşteri {m.Unvan} ---");
        sb.AppendLine($"Toplam {konteynerler.Count} konteyner kaydı; aktif {aktif.Count} " +
                      $"(sahada {aktif.Count(k => k.Durum == KonteynerDurumu.Sahada)}, gümrükte {aktif.Count(k => k.Durum == KonteynerDurumu.Gumrukte)}, " +
                      $"beklenen {aktif.Count(k => k.Durum == KonteynerDurumu.Beklenen)}).");
        foreach (var k in aktif.Take(15))
            sb.AppendLine($"  {k.KonteynerNo} {k.Tip.Aciklama()} {k.Durum.Aciklama()} {k.Konum}");
    }
}
