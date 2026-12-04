using System.Text.Json;
using AkilliLiman.Core.Veri;
using AkilliLiman.Core.YapayZeka;

namespace AkilliLiman.Core;

/// <summary>appsettings.json dosyasını okur ve ilgili statik ayarları atar.</summary>
public static class Ayarlar
{
    public static string Tema { get; private set; } = "WXI";
    public static string Palet { get; private set; } = "Default";
    /// <summary>Arka planda periyodik sensör okuması + anomali taraması yapılsın mı?</summary>
    public static bool CanliIzleme { get; private set; } = true;
    public static int TaramaSaniye { get; private set; } = 120;

    public static void Yukle(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu)) return;
        using var belge = JsonDocument.Parse(File.ReadAllText(dosyaYolu),
            new JsonDocumentOptions { CommentHandling = JsonCommentHandling.Skip, AllowTrailingCommas = true });
        var kok = belge.RootElement;

        if (kok.TryGetProperty("ConnectionStrings", out var cs) && cs.TryGetProperty("LimanDb", out var lim))
            LimanDbContext.BaglantiCumlesi = lim.GetString() ?? LimanDbContext.BaglantiCumlesi;

        if (kok.TryGetProperty("Ollama", out var o))
        {
            if (o.TryGetProperty("Adres", out var a)) OllamaIstemcisi.Adres = a.GetString() ?? OllamaIstemcisi.Adres;
            if (o.TryGetProperty("Model", out var m)) OllamaIstemcisi.Model = m.GetString() ?? OllamaIstemcisi.Model;
            if (o.TryGetProperty("GorselModel", out var gm)) OllamaIstemcisi.GorselModel = gm.GetString() ?? OllamaIstemcisi.GorselModel;
            if (o.TryGetProperty("Sicaklik", out var s)) OllamaIstemcisi.Sicaklik = s.GetDouble();
            if (o.TryGetProperty("ZamanAsimiSaniye", out var z)) OllamaIstemcisi.ZamanAsimiSaniye = z.GetInt32();
        }

        if (kok.TryGetProperty("Arayuz", out var ui))
        {
            if (ui.TryGetProperty("Tema", out var t)) Tema = t.GetString() ?? Tema;
            if (ui.TryGetProperty("Palet", out var p)) Palet = p.GetString() ?? Palet;
            if (ui.TryGetProperty("CanliIzleme", out var ci)) CanliIzleme = ci.ValueKind == JsonValueKind.True;
            if (ui.TryGetProperty("TaramaSaniye", out var ts) && ts.TryGetInt32(out var tsi)) TaramaSaniye = tsi;
        }
    }
}
