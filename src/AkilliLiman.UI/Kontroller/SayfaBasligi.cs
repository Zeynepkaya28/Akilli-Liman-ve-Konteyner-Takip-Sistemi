using System.ComponentModel;
using System.Drawing.Drawing2D;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Skins;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    /// <summary>Her ekranın üstündeki başlık: renkli ikon kutusu, başlık, açıklama ve "Grup › Sayfa" yolu.</summary>
    [ToolboxItem(true)]
    public class SayfaBasligi : XtraUserControl
    {
        private string _baslik = "Sayfa", _altBaslik = "", _grup = "", _ikonYolu = "";
        private Color _vurgu = Renk.Mavi;
        private Image _ikon;

        public SayfaBasligi()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            LookAndFeel.StyleChanged += (_, _) => Invalidate();
        }

        [Category("Başlık"), DefaultValue("Sayfa")] public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }
        [Category("Başlık"), DefaultValue("")] public string AltBaslik { get => _altBaslik; set { _altBaslik = value; Invalidate(); } }
        [Category("Başlık"), DefaultValue("")] public string Grup { get => _grup; set { _grup = value; Invalidate(); } }
        [Category("Başlık")] public Color Vurgu { get => _vurgu; set { _vurgu = value; Invalidate(); } }

        [Category("Başlık"), DefaultValue("")]
        public string IkonYolu
        {
            get => _ikonYolu;
            set { _ikonYolu = value ?? ""; _ikon?.Dispose(); _ikon = null; Invalidate(); }
        }

        private bool ShouldSerializeVurgu() => _vurgu != Renk.Mavi;
        private void ResetVurgu() => Vurgu = Renk.Mavi;

        /// <summary>Tüm başlık bilgilerini tek seferde değiştirir.</summary>
        public void Ayarla(string baslik, string altBaslik, string grup, string ikonYolu, Color vurgu)
        {
            _baslik = baslik; _altBaslik = altBaslik; _grup = grup; _vurgu = vurgu;
            IkonYolu = ikonYolu;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var skin = CommonSkins.GetSkin(LookAndFeel);
            Color zemin = skin.GetSystemColor(SystemColors.Control);
            Color yazi = skin.GetSystemColor(SystemColors.WindowText);
            Color soluk = Renk.Karistir(zemin, yazi, 0.55);
            using (var b = new SolidBrush(zemin)) g.FillRectangle(b, ClientRectangle);

            // İkon kutusu
            int kutu = Math.Min(44, Height - 20);
            var r = new Rectangle(18, (Height - kutu) / 2, kutu, kutu);
            using (var yol = Renk.Yuvarlak(r, 11))
            using (var b = new LinearGradientBrush(r, Color.FromArgb(Renk.KoyuTema ? 90 : 45, _vurgu), Color.FromArgb(Renk.KoyuTema ? 40 : 15, _vurgu), 45f))
                g.FillPath(b, yol);
            if (_ikon == null && !string.IsNullOrEmpty(_ikonYolu) && !DesignMode && Ui.Svg(_ikonYolu) is { } svg)
                _ikon = SvgBitmap.Create(svg).Render(null, kutu * 0.58 / Math.Max(1.0, svg.Width));
            if (_ikon != null)
                g.DrawImage(_ikon, r.X + (r.Width - _ikon.Width) / 2, r.Y + (r.Height - _ikon.Height) / 2, _ikon.Width, _ikon.Height);

            int x = r.Right + 14;
            using var fBaslik = new Font("Segoe UI Semibold", 15f, FontStyle.Bold);
            using var fAlt = new Font("Segoe UI", 9.5f);
            TextRenderer.DrawText(g, _baslik, fBaslik, new Point(x, r.Y - 9), yazi);
            TextRenderer.DrawText(g, _altBaslik, fAlt, new Rectangle(x, r.Y + 26, Width - x - 260, 20), soluk,
                TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine);

            if (!string.IsNullOrEmpty(_grup))
            {
                var yolMetni = $"{_grup}  ›  {_baslik}";
                var boyut = TextRenderer.MeasureText(yolMetni, fAlt);
                var cip = new Rectangle(Width - boyut.Width - 40, (Height - 26) / 2, boyut.Width + 22, 26);
                using (var yol = Renk.Yuvarlak(cip, 13))
                using (var b = new SolidBrush(Color.FromArgb(Renk.KoyuTema ? 45 : 18, yazi)))
                    g.FillPath(b, yol);
                TextRenderer.DrawText(g, yolMetni, fAlt, cip, soluk, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            using (var p = new Pen(Renk.Karistir(zemin, yazi, 0.1))) g.DrawLine(p, 16, Height - 1, Width - 16, Height - 1);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ikon?.Dispose();
            base.Dispose(disposing);
        }
    }
}
