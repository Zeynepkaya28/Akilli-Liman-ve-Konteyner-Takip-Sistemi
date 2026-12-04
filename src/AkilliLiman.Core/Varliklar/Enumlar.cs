using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace AkilliLiman.Core.Varliklar;

public enum KonteynerTipi
{
    [Display(Name = "20' DC (Kuru Yük)")] DC20 = 1,
    [Display(Name = "40' DC (Kuru Yük)")] DC40 = 2,
    [Display(Name = "40' HC (Yüksek)")] HC40 = 3,
    [Display(Name = "20' RF (Soğutmalı)")] RF20 = 4,
    [Display(Name = "40' RF (Soğutmalı)")] RF40 = 5,
    [Display(Name = "20' OT (Üstü Açık)")] OT20 = 6,
    [Display(Name = "40' FR (Flat Rack)")] FR40 = 7,
    [Display(Name = "20' TK (Tank)")] TK20 = 8
}

public enum YukDurumu
{
    [Display(Name = "Dolu")] Dolu = 1,
    [Display(Name = "Boş")] Bos = 2
}

public enum TasimaYonu
{
    [Display(Name = "İthalat")] Ithalat = 1,
    [Display(Name = "İhracat")] Ihracat = 2,
    [Display(Name = "Aktarma")] Aktarma = 3
}

public enum KonteynerDurumu
{
    [Display(Name = "Beklenen (Gemide)")] Beklenen = 1,
    [Display(Name = "Sahada")] Sahada = 2,
    [Display(Name = "Gümrükte")] Gumrukte = 3,
    [Display(Name = "Gemiye Yüklendi")] Yuklendi = 4,
    [Display(Name = "Teslim Edildi")] TeslimEdildi = 5
}

public enum ZiyaretDurumu
{
    [Display(Name = "Planlandı")] Planlandi = 1,
    [Display(Name = "Rıhtımda")] Rihtimda = 2,
    [Display(Name = "Ayrıldı")] Ayrildi = 3,
    [Display(Name = "İptal")] Iptal = 4
}

public enum HareketTipi
{
    [Display(Name = "Gemiden Tahliye")] GemidenTahliye = 1,
    [Display(Name = "Gemiye Yükleme")] GemiyeYukleme = 2,
    [Display(Name = "Saha İçi Taşıma")] SahaIciTasima = 3,
    [Display(Name = "Kapı Giriş")] KapiGiris = 4,
    [Display(Name = "Kapı Çıkış")] KapiCikis = 5,
    [Display(Name = "Gümrük Kontrolü")] GumrukKontrol = 6,
    [Display(Name = "Gümrük Onayı")] GumrukOnay = 7
}

public enum UyariSeviyesi
{
    [Display(Name = "Bilgi")] Bilgi = 1,
    [Display(Name = "Uyarı")] Uyari = 2,
    [Display(Name = "Kritik")] Kritik = 3
}

public static class EnumUzantilari
{
    /// <summary>Enum değerinin [Display(Name)] metnini döndürür.</summary>
    public static string Aciklama(this Enum deger)
    {
        var alan = deger.GetType().GetField(deger.ToString());
        return alan?.GetCustomAttribute<DisplayAttribute>()?.Name ?? deger.ToString();
    }

    public static bool SogutmaliMi(this KonteynerTipi tip) => tip is KonteynerTipi.RF20 or KonteynerTipi.RF40;

    public static bool KirkAyakMi(this KonteynerTipi tip) =>
        tip is KonteynerTipi.DC40 or KonteynerTipi.HC40 or KonteynerTipi.RF40 or KonteynerTipi.FR40;

    /// <summary>ISO 668'e göre azami brüt ağırlık (kg).</summary>
    public static int AzamiBrutKg(this KonteynerTipi tip) => tip.KirkAyakMi() ? 32500 : 30480;

    /// <summary>TEU karşılığı.</summary>
    public static int Teu(this KonteynerTipi tip) => tip.KirkAyakMi() ? 2 : 1;
}
