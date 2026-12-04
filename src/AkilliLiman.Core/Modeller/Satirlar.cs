using System.ComponentModel.DataAnnotations;

namespace AkilliLiman.Core.Modeller;

// Grid'lerde gösterilen salt-okunur satır modelleri.
// [Display] öznitelikleri DevExpress GridControl tarafından sütun başlığı olarak kullanılır.

public sealed class KonteynerSatir
{
    [Display(AutoGenerateField = false)] public int Id { get; init; }
    [Display(Name = "Konteyner No")] public string KonteynerNo { get; init; } = "";
    [Display(Name = "Tip")] public string Tip { get; init; } = "";
    [Display(Name = "Yük")] public string Yuk { get; init; } = "";
    [Display(Name = "Yön")] public string Yon { get; init; } = "";
    [Display(Name = "Durum")] public string Durum { get; init; } = "";
    [Display(Name = "Konum")] public string Konum { get; init; } = "";
    [Display(Name = "Müşteri")] public string? Musteri { get; init; }
    [Display(Name = "Brüt (kg)")] public int BrutAgirlikKg { get; init; }
    [Display(Name = "IMDG")] public string? Imdg { get; init; }
    [Display(Name = "Ayar °C")] public double? AyarSicaklik { get; init; }
    [Display(Name = "Ölçülen °C")] public double? OlculenSicaklik { get; init; }
    [Display(Name = "Saha Giriş")] public DateTime? SahaGiris { get; init; }
    [Display(Name = "Bekleme (gün)")] public double? BeklemeGun { get; init; }
    [Display(Name = "AI Tahmini Çıkış")] public DateTime? TahminiCikis { get; init; }
    [Display(Name = "Geliş Gemisi")] public string? GelisGemi { get; init; }
    [Display(Name = "Gidiş Gemisi")] public string? GidisGemi { get; init; }
}

public sealed class HareketSatir
{
    [Display(Name = "Tarih")] public DateTime Tarih { get; init; }
    [Display(Name = "Hareket")] public string Tip { get; init; } = "";
    [Display(Name = "Nereden")] public string? Konumdan { get; init; }
    [Display(Name = "Nereye")] public string? Konuma { get; init; }
    [Display(Name = "Ekipman")] public string? Ekipman { get; init; }
    [Display(Name = "Operatör")] public string? Operator { get; init; }
    [Display(Name = "Açıklama")] public string? Aciklama { get; init; }
}

public sealed class ZiyaretSatir
{
    [Display(AutoGenerateField = false)] public int Id { get; init; }
    [Display(Name = "Gemi")] public string Gemi { get; init; } = "";
    [Display(Name = "Sefer No")] public string SeferNo { get; init; } = "";
    [Display(Name = "Hat")] public string? Hat { get; init; }
    [Display(Name = "Rıhtım")] public string? Rihtim { get; init; }
    [Display(Name = "Durum")] public string Durum { get; init; } = "";
    [Display(Name = "ETA")] public DateTime Eta { get; init; }
    [Display(Name = "ATA")] public DateTime? Ata { get; init; }
    [Display(Name = "ETD")] public DateTime Etd { get; init; }
    [Display(Name = "ATD")] public DateTime? Atd { get; init; }
    [Display(Name = "Tahliye (P/G)")] public string Tahliye { get; init; } = "";
    [Display(Name = "Yükleme (P/G)")] public string Yukleme { get; init; } = "";
    [Display(Name = "AI Gecikme Riski %")] public int? GecikmeRiski { get; init; }
    [Display(Name = "AI Tahmini Gecikme (sa)")] public double? TahminiGecikmeSaat { get; init; }
    [Display(Name = "AI Değerlendirme")] public string? RiskAciklama { get; init; }
}

public sealed class UyariSatir
{
    [Display(AutoGenerateField = false)] public int Id { get; init; }
    [Display(Name = "Tarih")] public DateTime Tarih { get; init; }
    [Display(Name = "Seviye")] public string Seviye { get; init; } = "";
    [Display(Name = "Kategori")] public string Kategori { get; init; } = "";
    [Display(Name = "Başlık")] public string Baslik { get; init; } = "";
    [Display(Name = "Detay")] public string? Detay { get; init; }
    [Display(Name = "İlgili")] public string? Ilgili { get; init; }
    [Display(Name = "Kaynak")] public string Kaynak { get; init; } = "";
    [Display(Name = "Çözüldü")] public bool Cozuldu { get; init; }
}

public sealed record SecimOgesi(int Id, string Ad);

public sealed record GrafikNoktasi(string Etiket, double Deger);

public sealed record GunlukHareket(DateTime Gun, string Seri, int Adet);

public sealed class PanoOzeti
{
    public int SahadakiKonteyner { get; init; }
    public int SahadakiTeu { get; init; }
    public double SahaDolulukYuzde { get; init; }
    public int RihtimdakiGemi { get; init; }
    public int Beklenen48SaatGemi { get; init; }
    public int AcikKritikUyari { get; init; }
    public int AcikUyari { get; init; }
    public int BugunkuHareket { get; init; }
    public double OrtalamaBeklemeGun { get; init; }
    public int SogutmaliSahada { get; init; }
    public List<GrafikNoktasi> DurumDagilimi { get; init; } = new();
    public List<GrafikNoktasi> BlokDoluluk { get; init; } = new();
    public List<GunlukHareket> Son7Gun { get; init; } = new();
}

public sealed record YerlesimOnerisi(string Blok, int Bay, int Sira, int Kat, double Puan, string Gerekce)
{
    public string Konum => $"{Blok}-{Bay:00}-{Sira:00}-{Kat}";
}

public sealed record YiginBilgisi(string Blok, int Bay, int Sira, int Yukseklik, bool SogutmaliVar, bool TehlikeliVar, bool UyariVar);
