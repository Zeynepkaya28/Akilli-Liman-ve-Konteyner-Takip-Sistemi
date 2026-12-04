namespace AkilliLiman.Core.Varliklar;

/// <summary>Bir saha bloğunun fiziksel tanımı.</summary>
public sealed record SahaBlogu(string Kod, string Ad, int BaySayisi, int SiraSayisi, int AzamiKat, bool SogutmaliPriz, bool TehlikeliMaddeAlani)
{
    public int Kapasite => BaySayisi * SiraSayisi * AzamiKat;
}

/// <summary>Konteyner sahasının yerleşim planı (blok / bay / sıra / kat).</summary>
public static class SahaYapisi
{
    public static IReadOnlyList<SahaBlogu> Bloklar { get; } = new[]
    {
        new SahaBlogu("A", "A Bloğu (İthalat)", 10, 6, 4, false, false),
        new SahaBlogu("B", "B Bloğu (İthalat)", 10, 6, 4, false, false),
        new SahaBlogu("C", "C Bloğu (İhracat)", 10, 6, 4, false, false),
        new SahaBlogu("D", "D Bloğu (İhracat / Boş)", 10, 6, 4, false, false),
        new SahaBlogu("R", "R Bloğu (Soğutmalı - Prizli)", 6, 6, 3, true, false),
        new SahaBlogu("H", "H Bloğu (Tehlikeli Madde)", 4, 4, 2, false, true),
    };

    public static SahaBlogu? Blok(string? kod) => Bloklar.FirstOrDefault(b => b.Kod == kod);

    public static int ToplamKapasite => Bloklar.Sum(b => b.Kapasite);
}

/// <summary>ISO 6346 konteyner numarası doğrulama ve kontrol basamağı hesaplama.</summary>
public static class Iso6346
{
    private static readonly int[] HarfDegerleri =
    {
        10, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 34, 35, 36, 37, 38
    };

    /// <summary>İlk 10 karakter için kontrol basamağını hesaplar (ör. "MSCU123456").</summary>
    public static int KontrolBasamagi(string ilkOn)
    {
        if (ilkOn.Length != 10) throw new ArgumentException("İlk 10 karakter gerekli.", nameof(ilkOn));
        double toplam = 0;
        for (int i = 0; i < 10; i++)
        {
            char c = char.ToUpperInvariant(ilkOn[i]);
            int deger = char.IsLetter(c) ? HarfDegerleri[c - 'A'] : c - '0';
            toplam += deger * Math.Pow(2, i);
        }
        return (int)(toplam % 11) % 10;
    }

    /// <summary>Numara biçim ve kontrol basamağı olarak geçerli mi?</summary>
    public static bool GecerliMi(string? no, out string hata)
    {
        hata = "";
        no = no?.Trim().ToUpperInvariant() ?? "";
        if (no.Length != 11) { hata = "Konteyner numarası 11 karakter olmalıdır (ör. MSCU1234565)."; return false; }
        for (int i = 0; i < 4; i++)
            if (no[i] < 'A' || no[i] > 'Z') { hata = "İlk 4 karakter harf olmalıdır (sahip kodu + kategori)."; return false; }
        if (no[3] is not ('U' or 'J' or 'Z')) { hata = "4. karakter ekipman kategorisi olmalıdır (U, J veya Z)."; return false; }
        for (int i = 4; i < 11; i++)
            if (!char.IsDigit(no[i])) { hata = "Son 7 karakter rakam olmalıdır."; return false; }
        int beklenen = KontrolBasamagi(no[..10]);
        if (no[10] - '0' != beklenen) { hata = $"Kontrol basamağı hatalı. Beklenen: {beklenen}"; return false; }
        return true;
    }

    public static string Olustur(string sahipKodu, int seriNo) =>
        sahipKodu + seriNo.ToString("000000") + KontrolBasamagi(sahipKodu + seriNo.ToString("000000"));
}
