using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AkilliLiman.Core.Varliklar;

public class Musteri
{
    [Display(AutoGenerateField = false)] public int Id { get; set; }
    [Display(Name = "Ünvan"), Required, MaxLength(150)] public string Unvan { get; set; } = "";
    [Display(Name = "Vergi No"), MaxLength(20)] public string? VergiNo { get; set; }
    [Display(Name = "Telefon"), MaxLength(30)] public string? Telefon { get; set; }
    [Display(Name = "E-posta"), MaxLength(120)] public string? Eposta { get; set; }

    [Display(AutoGenerateField = false)] public List<Konteyner> Konteynerler { get; set; } = new();
}

public class Gemi
{
    [Display(AutoGenerateField = false)] public int Id { get; set; }
    [Display(Name = "Gemi Adı"), Required, MaxLength(100)] public string Ad { get; set; } = "";
    [Display(Name = "IMO No"), MaxLength(10)] public string? ImoNo { get; set; }
    [Display(Name = "Bayrak"), MaxLength(50)] public string? Bayrak { get; set; }
    [Display(Name = "Hat / Operatör"), MaxLength(100)] public string? Operator { get; set; }
    [Display(Name = "Boy (m)")] public double UzunlukM { get; set; }
    [Display(Name = "Kapasite (TEU)")] public int KapasiteTeu { get; set; }

    [Display(AutoGenerateField = false)] public List<GemiZiyareti> Ziyaretler { get; set; } = new();
}

public class Rihtim
{
    [Display(AutoGenerateField = false)] public int Id { get; set; }
    [Display(Name = "Kod"), Required, MaxLength(10)] public string Kod { get; set; } = "";
    [Display(Name = "Rıhtım Adı"), Required, MaxLength(100)] public string Ad { get; set; } = "";
    [Display(Name = "Boy (m)")] public double UzunlukM { get; set; }
    [Display(Name = "Derinlik (m)")] public double DerinlikM { get; set; }
    [Display(Name = "Vinç Sayısı")] public int VincSayisi { get; set; }
    [Display(Name = "Aktif")] public bool AktifMi { get; set; } = true;

    [Display(AutoGenerateField = false)] public List<GemiZiyareti> Ziyaretler { get; set; } = new();
}

public class GemiZiyareti
{
    public int Id { get; set; }
    public int GemiId { get; set; }
    public Gemi Gemi { get; set; } = null!;
    public int? RihtimId { get; set; }
    public Rihtim? Rihtim { get; set; }

    [MaxLength(30)] public string SeferNo { get; set; } = "";
    public DateTime Eta { get; set; }
    public DateTime Etd { get; set; }
    public DateTime? Ata { get; set; }
    public DateTime? Atd { get; set; }
    public ZiyaretDurumu Durum { get; set; } = ZiyaretDurumu.Planlandi;
    public int PlanlananTahliye { get; set; }
    public int PlanlananYukleme { get; set; }
    [MaxLength(500)] public string? Notlar { get; set; }

    [InverseProperty(nameof(Konteyner.GelisZiyareti))]
    public List<Konteyner> GelenKonteynerler { get; set; } = new();

    [InverseProperty(nameof(Konteyner.GidisZiyareti))]
    public List<Konteyner> GidenKonteynerler { get; set; } = new();
}

public class Konteyner
{
    public int Id { get; set; }
    [Required, MaxLength(11)] public string KonteynerNo { get; set; } = "";
    public KonteynerTipi Tip { get; set; }
    public YukDurumu YukDurumu { get; set; }
    public TasimaYonu Yon { get; set; }
    public KonteynerDurumu Durum { get; set; } = KonteynerDurumu.Beklenen;
    public int BrutAgirlikKg { get; set; }

    public int? MusteriId { get; set; }
    public Musteri? Musteri { get; set; }

    /// <summary>IMDG tehlikeli madde sınıfı (1-9). Boş ise tehlikesiz.</summary>
    [MaxLength(5)] public string? ImdgSinifi { get; set; }
    public double? AyarSicaklik { get; set; }
    public double? OlculenSicaklik { get; set; }
    public DateTime? SonOlcumZamani { get; set; }
    [MaxLength(30)] public string? MuhurNo { get; set; }

    // Saha konumu (blok / bay / sıra / kat)
    [MaxLength(2)] public string? Blok { get; set; }
    public int? Bay { get; set; }
    public int? Sira { get; set; }
    public int? Kat { get; set; }

    public DateTime? SahaGirisTarihi { get; set; }
    public DateTime? SahaCikisTarihi { get; set; }

    public int? GelisZiyaretiId { get; set; }
    public GemiZiyareti? GelisZiyareti { get; set; }
    public int? GidisZiyaretiId { get; set; }
    public GemiZiyareti? GidisZiyareti { get; set; }

    [MaxLength(500)] public string? Aciklama { get; set; }

    public List<Hareket> Hareketler { get; set; } = new();

    [NotMapped] public bool TehlikeliMi => !string.IsNullOrWhiteSpace(ImdgSinifi);
    [NotMapped] public bool SahadaMi => Blok != null && Bay != null && Sira != null && Kat != null;
    [NotMapped] public string Konum => SahadaMi ? $"{Blok}-{Bay:00}-{Sira:00}-{Kat}" : "-";
}

public class Hareket
{
    public int Id { get; set; }
    public int KonteynerId { get; set; }
    public Konteyner Konteyner { get; set; } = null!;
    public HareketTipi Tip { get; set; }
    public DateTime Tarih { get; set; }
    [MaxLength(50)] public string? Konumdan { get; set; }
    [MaxLength(50)] public string? Konuma { get; set; }
    [MaxLength(50)] public string? Ekipman { get; set; }
    [MaxLength(50)] public string? Operator { get; set; }
    [MaxLength(300)] public string? Aciklama { get; set; }
}

public class Uyari
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; }
    public UyariSeviyesi Seviye { get; set; }
    [MaxLength(50)] public string Kategori { get; set; } = "";
    [MaxLength(200)] public string Baslik { get; set; } = "";
    [MaxLength(1000)] public string? Detay { get; set; }
    public int? KonteynerId { get; set; }
    public Konteyner? Konteyner { get; set; }
    public int? GemiZiyaretiId { get; set; }
    public GemiZiyareti? GemiZiyareti { get; set; }
    public bool CozulduMu { get; set; }
    public DateTime? CozulmeTarihi { get; set; }
    [MaxLength(30)] public string Kaynak { get; set; } = "Kural Motoru";
    /// <summary>Aynı uyarının tekrar üretilmesini önleyen anahtar.</summary>
    [MaxLength(100)] public string Anahtar { get; set; } = "";
}
