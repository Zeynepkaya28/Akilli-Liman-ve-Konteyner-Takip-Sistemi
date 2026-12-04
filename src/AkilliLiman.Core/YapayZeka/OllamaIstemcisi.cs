using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AkilliLiman.Core.YapayZeka;

/// <summary>Ollama /api/chat mesajı. Metin, görsel (base64) ve araç çağrılarını taşıyabilir.</summary>
public sealed class SohbetMesaji
{
    public SohbetMesaji() { }

    public SohbetMesaji(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }

    [JsonPropertyName("role")] public string Rol { get; set; } = "user";
    [JsonPropertyName("content")] public string Icerik { get; set; } = "";

    [JsonPropertyName("images"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<string>? Gorseller { get; set; }

    [JsonPropertyName("tool_calls"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<AracCagrisi>? AracCagrilari { get; set; }

    [JsonPropertyName("tool_name"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? AracAdi { get; set; }

    public static SohbetMesaji Sistem(string m) => new("system", m);
    public static SohbetMesaji Kullanici(string m) => new("user", m);
    public static SohbetMesaji Asistan(string m) => new("assistant", m);
    public static SohbetMesaji AracSonucu(string arac, string sonuc) => new("tool", sonuc) { AracAdi = arac };
}

public sealed class AracCagrisi
{
    [JsonPropertyName("function")] public AracFonksiyonu Fonksiyon { get; set; } = new();
}

public sealed class AracFonksiyonu
{
    [JsonPropertyName("name")] public string Ad { get; set; } = "";
    [JsonPropertyName("arguments")] public JsonElement Argumanlar { get; set; }

    public string? Metin(string ad) =>
        Argumanlar.ValueKind == JsonValueKind.Object && Argumanlar.TryGetProperty(ad, out var v)
            ? v.ValueKind == JsonValueKind.String ? v.GetString() : v.ToString()
            : null;

    public int? Sayi(string ad) => int.TryParse(Metin(ad), out var i) ? i : null;
}

/// <summary>Modele sunulan bir aracın (fonksiyonun) JSON şeması.</summary>
public sealed record AracTanimi(string Ad, string Aciklama, Dictionary<string, (string Tip, string Aciklama)> Parametreler, string[] Zorunlu)
{
    public object OllamaBicimi() => new
    {
        type = "function",
        function = new
        {
            name = Ad,
            description = Aciklama,
            parameters = new
            {
                type = "object",
                properties = Parametreler.ToDictionary(p => p.Key, p => (object)new { type = p.Value.Tip, description = p.Value.Aciklama }),
                required = Zorunlu,
            },
        },
    };
}

/// <summary>Yerel Ollama sunucusu (http://localhost:11434) için REST istemcisi: sohbet, araç çağırma, görsel ve model indirme.</summary>
public sealed class OllamaIstemcisi
{
    public static string Adres { get; set; } = "http://localhost:11434";
    public static string Model { get; set; } = "qwen2.5:7b";
    public static string GorselModel { get; set; } = "qwen2.5vl:7b";
    public static double Sicaklik { get; set; } = 0.3;
    public static int ZamanAsimiSaniye { get; set; } = 180;

    private static readonly HttpClient Http = new() { Timeout = Timeout.InfiniteTimeSpan };
    private static readonly JsonSerializerOptions JsonAyar = new() { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };

    private sealed record EtiketYaniti([property: JsonPropertyName("models")] List<ModelBilgisi>? Modeller);
    private sealed record ModelBilgisi([property: JsonPropertyName("name")] string Ad);
    private sealed record SohbetYaniti([property: JsonPropertyName("message")] SohbetMesaji? Mesaj);
    private sealed record IndirmeSatiri(
        [property: JsonPropertyName("status")] string? Durum,
        [property: JsonPropertyName("total")] long? Toplam,
        [property: JsonPropertyName("completed")] long? Tamamlanan,
        [property: JsonPropertyName("error")] string? Hata);

    /// <summary>Sunucuya ulaşılabiliyor mu, hangi modeller yüklü?</summary>
    public async Task<(bool Calisiyor, List<string> Modeller, string? Hata)> DurumAsync(CancellationToken ct = default)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(4));
            var yanit = await Http.GetFromJsonAsync<EtiketYaniti>($"{Adres.TrimEnd('/')}/api/tags", cts.Token);
            return (true, yanit?.Modeller?.Select(m => m.Ad).ToList() ?? new(), null);
        }
        catch (Exception ex)
        {
            return (false, new(), ex.Message);
        }
    }

    public static bool ModelYukluMu(IEnumerable<string> modeller, string model) =>
        modeller.Any(m => m.Equals(model, StringComparison.OrdinalIgnoreCase)
                          || (!model.Contains(':') && m.StartsWith(model + ":", StringComparison.OrdinalIgnoreCase)));

    /// <summary>Basit sohbet: yanıt metnini döndürür.</summary>
    public async Task<string> SohbetAsync(IEnumerable<SohbetMesaji> mesajlar, CancellationToken ct = default) =>
        (await SohbetDetayliAsync(mesajlar, null, null, null, ct)).Icerik.Trim();

    /// <summary>
    /// Ayrıntılı sohbet çağrısı. araclar verilirse model araç çağırabilir (tool calling);
    /// format = "json" ise yanıt geçerli JSON olmaya zorlanır; model boşsa varsayılan model kullanılır.
    /// </summary>
    public async Task<SohbetMesaji> SohbetDetayliAsync(IEnumerable<SohbetMesaji> mesajlar, IEnumerable<AracTanimi>? araclar,
        string? format, string? model, CancellationToken ct = default, double? sicaklik = null)
    {
        model ??= Model;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        cts.CancelAfter(TimeSpan.FromSeconds(ZamanAsimiSaniye));
        var istek = new Dictionary<string, object>
        {
            ["model"] = model,
            ["messages"] = mesajlar,
            ["stream"] = false,
            ["options"] = new { temperature = sicaklik ?? Sicaklik, num_ctx = 8192 },
        };
        if (araclar != null) istek["tools"] = araclar.Select(a => a.OllamaBicimi()).ToList();
        if (format != null) istek["format"] = format;

        HttpResponseMessage yanit;
        try
        {
            yanit = await Http.PostAsJsonAsync($"{Adres.TrimEnd('/')}/api/chat", istek, JsonAyar, cts.Token);
        }
        catch (HttpRequestException ex)
        {
            throw new InvalidOperationException(
                $"Ollama sunucusuna ulaşılamadı ({Adres}). Ollama uygulamasının açık olduğundan emin olun.\n{ex.Message}", ex);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new InvalidOperationException($"Yapay zeka yanıtı {ZamanAsimiSaniye} saniye içinde gelmedi.");
        }

        if (!yanit.IsSuccessStatusCode)
        {
            var govde = await yanit.Content.ReadAsStringAsync(ct);
            if (govde.Contains("not found", StringComparison.OrdinalIgnoreCase))
                throw new ModelYokException(model);
            if (govde.Contains("does not support tools", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException($"'{model}' modeli araç çağırmayı (tool calling) desteklemiyor. appsettings.json'da qwen2.5 / llama3.1 gibi bir model seçin.");
            throw new InvalidOperationException($"Ollama hatası ({(int)yanit.StatusCode}): {govde}");
        }

        var sonuc = await yanit.Content.ReadFromJsonAsync<SohbetYaniti>(cancellationToken: cts.Token);
        return sonuc?.Mesaj ?? new SohbetMesaji("assistant", "");
    }

    /// <summary>Modeli Ollama kütüphanesinden indirir; ilerleme (durum, 0-1 oran) bildirir.</summary>
    public async Task ModelIndirAsync(string model, IProgress<(string Durum, double Oran)> ilerleme, CancellationToken ct = default)
    {
        using var istek = new HttpRequestMessage(HttpMethod.Post, $"{Adres.TrimEnd('/')}/api/pull")
        {
            Content = JsonContent.Create(new { model, stream = true }),
        };
        using var yanit = await Http.SendAsync(istek, HttpCompletionOption.ResponseHeadersRead, ct);
        yanit.EnsureSuccessStatusCode();
        using var akis = await yanit.Content.ReadAsStreamAsync(ct);
        using var okuyucu = new StreamReader(akis);
        while (await okuyucu.ReadLineAsync(ct) is { } satir)
        {
            if (string.IsNullOrWhiteSpace(satir)) continue;
            var s = JsonSerializer.Deserialize<IndirmeSatiri>(satir);
            if (s?.Hata != null) throw new InvalidOperationException("Model indirilemedi: " + s.Hata);
            double oran = s?.Toplam > 0 ? (double)(s.Tamamlanan ?? 0) / s.Toplam.Value : -1;
            ilerleme.Report((s?.Durum ?? "", oran));
        }
    }
}

/// <summary>İstenen model Ollama'da yüklü değil.</summary>
public sealed class ModelYokException(string model)
    : InvalidOperationException($"'{model}' modeli Ollama'da yüklü değil. Uygulamadaki 'Modeli İndir' düğmesini kullanın ya da terminalde çalıştırın:\n  ollama pull {model}")
{
    public string Model { get; } = model;
}
