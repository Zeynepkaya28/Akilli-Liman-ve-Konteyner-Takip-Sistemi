using System.ComponentModel;
using System.Drawing.Drawing2D;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    /// <summary>
    /// Ana panonun üstündeki gradyan karşılama bandı: selamlama, tarih, dalga deseni,
    /// büyük çapa silüeti ve yapay zekanın günlük öngörüsünü gösteren "AI çipi".
    /// </summary>
    [ToolboxItem(true)]
    public class KarsilamaBandi : XtraUserControl
    {
        private string _baslik = "Akıllı Liman Kontrol Merkezi";
        private string _altBaslik = "";
        private string _aiMetni = "";
        private Image _capa;

        public KarsilamaBandi()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [Category("Bant"), DefaultValue("Akıllı Liman Kontrol Merkezi")]
        public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

        [Category("Bant"), DefaultValue("")]
        public string AltBaslik { get => _altBaslik; set { _altBaslik = value; Invalidate(); } }

        [Category("Bant"), DefaultValue("")]
        public string AiMetni { get => _aiMetni; set { _aiMetni = value; Invalidate(); } }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            using (var zemin = new SolidBrush(BackColor)) g.FillRectangle(zemin, ClientRectangle);

            var r = new RectangleF(12, 8, Width - 24, Height - 14);
            if (r.Width < 100 || r.Height < 40) return;

            using var yol = Renk.Yuvarlak(r, 16);
            using (var b = new LinearGradientBrush(r, Renk.Lacivert, Color.FromArgb(0, 110, 160), LinearGradientMode.Horizontal))
            {
                var karisim = new ColorBlend
                {
                    Colors = new[] { Renk.Lacivert, Color.FromArgb(19, 68, 120), Color.FromArgb(0, 130, 150) },
                    Positions = new[] { 0f, 0.55f, 1f },
                };
                b.InterpolationColors = karisim;
                g.FillPath(b, yol);
            }

            // Dalga deseni ve çapa silüeti
            var eski = g.Clip;
            g.SetClip(yol);
            for (int i = 0; i < 3; i++)
            {
                using var dalga = new GraphicsPath();
                float y = r.Bottom - 18 - i * 14;
                dalga.AddBezier(r.X, y, r.X + r.Width * 0.3f, y - 30, r.X + r.Width * 0.6f, y + 30, r.Right, y - 10);
                dalga.AddLine(r.Right, y - 10, r.Right, r.Bottom);
                dalga.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
                dalga.CloseFigure();
                using var b = new SolidBrush(Color.FromArgb(14 + i * 6, 255, 255, 255));
                g.FillPath(b, dalga);
            }
            var capa = Capa((int)(r.Height * 1.1));
            if (capa != null)
            {
                var ia = new System.Drawing.Imaging.ImageAttributes();
                ia.SetColorMatrix(new System.Drawing.Imaging.ColorMatrix { Matrix33 = 0.10f });
                g.DrawImage(capa, new Rectangle((int)(r.Right - capa.Width * 0.85f), (int)(r.Y - r.Height * 0.05f), capa.Width, capa.Height),
                    0, 0, capa.Width, capa.Height, GraphicsUnit.Pixel, ia);
            }
            g.Clip = eski;

            float x = r.X + 24;
            using var fBaslik = new Font("Segoe UI Semibold", 17f, FontStyle.Bold);
            using var fAlt = new Font("Segoe UI", 10f);
            using var fAi = new Font("Segoe UI", 9.5f);
            using var fAiBaslik = new Font("Segoe UI Semibold", 9.5f, FontStyle.Bold);
            g.DrawString(_baslik, fBaslik, Brushes.White, x, r.Y + 14);
            using (var b = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                g.DrawString(_altBaslik, fAlt, b, x, r.Y + 50);

            // AI öngörü çipi
            if (!string.IsNullOrWhiteSpace(_aiMetni))
            {
                float cipX = Math.Max(x + 380, r.X + r.Width * 0.42f);
                float cipW = r.Right - cipX - 150;
                if (cipW > 220)
                {
                    var cip = new RectangleF(cipX, r.Y + 14, cipW, r.Height - 28);
                    using (var cy = Renk.Yuvarlak(cip, 12))
                    using (var b = new SolidBrush(Color.FromArgb(34, 255, 255, 255)))
                    using (var p = new Pen(Color.FromArgb(60, 255, 255, 255)))
                    {
                        g.FillPath(b, cy);
                        g.DrawPath(p, cy);
                    }
                    g.DrawString("✨ YAPAY ZEKA ÖNGÖRÜSÜ", fAiBaslik, Brushes.White, cip.X + 14, cip.Y + 9);
                    using var b2 = new SolidBrush(Color.FromArgb(235, 255, 255, 255));
                    g.DrawString(_aiMetni, fAi, b2, new RectangleF(cip.X + 14, cip.Y + 30, cip.Width - 28, cip.Height - 36),
                        new StringFormat { Trimming = StringTrimming.EllipsisWord });
                }
            }
        }

        private Image Capa(int boyut)
        {
            if (_capa != null || DesignMode) return _capa;
            var svg = Ui.Svg(Ui.Ikon.Capa);
            if (svg == null) return null;
            _capa = SvgBitmap.Create(svg).Render(null, boyut / Math.Max(1.0, svg.Height));
            return _capa;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            _capa?.Dispose();
            _capa = null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _capa?.Dispose();
            base.Dispose(disposing);
        }
    }
}
