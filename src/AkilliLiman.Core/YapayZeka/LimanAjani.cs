using System.Text;
using AkilliLiman.Core.Servisler;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.YapayZeka;

/// <summary>
/// Araç kullanan (tool-calling) yapay zeka ajanı. Model, soruyu yanıtlamak için hangi aracı
/// çağıracağına kendisi karar verir; veritabanını sorgular, öneri alır ve kullanıcı onayıyla işlem yapar
/// (konteyner taşıma, uyarı kapatma). Her araç çağrısı ekranda şeffaf biçimde gösterilir.
/// </summary>
public sealed class LimanAjani
{
    private const int AzamiAdim = 6;
    private readonly OllamaIstemcisi _ollama = new();
    private readonly List<SohbetMesaji> _gecmis = new();

    /// <summary>Veriyi değiştiren araçlar çalışmadan önce kullanıcıdan onay ister.</summary>
    public Func<string, Task<bool>> OnayIste { get; set; } = _ => Task.FromResult(false);

    public void GecmisiTemizle() => _gecmis.Clear();

    private static readonly AracTanimi[] Araclar =
    {
        new("konteyner_ara", "Konteyner numarasının bir kısmına veya müşteri adına göre konteyner arar (en fazla 15 sonuç).",
            new() { ["sorgu"] = ("string", "Konteyner numarası (tamamı ya da bir kısmı) veya müşteri ünvanından bir kelime") }, new[] { "sorgu" }),
        new("konteyner_detay", "Tek bir konteynerin tüm bilgilerini, konumunu, AI bekleme tahminini ve hareket geçmişini getirir.",
            new() { ["konteyner_no"] = ("string", "11 karakterlik konteyner numarası, ör. ANKU1234560") }, new[] { "konteyner_no" }),
        new("gemi_durumu", "Rıhtımdaki ve beklenen gemi ziyaretlerini AI gecikme riskiyle listeler. Gemi adı verilirse filtreler.",
            new() { ["gemi_adi"] = ("string", "İsteğe bağlı gemi adı ya da bir kısmı") }, Array.Empty<string>()),
        new("acik_uyarilar", "Açık uyarıları (anomali) listeler. Seviye verilebilir: Kritik, Uyarı, Bilgi.",
            new() { ["seviye"] = ("string", "İsteğe bağlı seviye filtresi") }, Array.Empty<string>()),
        new("saha_dolulugu", "Saha bloklarının doluluk oranlarını ve genel saha istatistiklerini getirir.",
            new(), Array.Empty<string>()),
        new("yerlesim_oner", "Bir konteyner için akıllı yerleşim motorundan en iyi 3 saha konumunu ve gerekçelerini alır.",
            new() { ["konteyner_no"] = ("string", "Konteyner numarası") }, new[] { "konteyner_no" }),
        new("konteyner_tasi", "Konteyneri sahada belirtilen yığına taşır (beklenen konteyner ise gemiden tahliye eder). Kullanıcı onayı gerekir.",
            new()
            {
                ["konteyner_no"] = ("string", "Konteyner numarası"),
                ["blok"] = ("string", "Hedef blok kodu: A, B, C, D, R veya H"),
                ["bay"] = ("integer", "Hedef bay numarası"),
                ["sira"] = ("integer", "Hedef sıra numarası"),
            }, new[] { "konteyner_no", "blok", "bay", "sira" }),
        new("uyari_kapat", "Bir uyarıyı çözüldü olarak işaretler. Kullanıcı onayı gerekir.",
            new() { ["uyari_id"] = ("integer", "acik_uyarilar aracından dönen uyarı numarası") }, new[] { "uyari_id" }),
        new("anomali_taramasi", "Kural motorunu çalıştırarak tüm limanı yeniden tarar, yeni uyarı sayısını döndürür.",
            new(), Array.Empty<string>()),
    };

    public async Task<string> CalistirAsync(string soru, IProgress<string> gunluk, CancellationToken ct = default)
    {
        var mesajlar = new List<SohbetMesaji>
        {
            SohbetMesaji.Sistem(
                $"""
                Sen Akıllı Liman Otomasyonu'nun işlem yapabilen yapay zeka ajanısın. Şu an: {DateTime.Now:dd.MM.yyyy HH:mm}.
                Kurallar:
                1. Veriyi her soruda araçlarla yeniden getir; önceki konuşmaya dayanma, veri uydurma.
                2. Her adımda tek araç çağır, sonucunu gör, sonra karar ver.
                3. Gemi gecikmesi için gemi_durumu aracını kullan ve gecikme riski yüzdesine bak.
                4. Taşımadan önce yerlesim_oner çağır ve hedefi sadece onun önerdiği konumlardan seç. Öneri yoksa taşıma yapma, nedenini açıkla.
                5. konteyner_tasi ve uyari_kapat için onayı sistem kullanıcıdan alır.
                6. Bütün araç sonuçlarını aldıktan sonra Türkçe, kısa, maddeli bir son yanıt yaz; yalnızca araç sonuçlarındaki bilgileri kullan.
                """),
        };
        mesajlar.AddRange(_gecmis.TakeLast(6));
        mesajlar.Add(SohbetMesaji.Kullanici(soru));

        for (int adim = 0; adim < AzamiAdim; adim++)
        {
            var yanit = await _ollama.SohbetDetayliAsync(mesajlar, Araclar, null, null, ct, sicaklik: 0.1);
            // Küçük modeller bazen araç çağrısını metin (JSON) olarak yazar: ilk çağrıyı yakalayıp gerçek çağrıya çevir
            if (yanit.AracCagrilari is not { Count: > 0 } && MetindekiCagri(yanit.Icerik) is { } yakalanan)
                yanit = new SohbetMesaji("assistant", "") { AracCagrilari = new() { yakalanan } };
            mesajlar.Add(yanit);

            if (yanit.AracCagrilari is not { Count: > 0 } cagrilar)
            {
                _gecmis.Add(SohbetMesaji.Kullanici(soru));
                _gecmis.Add(SohbetMesaji.Asistan(yanit.Icerik));
                return yanit.Icerik.Trim();
            }

            foreach (var c in cagrilar)
            {
                var f = c.Fonksiyon;
                gunluk.Report($"🔧 {f.Ad}({ArgumanMetni(f)})");
                string sonuc;
                try
                {
                    sonuc = await Task.Run(() => AracCalistir(f), ct);
                    if (sonuc.StartsWith("ONAY:"))
                    {
                        var aciklama = sonuc[5..];
                        sonuc = await OnayIste(aciklama) ? await Task.Run(() => YazmaAraciCalistir(f), ct)
                                                         : "Kullanıcı bu işlemi ONAYLAMADI, işlem yapılmadı.";
                    }
                }
                catch (Exception ex)
                {
                    sonuc = "HATA: " + ex.Message;
                }
                gunluk.Report("   ↳ " + Kisalt(sonuc, 160));
                mesajlar.Add(SohbetMesaji.AracSonucu(f.Ad, sonuc));
            }
        }
        return "Ajan izin verilen adım sayısında sonuca ulaşamadı. Soruyu daha net sorabilir misiniz?";
    }

    private static readonly System.Text.RegularExpressions.Regex CagriDeseni = new(
        "\\{\\s*\"name\"\\s*:\\s*\"(?<ad>\\w+)\"\\s*,\\s*\"(arguments|parameters)\"\\s*:\\s*(?<arg>\\{[^{}]*\\})\\s*\\}",
        System.Text.RegularExpressions.RegexOptions.Compiled);

    /// <summary>Metin içinde JSON olarak yazılmış ilk geçerli araç çağrısını bulur.</summary>
    private static AracCagrisi? MetindekiCagri(string metin)
    {
        if (string.IsNullOrEmpty(metin)) return null;
        foreach (System.Text.RegularExpressions.Match m in CagriDeseni.Matches(metin))
        {
            var ad = m.Groups["ad"].Value;
            if (Araclar.All(a => a.Ad != ad)) continue;
            try
            {
                using var belge = System.Text.Json.JsonDocument.Parse(m.Groups["arg"].Value);
                return new AracCagrisi { Fonksiyon = new AracFonksiyonu { Ad = ad, Argumanlar = belge.RootElement.Clone() } };
            }
            catch (System.Text.Json.JsonException) { }
        }
        return null;
    }

    private static string ArgumanMetni(AracFonksiyonu f) =>
        f.Argumanlar.ValueKind == System.Text.Json.JsonValueKind.Object
            ? string.Join(", ", f.Argumanlar.EnumerateObject().Select(p => $"{p.Name}: {p.Value}"))
            : "";

    private static string Kisalt(string s, int n)
    {
        s = s.Replace("\r", "").Replace("\n", " | ");
        return s.Length <= n ? s : s[..n] + "…";
    }

    // ------------------------------------------------------------------
    //  Araçların gerçeklenmesi (salt-okunur olanlar doğrudan, yazanlar onay sonrası)
    // ------------------------------------------------------------------

    private static string AracCalistir(AracFonksiyonu f)
    {
        using var db = new LimanDbContext();
        var sb = new StringBuilder();
        switch (f.Ad)
        {
            case "konteyner_ara":
            {
                var q = (f.Metin("sorgu") ?? "").Trim();
                var buyuk = q.ToUpperInvariant();
                var liste = db.Konteynerler.AsNoTracking().Include(k => k.Musteri)
                    .Where(k => k.KonteynerNo.Contains(buyuk) || (k.Musteri != null && k.Musteri.Unvan.Contains(q)))
                    .OrderBy(k => k.Durum).Take(15).ToList();
                if (liste.Count == 0) return $"'{q}' için konteyner bulunamadı.";
                foreach (var k in liste)
                    sb.AppendLine($"{k.KonteynerNo} | {k.Tip.Aciklama()} | {k.Durum.Aciklama()} | konum {k.Konum} | {k.Musteri?.Unvan}");
                return sb.ToString();
            }
            case "konteyner_detay":
            {
                var no = (f.Metin("konteyner_no") ?? "").Trim().ToUpperInvariant();
                LimanAsistani.KonteynerAyrintisi(db, no, sb);
                return sb.ToString();
            }
            case "gemi_durumu":
            {
                var ad = f.Metin("gemi_adi");
                var tumu = new GemiServisi().ZiyaretleriListele(false)
                    .Where(z => z.GecikmeRiski != null)
                    .OrderByDescending(z => z.GecikmeRiski).ToList();
                if (tumu.Count == 0) return "Rıhtımda veya beklenen gemi yok.";
                var enRiskli = tumu[0];
                sb.AppendLine($"LİMANDA GECİKME RİSKİ EN YÜKSEK GEMİ: {enRiskli.Gemi} (%{enRiskli.GecikmeRiski}, ≈{enRiskli.TahminiGecikmeSaat} sa) — {enRiskli.RiskAciklama}");
                var liste = tumu.Where(z => string.IsNullOrWhiteSpace(ad) || z.Gemi.Contains(ad, StringComparison.CurrentCultureIgnoreCase)).ToList();
                if (liste.Count == 0) liste = tumu;
                sb.AppendLine("Gemiler (riske göre azalan sırada):");
                foreach (var z in liste)
                    sb.AppendLine($"{z.Gemi} [{z.SeferNo}] {z.Durum}, rıhtım {z.Rihtim ?? "-"}, ETA {z.Eta:dd.MM HH:mm}, ETD {z.Etd:dd.MM HH:mm}, " +
                                  $"tahliye {z.Tahliye}, yükleme {z.Yukleme}" +
                                  (z.GecikmeRiski != null ? $", gecikme riski %{z.GecikmeRiski} (≈{z.TahminiGecikmeSaat} sa) — {z.RiskAciklama}" : ""));
                return sb.ToString();
            }
            case "acik_uyarilar":
            {
                var seviye = f.Metin("seviye");
                var liste = new AnomaliServisi().Listele(false)
                    .Where(u => string.IsNullOrWhiteSpace(seviye) || u.Seviye.Equals(seviye, StringComparison.CurrentCultureIgnoreCase))
                    .Take(20).ToList();
                if (liste.Count == 0) return "Açık uyarı yok.";
                foreach (var u in liste)
                    sb.AppendLine($"#{u.Id} [{u.Seviye}] {u.Kategori}: {u.Baslik} — {u.Detay}");
                return sb.ToString();
            }
            case "saha_dolulugu":
            {
                var o = new PanoServisi().Ozet();
                sb.AppendLine($"Sahada {o.SahadakiKonteyner} konteyner ({o.SahadakiTeu} TEU), genel doluluk %{o.SahaDolulukYuzde}, ortalama bekleme {o.OrtalamaBeklemeGun} gün.");
                foreach (var b in o.BlokDoluluk) sb.AppendLine($"{b.Etiket}: %{b.Deger}");
                return sb.ToString();
            }
            case "yerlesim_oner":
            {
                var k = KonteynerBul(db, f.Metin("konteyner_no"));
                var oneriler = new YerlesimServisi().Oner(k.Id, 3);
                if (oneriler.Count == 0)
                {
                    var gerekli = k.TehlikeliMi ? "H (tehlikeli madde)" : k.Tip.SogutmaliMi() && k.YukDurumu == YukDurumu.Dolu ? "R (prizli)" : "genel (A-D)";
                    var doluluk = string.Join(", ", new PanoServisi().Ozet().BlokDoluluk.Select(b => $"{b.Etiket} %{b.Deger}"));
                    return $"Uygun boş konum YOK. Bu konteyner yalnızca {gerekli} bloğuna konabilir ve bu alan dolu. " +
                           $"Blok doluluk: {doluluk}. Taşıma YAPILMAMALI; önce ilgili blokta yer açılmalı (ör. çıkışı yakın konteynerler sevk edilmeli).";
                }
                foreach (var o in oneriler) sb.AppendLine($"{o.Konum} (puan {o.Puan}): {o.Gerekce}");
                return sb.ToString();
            }
            case "konteyner_tasi":
            {
                var k = KonteynerBul(db, f.Metin("konteyner_no"));
                var hata = HedefHatasi(db, k, f.Metin("blok")?.ToUpperInvariant(), f.Sayi("bay"), f.Sayi("sira"));
                if (hata != null) return "HATA: " + hata + " Taşıma yapılmadı; yerlesim_oner aracının önerdiği bir konum kullan.";
                var hedef = $"{f.Metin("blok")?.ToUpperInvariant()}-{f.Sayi("bay"):00}-{f.Sayi("sira"):00}";
                var islem = k.Durum == KonteynerDurumu.Beklenen ? "gemiden tahliye edilip" : "sahada";
                return $"ONAY:{k.KonteynerNo} ({k.Tip.Aciklama()}, şu an {k.Konum}) {islem} {hedef} yığınına taşınacak. Onaylıyor musunuz?";
            }
            case "uyari_kapat":
            {
                var id = f.Sayi("uyari_id") ?? throw new InvalidOperationException("uyari_id gerekli.");
                var u = db.Uyarilar.AsNoTracking().FirstOrDefault(x => x.Id == id) ?? throw new InvalidOperationException($"#{id} numaralı uyarı yok.");
                return $"ONAY:#{u.Id} numaralı uyarı ({u.Baslik}) çözüldü olarak kapatılacak. Onaylıyor musunuz?";
            }
            case "anomali_taramasi":
            {
                var s = new AnomaliServisi().Tara();
                return $"Tarama tamamlandı: {s.Yeni} yeni uyarı, {s.OtomatikCozulen} otomatik çözülen, toplam açık {s.ToplamAcik}.";
            }
            default:
                return $"Bilinmeyen araç: {f.Ad}";
        }
    }

    private static string YazmaAraciCalistir(AracFonksiyonu f)
    {
        using var db = new LimanDbContext();
        switch (f.Ad)
        {
            case "konteyner_tasi":
            {
                var k = KonteynerBul(db, f.Metin("konteyner_no"));
                new KonteynerServisi().HareketKaydet(new HareketGirdisi
                {
                    KonteynerId = k.Id,
                    Tip = k.Durum == KonteynerDurumu.Beklenen ? HareketTipi.GemidenTahliye : HareketTipi.SahaIciTasima,
                    HedefBlok = f.Metin("blok")?.ToUpperInvariant(),
                    HedefBay = f.Sayi("bay"),
                    HedefSira = f.Sayi("sira"),
                    Operator = "AI Ajan",
                    Aciklama = "Yapay zeka ajanı tarafından kullanıcı onayıyla yapıldı",
                });
                return $"BAŞARILI: {k.KonteynerNo} yeni konumu {KonteynerBul(db, k.KonteynerNo).Konum}.";
            }
            case "uyari_kapat":
                new AnomaliServisi().CozulduIsaretle(new[] { f.Sayi("uyari_id")!.Value });
                return "BAŞARILI: uyarı çözüldü olarak işaretlendi.";
            default:
                return "Bu araç veri değiştirmez.";
        }
    }

    /// <summary>Taşıma hedefini onay sorulmadan önce doğrular: blok / bay / sıra aralığı, yığın doluluğu, reefer ve IMDG kuralları.</summary>
    private static string? HedefHatasi(LimanDbContext db, Konteyner k, string? blokKodu, int? bay, int? sira)
    {
        var blok = SahaYapisi.Blok(blokKodu);
        if (blok == null) return $"'{blokKodu}' diye bir blok yok (geçerli: {string.Join(", ", SahaYapisi.Bloklar.Select(b => b.Kod))}).";
        if (bay is null || sira is null || bay < 1 || bay > blok.BaySayisi || sira < 1 || sira > blok.SiraSayisi)
            return $"{blok.Kod} bloğunda bay 1-{blok.BaySayisi}, sıra 1-{blok.SiraSayisi} aralığında olmalı.";
        if (k.Tip.SogutmaliMi() && k.YukDurumu == YukDurumu.Dolu && !blok.SogutmaliPriz)
            return "Dolu soğutmalı konteyner yalnızca prizli R bloğuna konabilir.";
        if (k.TehlikeliMi && !blok.TehlikeliMaddeAlani)
            return "Tehlikeli madde içeren konteyner yalnızca H bloğuna konabilir.";
        int yukseklik = db.Konteynerler.Count(x => x.Id != k.Id && x.Blok == blok.Kod && x.Bay == bay && x.Sira == sira);
        if (yukseklik >= blok.AzamiKat) return $"{blok.Kod}-{bay:00}-{sira:00} yığını dolu ({blok.AzamiKat} kat).";
        return null;
    }

    private static Konteyner KonteynerBul(LimanDbContext db, string? no)
    {
        no = (no ?? "").Trim().ToUpperInvariant();
        if (no.Length == 0)
            throw new InvalidOperationException("konteyner_no parametresi verilmedi. Aracı konteyner numarasıyla (ör. ANKU1234560) yeniden çağır.");
        return db.Konteynerler.AsNoTracking().FirstOrDefault(k => k.KonteynerNo == no)
               ?? throw new InvalidOperationException($"{no} numaralı konteyner sistemde yok.");
    }
}
