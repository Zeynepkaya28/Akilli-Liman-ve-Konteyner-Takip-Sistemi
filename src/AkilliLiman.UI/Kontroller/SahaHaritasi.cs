using System.ComponentModel;
using System.Drawing.Drawing2D;
using AkilliLiman.Core.Modeller;
using AkilliLiman.Core.Varliklar;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils.Frames;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    /// <summary>
    /// Konteyner sahasının kuşbakışı ısı haritası. Her hücre bir yığını (blok/bay/sıra) temsil eder;
    /// renk yoğunluğu yığın yüksekliğini, kenar renkleri reefer / tehlikeli madde / uyarı durumunu gösterir.
    /// </summary>
    [ToolboxItem(true)]
    public class SahaHaritasi : XtraUserControl
    {
        private readonly Dictionary<(string, int, int), YiginBilgisi> _yiginlar = new();
        private readonly Dictionary<(string, int, int), RectangleF> _hucreler = new();
        private readonly ToolTip _ipucu = new() { InitialDelay = 250, ReshowDelay = 100 };
        private (string, int, int)? _secili;
        private (string, int, int)? _uzerinde;

        /// <summary>Kullanıcı bir yığına tıkladığında tetiklenir.</summary>
        public event Action<string, int, int> YiginSecildi;

        public SahaHaritasi()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            LookAndFeel.StyleChanged += (_, _) => Invalidate();
        }

        public void VeriYukle(IEnumerable<YiginBilgisi> yiginlar)
        {
            _yiginlar.Clear();
            foreach (var y in yiginlar) _yiginlar[(y.Blok, y.Bay, y.Sira)] = y;
            Invalidate();
        }

        public void Sec(string blok, int bay, int sira)
        {
            _secili = (blok, bay, sira);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _hucreler.Clear();

            bool koyu = FrameHelper.IsDarkSkin(LookAndFeel);
            var skin = CommonSkins.GetSkin(LookAndFeel);
            Color zemin = skin.GetSystemColor(SystemColors.Window);
            Color yazi = skin.GetSystemColor(SystemColors.WindowText);
            Color soluk = Color.FromArgb(koyu ? 60 : 225, koyu ? 64 : 230, koyu ? 72 : 238);
            Color dolu = Color.FromArgb(0, 120, 212);
            using var zeminFirca = new SolidBrush(zemin);
            g.FillRectangle(zeminFirca, ClientRectangle);

            const int kenar = 16, aralik = 18, baslikH = 26, aciklamaH = 30;
            int sutun = 3, satir = 2;
            var bloklar = SahaYapisi.Bloklar;
            float alanW = (Width - 2 * kenar - (sutun - 1) * aralik) / (float)sutun;
            float alanH = (Height - 2 * kenar - aciklamaH - (satir - 1) * aralik) / (float)satir;
            if (alanW < 40 || alanH < 40) return;

            using var baslikFont = new Font("Segoe UI Semibold", 10f);
            using var hucreFont = new Font("Segoe UI", 7.5f);
            using var yaziFirca = new SolidBrush(yazi);

            for (int i = 0; i < bloklar.Count; i++)
            {
                var blok = bloklar[i];
                float x0 = kenar + (i % sutun) * (alanW + aralik);
                float y0 = kenar + (i / sutun) * (alanH + aralik);

                int doluluk = _yiginlar.Values.Where(y => y.Blok == blok.Kod).Sum(y => y.Yukseklik);
                g.DrawString($"{blok.Ad}  •  %{100.0 * doluluk / blok.Kapasite:0}", baslikFont, yaziFirca, x0, y0);

                float hucre = Math.Min(alanW / blok.BaySayisi, (alanH - baslikH) / blok.SiraSayisi);
                float bosluk = Math.Max(2, hucre * 0.08f);

                for (int bay = 1; bay <= blok.BaySayisi; bay++)
                for (int sira = 1; sira <= blok.SiraSayisi; sira++)
                {
                    var r = new RectangleF(x0 + (bay - 1) * hucre, y0 + baslikH + (sira - 1) * hucre,
                                           hucre - bosluk, hucre - bosluk);
                    var anahtar = (blok.Kod, bay, sira);
                    _hucreler[anahtar] = r;
                    _yiginlar.TryGetValue(anahtar, out var y);
                    int h = y?.Yukseklik ?? 0;

                    // Yükseklik arttıkça renk koyulaşır (0 = boş)
                    Color renk = h == 0 ? soluk : Karistir(soluk, dolu, 0.3 + 0.7 * h / blok.AzamiKat);
                    using (var yol = Yuvarlak(r, Math.Max(2, hucre * 0.15f)))
                    using (var f = new SolidBrush(renk))
                    {
                        g.FillPath(f, yol);

                        Color? cerceve = y?.UyariVar == true ? Color.FromArgb(232, 17, 35)
                                       : y?.TehlikeliVar == true ? Color.FromArgb(255, 140, 0)
                                       : y?.SogutmaliVar == true ? Color.FromArgb(0, 183, 195)
                                       : null;
                        if (cerceve != null)
                            using (var p = new Pen(cerceve.Value, Math.Max(1.5f, hucre * 0.07f))) g.DrawPath(p, yol);

                        if (_secili == anahtar || _uzerinde == anahtar)
                            using (var p = new Pen(yazi, 2f) { DashStyle = _secili == anahtar ? DashStyle.Solid : DashStyle.Dot })
                                g.DrawPath(p, yol);
                    }

                    if (h > 0 && hucre >= 18)
                    {
                        using var b = new SolidBrush(h * 2 > blok.AzamiKat ? Color.White : yazi);
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString(h.ToString(), hucreFont, b, r, sf);
                    }
                }
            }

            // Açıklama (lejant)
            float ly = Height - kenar - 16, lx = kenar;
            void Lejant(Color c, string metin, bool cerceve)
            {
                var r = new RectangleF(lx, ly, 14, 14);
                using var yol = Yuvarlak(r, 3);
                if (cerceve) { using var p = new Pen(c, 2); g.DrawPath(p, yol); }
                else { using var f = new SolidBrush(c); g.FillPath(f, yol); }
                g.DrawString(metin, hucreFont, yaziFirca, lx + 18, ly);
                lx += 22 + g.MeasureString(metin, hucreFont).Width + 14;
            }
            Lejant(soluk, "Boş", false);
            Lejant(Karistir(soluk, dolu, 0.55), "Kısmen dolu", false);
            Lejant(dolu, "Tam dolu", false);
            Lejant(Color.FromArgb(0, 183, 195), "Soğutmalı", true);
            Lejant(Color.FromArgb(255, 140, 0), "Tehlikeli madde", true);
            Lejant(Color.FromArgb(232, 17, 35), "Açık uyarı", true);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            var bulunan = Bul(e.Location);
            if (bulunan == _uzerinde) return;
            _uzerinde = bulunan;
            Cursor = bulunan != null ? Cursors.Hand : Cursors.Default;
            if (bulunan is { } k)
            {
                _yiginlar.TryGetValue(k, out var y);
                var blok = SahaYapisi.Blok(k.Item1)!;
                _ipucu.SetToolTip(this, $"{k.Item1} bloğu  Bay {k.Item2:00}  Sıra {k.Item3:00}\n" +
                                        $"Yükseklik: {y?.Yukseklik ?? 0}/{blok.AzamiKat}" +
                                        (y?.SogutmaliVar == true ? "\n• Soğutmalı konteyner var" : "") +
                                        (y?.TehlikeliVar == true ? "\n• Tehlikeli madde var" : "") +
                                        (y?.UyariVar == true ? "\n• Açık uyarı var" : ""));
            }
            else _ipucu.SetToolTip(this, null);
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _uzerinde = null;
            Invalidate();
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (Bul(e.Location) is not { } k) return;
            _secili = k;
            Invalidate();
            YiginSecildi?.Invoke(k.Item1, k.Item2, k.Item3);
        }

        private (string, int, int)? Bul(Point p)
        {
            foreach (var (anahtar, r) in _hucreler)
                if (r.Contains(p)) return anahtar;
            return null;
        }

        private static Color Karistir(Color a, Color b, double t)
        {
            t = Math.Clamp(t, 0, 1);
            return Color.FromArgb((int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
        }

        private static GraphicsPath Yuvarlak(RectangleF r, float yaricap)
        {
            var yol = new GraphicsPath();
            float d = yaricap * 2;
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();
            return yol;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ipucu.Dispose();
            base.Dispose(disposing);
        }
    }
}
