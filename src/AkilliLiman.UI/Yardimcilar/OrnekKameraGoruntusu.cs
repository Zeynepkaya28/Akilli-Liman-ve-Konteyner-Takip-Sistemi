using System.Drawing.Drawing2D;

namespace AkilliLiman.UI.Yardimcilar
{
    /// <summary>
    /// Akıllı Kapı modülünü gerçek fotoğraf olmadan denemek için, kapı kamerasından alınmış gibi görünen
    /// sentetik bir konteyner kapı görüntüsü çizer (numara, ISO kodu, kilit kolları; istenirse pas / göçük / delik).
    /// </summary>
    internal static class OrnekKameraGoruntusu
    {
        public static Bitmap Olustur(string konteynerNo, string isoKodu, bool hasarli, Random rnd)
        {
            const int W = 1280, H = 800;
            var bmp = new Bitmap(W, H);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            // Gökyüzü ve zemin
            using (var b = new LinearGradientBrush(new Rectangle(0, 0, W, H), Color.FromArgb(170, 195, 220), Color.FromArgb(228, 232, 236), 90f))
                g.FillRectangle(b, 0, 0, W, H);
            using (var b = new SolidBrush(Color.FromArgb(88, 90, 96))) g.FillRectangle(b, 0, 640, W, 160);
            using (var p = new Pen(Color.FromArgb(220, 190, 40), 8) { DashPattern = new[] { 6f, 4f } }) g.DrawLine(p, 0, 740, W, 740);

            // Konteyner kapı yüzü
            Color[] renkler = { Color.FromArgb(168, 42, 38), Color.FromArgb(28, 78, 140), Color.FromArgb(36, 104, 62), Color.FromArgb(196, 116, 30), Color.FromArgb(110, 110, 118) };
            var govde = renkler[rnd.Next(renkler.Length)];
            var k = new Rectangle(250, 70, 780, 600);
            using (var b = new SolidBrush(govde)) g.FillRectangle(b, k);
            // Oluklar (kapı panelleri)
            for (int x = k.X + 20; x < k.Right - 20; x += 26)
                using (var p = new Pen(Color.FromArgb(40, 0, 0, 0), 6)) g.DrawLine(p, x, k.Y + 40, x, k.Bottom - 40);
            // Çerçeve ve köşe dökümleri
            using (var p = new Pen(Karart(govde, 0.35), 18)) g.DrawRectangle(p, k);
            using (var p = new Pen(Karart(govde, 0.45), 5)) g.DrawLine(p, k.X + k.Width / 2, k.Y + 10, k.X + k.Width / 2, k.Bottom - 10);
            foreach (var (cx, cy) in new[] { (k.X, k.Y), (k.Right, k.Y), (k.X, k.Bottom), (k.Right, k.Bottom) })
                using (var b = new SolidBrush(Color.FromArgb(55, 55, 58))) g.FillRectangle(b, cx - 22, cy - 18, 44, 36);

            // Kilit kolları
            foreach (int x in new[] { k.X + 120, k.X + 290, k.X + 490, k.X + 660 })
            {
                using (var p = new Pen(Color.FromArgb(185, 185, 190), 9)) g.DrawLine(p, x, k.Y + 25, x, k.Bottom - 25);
                using (var b = new SolidBrush(Color.FromArgb(150, 150, 155))) g.FillRectangle(b, x - 14, k.Y + 360, 28, 70);
            }

            // Numara (sağ üst), kontrol basamağı kutu içinde
            string sahip = konteynerNo[..4], seri = konteynerNo[4..10], kontrol = konteynerNo[10..];
            using var fNo = new Font("Arial", 46, FontStyle.Bold);
            using var fIso = new Font("Arial", 38, FontStyle.Bold);
            using var fKucuk = new Font("Arial", 15, FontStyle.Bold);
            float nx = k.Right - 590, ny = k.Y + 50;
            Golgeli(g, $"{sahip} {seri}", fNo, nx, ny);
            var kontrolX = nx + g.MeasureString($"{sahip} {seri} ", fNo).Width - 6;
            Golgeli(g, kontrol, fNo, kontrolX, ny);
            using (var p = new Pen(Color.White, 4)) g.DrawRectangle(p, kontrolX + 4, ny + 6, g.MeasureString(kontrol, fNo).Width - 8, 60);
            Golgeli(g, isoKodu, fIso, nx + 250, ny + 82);
            Golgeli(g, "MAX GROSS  32.500 KG\nTARE         3.800 KG", fKucuk, k.X + 520, k.Bottom - 120);

            // Mühür
            using (var b = new SolidBrush(Color.FromArgb(230, 200, 30))) g.FillEllipse(b, k.X + 478, k.Y + 395, 22, 22);

            if (hasarli)
            {
                // Pas / korozyon lekeleri
                for (int i = 0; i < 16; i++)
                {
                    int px = k.X + 40 + rnd.Next(280), py = k.Bottom - 240 + rnd.Next(190), w = 50 + rnd.Next(90), h = 30 + rnd.Next(60);
                    using var b = new SolidBrush(Color.FromArgb(190 + rnd.Next(60), 139 + rnd.Next(30), 69 + rnd.Next(20), 19));
                    g.FillEllipse(b, px, py, w, h);
                }
                // Pas akıntısı izleri
                for (int i = 0; i < 6; i++)
                {
                    int px = k.X + 60 + rnd.Next(260);
                    using var p = new Pen(Color.FromArgb(200, 150, 75, 20), 5);
                    g.DrawLine(p, px, k.Bottom - 250, px + rnd.Next(-8, 8), k.Bottom - 120);
                }
                // Göçük
                var gocuk = new Rectangle(k.X + 520, k.Y + 220, 210, 150);
                using (var yol = new GraphicsPath())
                {
                    yol.AddEllipse(gocuk);
                    using var b = new PathGradientBrush(yol) { CenterColor = Color.FromArgb(200, 0, 0, 0), SurroundColors = new[] { Color.FromArgb(0, 0, 0, 0) } };
                    g.FillPath(b, yol);
                }
                using (var p = new Pen(Color.FromArgb(150, 255, 255, 255), 2)) g.DrawArc(p, gocuk, 200, 100);
                // Delik
                g.FillPolygon(Brushes.Black, new[] { new Point(k.X + 190, k.Y + 160), new Point(k.X + 245, k.Y + 145), new Point(k.X + 268, k.Y + 195), new Point(k.X + 228, k.Y + 228), new Point(k.X + 182, k.Y + 205) });
                using (var p = new Pen(Color.FromArgb(160, 160, 165), 3))
                    g.DrawPolygon(p, new[] { new Point(k.X + 190, k.Y + 160), new Point(k.X + 245, k.Y + 145), new Point(k.X + 268, k.Y + 195), new Point(k.X + 228, k.Y + 228), new Point(k.X + 182, k.Y + 205) });
            }

            // Kamera katmanı ve hafif gürültü
            using (var b = new SolidBrush(Color.FromArgb(150, 0, 0, 0))) g.FillRectangle(b, 0, 0, 430, 34);
            using (var f = new Font("Consolas", 13, FontStyle.Bold))
                g.DrawString($"KAPI-2 / KAMERA-01   {DateTime.Now:yyyy-MM-dd HH:mm:ss}", f, Brushes.White, 8, 7);
            for (int i = 0; i < 2500; i++)
            {
                int x = rnd.Next(W), y = rnd.Next(H), a = rnd.Next(10, 35);
                using var b = new SolidBrush(Color.FromArgb(a, rnd.Next(2) == 0 ? Color.Black : Color.White));
                g.FillRectangle(b, x, y, 2, 2);
            }
            return bmp;
        }

        private static void Golgeli(Graphics g, string metin, Font f, float x, float y)
        {
            using (var b = new SolidBrush(Color.FromArgb(110, 0, 0, 0))) g.DrawString(metin, f, b, x + 3, y + 3);
            g.DrawString(metin, f, Brushes.White, x, y);
        }

        private static Color Karart(Color c, double t) => Renk.Karistir(c, Color.Black, t);
    }
}
