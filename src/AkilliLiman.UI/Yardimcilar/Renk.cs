using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Frames;

namespace AkilliLiman.UI.Yardimcilar
{
    /// <summary>Uygulamanın renk paleti ve çizim yardımcıları.</summary>
    internal static class Renk
    {
        public static readonly Color Mavi = Color.FromArgb(0, 120, 212);
        public static readonly Color Lacivert = Color.FromArgb(11, 37, 69);
        public static readonly Color Turkuaz = Color.FromArgb(0, 168, 168);
        public static readonly Color Yesil = Color.FromArgb(16, 137, 62);
        public static readonly Color Turuncu = Color.FromArgb(218, 112, 14);
        public static readonly Color Kirmizi = Color.FromArgb(209, 52, 56);
        public static readonly Color Mor = Color.FromArgb(135, 100, 184);
        public static readonly Color Gri = Color.FromArgb(128, 128, 128);

        /// <summary>Grafiklerde kullanılan uyumlu renk sırası.</summary>
        public static readonly Color[] Grafik = { Mavi, Turkuaz, Turuncu, Mor, Yesil, Kirmizi, Color.FromArgb(0, 99, 177), Color.FromArgb(142, 140, 216) };

        public static bool KoyuTema => FrameHelper.IsDarkSkin(UserLookAndFeel.Default);

        /// <summary>Durum / seviye metnine göre rozet rengi.</summary>
        public static Color Rozet(string metin) => metin switch
        {
            "Kritik" => Kirmizi,
            "Uyarı" => Turuncu,
            "Bilgi" => Mavi,
            "Sahada" => Mavi,
            "Gümrükte" => Turuncu,
            "Beklenen (Gemide)" => Mor,
            "Gemiye Yüklendi" or "Teslim Edildi" or "Ayrıldı" or "İptal" => Gri,
            "Rıhtımda" => Yesil,
            "Planlandı" => Mavi,
            _ => Color.Empty,
        };

        public static Color Karistir(Color a, Color b, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        public static Color Acik(Color c, double t) => Karistir(c, Color.White, t);

        public static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
        {
            var yol = new GraphicsPath();
            float d = Math.Max(1, Math.Min(yaricap * 2, Math.Min(r.Width, r.Height)));
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }
    }
}
