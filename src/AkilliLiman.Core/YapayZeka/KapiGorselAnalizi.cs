using System.Text.Json;
using AkilliLiman.Core.Varliklar;
using AkilliLiman.Core.Veri;
using Microsoft.EntityFrameworkCore;

namespace AkilliLiman.Core.YapayZeka;

public sealed record HasarBulgusu(string Bolge, string Tur, string Siddet, string Aciklama);

public sealed class GorselAnalizSonucu
{
    public string? OkunanNo { get; set; }
    public string? DogrulanmisNo { get; set; }
    public string NoDurumu { get; set; } = "";
    public string? IsoTipKodu { get; set; }
    public bool MuhurGorunuyor { get; set; }
    public string GenelDurum { get; set; } = "";
    public List<HasarBulgusu> Hasarlar { get; set; } = new();
    public int GuvenYuzde { get; set; }
    public string? Notlar { get; set; }
    public Konteyner? EslesenKonteyner { get; set; }
    public double SureSaniye { get; set; }

    public bool AgirHasar => Hasarlar.Any(h => h.Siddet.StartsWith("y", StringComparison.OrdinalIgnoreCase))
                             || GenelDurum.Contains("ağır", StringComparison.OrdinalIgnoreCase);
}

/// <summary>
/// Akıllı Kapı: kapı kamerasından gelen konteyner fotoğrafını görsel dil modeliyle (VLM) analiz eder.
///  1) Konteyner numarasını okur (OCR),
///  2) ISO 6346 kontrol basamağıyla doğrular; tutmazsa sık OCR karışıklıklarını (O/0, I/1, B/8, S/5...) deneyerek düzeltir,
///  3) Görünür hasarları (göçük, delik, pas, kapı hasarı) sınıflandırır,
///  4) Sistemdeki kayıtla eşleştirir.
/// </summary>
public sealed class KapiGorselAnalizi
{
    private readonly OllamaIstemcisi _ollama = new();

    private const string Talimat =
        """
        Bu bir liman kapısı kamerasından alınmış konteyner fotoğrafıdır. Görüntüyü dikkatle incele ve YALNIZCA aşağıdaki
        alanlara sahip geçerli bir JSON nesnesi döndür:
        {
          "konteyner_no": "boşluksuz 11 karakter: 4 harf + 7 rakam (ör. ANKU1234560); okunamıyorsa boş metin",
          "iso_tip_kodu": "konteyner üzerindeki 4 karakterlik ISO boyut-tip kodu (ör. 22G1, 45G1, 45R1); yoksa boş",
          "muhur_gorunuyor": true veya false,
          "genel_durum": "Hasarsız" | "Hafif hasarlı" | "Ağır hasarlı",
          "hasarlar": [ { "bolge": "ör. sol yan panel, kapı, çatı, köşe", "tur": "göçük | delik | pas/korozyon | çizik | kapı hasarı | eğilme",
                          "siddet": "düşük | orta | yüksek", "aciklama": "kısa Türkçe açıklama" } ],
          "guven": 0-100 arası tamsayı (okuma ve tespit güvenin),
          "notlar": "varsa kısa Türkçe ek gözlem"
        }
        Önemli:
        - Konteyner numarasının son rakamı (kontrol basamağı) genellikle diğerlerinden biraz ayrı ve bir KUTU içinde yazılır; onu da numaraya dahil et.
        - Yüzeyi bölüm bölüm tara: kahverengi/turuncu pas ve korozyon lekeleri, koyu gölgeli göçük/çökme alanları,
          siyah delik veya yırtıklar, eğilmiş kapı kolları. Görünen her hasarı ayrı bir madde olarak listele.
        - Hasar yoksa "hasarlar" boş dizi olmalı. Görmediğin hasarı uydurma.
        """;

    public async Task<GorselAnalizSonucu> AnalizEtAsync(byte[] gorsel, CancellationToken ct = default)
    {
        var baslangic = DateTime.Now;
        var mesaj = new SohbetMesaji("user", Talimat) { Gorseller = new() { Convert.ToBase64String(gorsel) } };
        var yanit = await _ollama.SohbetDetayliAsync(new[] { mesaj }, null, "json", OllamaIstemcisi.GorselModel, ct);

        var sonuc = Ayristir(yanit.Icerik);
        sonuc.SureSaniye = (DateTime.Now - baslangic).TotalSeconds;
        await Task.Run(() => NumarayiDogrulaVeEslestir(sonuc), ct);
        return sonuc;
    }

    private static GorselAnalizSonucu Ayristir(string json)
    {
        var s = new GorselAnalizSonucu();
        try
        {
            using var belge = JsonDocument.Parse(json);
            var k = belge.RootElement;
            string Metin(string ad) => k.TryGetProperty(ad, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() ?? "" : "";
            s.OkunanNo = new string(Metin("konteyner_no").Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
            s.IsoTipKodu = Metin("iso_tip_kodu").Trim().ToUpperInvariant();
            s.MuhurGorunuyor = k.TryGetProperty("muhur_gorunuyor", out var m) && m.ValueKind == JsonValueKind.True;
            s.GenelDurum = Metin("genel_durum");
            s.Notlar = Metin("notlar");
            if (k.TryGetProperty("guven", out var g) && g.TryGetInt32(out var gi)) s.GuvenYuzde = Math.Clamp(gi, 0, 100);
            if (k.TryGetProperty("hasarlar", out var h) && h.ValueKind == JsonValueKind.Array)
                foreach (var x in h.EnumerateArray())
                {
                    string Al(string ad) => x.TryGetProperty(ad, out var v) ? v.ToString() : "";
                    s.Hasarlar.Add(new HasarBulgusu(Al("bolge"), Al("tur"), Al("siddet"), Al("aciklama")));
                }
        }
        catch (JsonException)
        {
            s.Notlar = "Model yanıtı JSON olarak çözümlenemedi: " + json;
        }
        // Model bazen hasar listelediği halde genel durumu "Hasarsız" yazar: bulgulara göre tutarlı hâle getir
        bool yuksek = s.Hasarlar.Any(h => h.Siddet.StartsWith("y", StringComparison.OrdinalIgnoreCase));
        if (s.Hasarlar.Count > 0 && (string.IsNullOrWhiteSpace(s.GenelDurum) || s.GenelDurum.Contains("Hasarsız", StringComparison.OrdinalIgnoreCase)))
            s.GenelDurum = yuksek ? "Ağır hasarlı" : "Hafif hasarlı";
        else if (string.IsNullOrWhiteSpace(s.GenelDurum))
            s.GenelDurum = "Hasarsız";
        return s;
    }

    // OCR'da sık karışan karakterler: harf bölgesi (ilk 4) ve rakam bölgesi (son 7) için ayrı eşleme
    private static readonly Dictionary<char, char> RakamaCevir = new() { ['O'] = '0', ['Q'] = '0', ['D'] = '0', ['I'] = '1', ['L'] = '1', ['Z'] = '2', ['S'] = '5', ['B'] = '8', ['G'] = '6', ['T'] = '7' };
    private static readonly Dictionary<char, char> HarfeCevir = new() { ['0'] = 'O', ['1'] = 'I', ['2'] = 'Z', ['5'] = 'S', ['8'] = 'B', ['6'] = 'G', ['7'] = 'T' };
    private static readonly Dictionary<char, char[]> RakamBenzer = new()
    {
        ['0'] = new[] { '8', '6', '9' }, ['1'] = new[] { '7' }, ['3'] = new[] { '8' }, ['5'] = new[] { '6' },
        ['6'] = new[] { '5', '8', '0' }, ['7'] = new[] { '1' }, ['8'] = new[] { '0', '3', '6', '9' }, ['9'] = new[] { '8', '0' },
    };

    private static void NumarayiDogrulaVeEslestir(GorselAnalizSonucu s)
    {
        var no = s.OkunanNo ?? "";
        bool basamakHesaplandi = false;
        // Kontrol basamağı okunamadıysa (10 karakter: 4 harf + 6 rakam) ISO 6346'ya göre hesaplanarak tamamlanır
        if (System.Text.RegularExpressions.Regex.IsMatch(no, "^[A-Z]{3}[UJZ][0-9]{6}$"))
        {
            no += Iso6346.KontrolBasamagi(no);
            basamakHesaplandi = true;
        }
        if (no.Length != 11)
        {
            s.NoDurumu = no.Length == 0 ? "Numara okunamadı." : $"Okunan değer 11 karakter değil ({no.Length}).";
            return;
        }

        // 1) Bölgeye göre karakter düzeltmesi (ilk 4 harf, son 7 rakam olmalı)
        var duz = no.Select((c, i) => i < 4 ? (HarfeCevir.TryGetValue(c, out var h) ? h : c)
                                            : (RakamaCevir.TryGetValue(c, out var r) ? r : c)).ToArray();
        var aday = new string(duz);

        using var db = new LimanDbContext();
        if (Iso6346.GecerliMi(aday, out _))
        {
            s.DogrulanmisNo = aday;
            s.NoDurumu = basamakHesaplandi ? $"✔ Kontrol basamağı görüntüden okunamadı; ISO 6346'ya göre hesaplandı ({aday[10]})."
                       : aday == no ? "✔ ISO 6346 kontrol basamağı doğru."
                       : $"✔ OCR karakter düzeltmesiyle doğrulandı ({no} → {aday}).";
        }
        else
        {
            // 2) Tek karakterlik benzer-rakam hatalarını dene; sistemde kayıtlı olanı tercih et
            var adaylar = new List<string>();
            for (int i = 4; i < 11; i++)
                if (RakamBenzer.TryGetValue(aday[i], out var benzerler))
                    foreach (var b in benzerler)
                    {
                        var t = aday[..i] + b + aday[(i + 1)..];
                        if (Iso6346.GecerliMi(t, out _)) adaylar.Add(t);
                    }
            var kayitli = adaylar.FirstOrDefault(a => db.Konteynerler.Any(k => k.KonteynerNo == a));
            if (kayitli != null)
            {
                s.DogrulanmisNo = kayitli;
                s.NoDurumu = $"⚠ Kontrol basamağı tutmadı; benzer karakter düzeltmesiyle sistemdeki {kayitli} bulundu.";
            }
            else
            {
                Iso6346.GecerliMi(aday, out var hata);
                s.NoDurumu = "✖ " + hata + " Görüntü kalitesini kontrol edin veya numarayı elle girin.";
            }
        }

        if (s.DogrulanmisNo != null)
            s.EslesenKonteyner = db.Konteynerler.AsNoTracking().Include(k => k.Musteri)
                .FirstOrDefault(k => k.KonteynerNo == s.DogrulanmisNo);
    }
}
