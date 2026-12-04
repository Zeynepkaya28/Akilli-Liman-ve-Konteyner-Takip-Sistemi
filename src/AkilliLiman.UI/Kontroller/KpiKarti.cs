using System.ComponentModel;
using System.Drawing.Drawing2D;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Skins;
using DevExpress.Utils.Frames;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    /// <summary>
    /// Modern gösterge kartı: yuvarlak köşe, hafif gölge, renkli ikon dairesi, büyük değer ve alt bilgi.
    /// Tamamen kendisi çizilir; temaya (açık / koyu) uyum sağlar. Özellikleri VS Designer'dan düzenlenebilir.
    /// </summary>
    [ToolboxItem(true), DefaultEvent("Click")]
    public partial class KpiKarti : XtraUserControl
    {
        private string _baslik = "Başlık", _deger = "0", _altBilgi = "", _ikonYolu = "";
        private Color _vurgu = Color.DodgerBlue;
        private bool _altUyari, _uzerinde;
        private Image _ikon;

        public KpiKarti()
        {
            InitializeComponent();
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            Cursor = Cursors.Hand;
            LookAndFeel.StyleChanged += (_, _) => Invalidate();
        }

        [Category("Kart"), DefaultValue("Başlık")]
        public string Baslik { get => _baslik; set { _baslik = value; Invalidate(); } }

        [Category("Kart"), DefaultValue("0")]
        public string Deger { get => _deger; set { _deger = value; Invalidate(); } }

        [Category("Kart"), DefaultValue("")]
        public string AltBilgi { get => _altBilgi; set { _altBilgi = value; Invalidate(); } }

        [Category("Kart")]
        public Color VurguRengi { get => _vurgu; set { _vurgu = value; Invalidate(); } }

        /// <summary>DevExpress SVG kütüphanesindeki ikon yolu, ör. "svgimages/icon builder/travel_ship.svg".</summary>
        [Category("Kart"), DefaultValue("")]
        public string IkonYolu
        {
            get => _ikonYolu;
            set
            {
                _ikonYolu = value ?? "";
                _ikon?.Dispose();
                _ikon = null;
                Invalidate();
            }
        }

        public void AltBilgiVurgula(bool vurgula) { _altUyari = vurgula; Invalidate(); }

        private bool ShouldSerializeVurguRengi() => _vurgu != Color.DodgerBlue;
        private void ResetVurguRengi() => VurguRengi = Color.DodgerBlue;

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _uzerinde = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _uzerinde = false; Invalidate(); }

        private Image Ikon(int boyut)
        {
            if (_ikon != null || string.IsNullOrEmpty(_ikonYolu) || DesignMode) return _ikon;
            var svg = Ui.Svg(_ikonYolu);
            if (svg == null) return null;
            double olcek = boyut / Math.Max(1.0, svg.Width);
            _ikon = SvgBitmap.Create(svg).Render(null, olcek);
            return _ikon;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var skin = CommonSkins.GetSkin(LookAndFeel);
            bool koyu = FrameHelper.IsDarkSkin(LookAndFeel);
            Color zemin = skin.GetSystemColor(SystemColors.Control);
            Color kart = skin.GetSystemColor(SystemColors.Window);
            Color yazi = skin.GetSystemColor(SystemColors.WindowText);
            Color soluk = Renk.Karistir(kart, yazi, 0.55);

            using (var b = new SolidBrush(zemin)) g.FillRectangle(b, ClientRectangle);

            var r = new RectangleF(6, 5, Width - 12, Height - 12);
            if (r.Width < 40 || r.Height < 30) return;

            // Gölge
            for (int i = 3; i >= 1; i--)
                using (var yol = Renk.Yuvarlak(new RectangleF(r.X, r.Y + i, r.Width, r.Height), 12))
                using (var b = new SolidBrush(Color.FromArgb(koyu ? 28 : 10, 0, 0, 0)))
                    g.FillPath(b, yol);

            using (var yol = Renk.Yuvarlak(r, 12))
            {
                using (var b = new SolidBrush(kart)) g.FillPath(b, yol);
                using var p = new Pen(_uzerinde ? _vurgu : Renk.Karistir(kart, yazi, 0.1), _uzerinde ? 1.6f : 1f);
                g.DrawPath(p, yol);
            }

            // İkon dairesi (sağ üst)
            float d = Math.Min(44, r.Height * 0.45f);
            var daire = new RectangleF(r.Right - d - 14, r.Y + 14, d, d);
            using (var b = new SolidBrush(Color.FromArgb(koyu ? 70 : 38, _vurgu))) g.FillEllipse(b, daire);
            var ikon = Ikon((int)(d * 0.55f));
            if (ikon != null)
                g.DrawImage(ikon, daire.X + (d - ikon.Width) / 2, daire.Y + (d - ikon.Height) / 2, ikon.Width, ikon.Height);

            float x = r.X + 18, genislik = daire.X - x - 6;
            using var fBaslik = new Font("Segoe UI", 9.5f);
            using var fDeger = new Font("Segoe UI Semibold", Math.Max(14f, Math.Min(24f, r.Height * 0.22f)), FontStyle.Bold);
            using var fAlt = new Font("Segoe UI", 8.5f);
            var tek = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };

            using (var b = new SolidBrush(soluk))
                g.DrawString(_baslik, fBaslik, b, new RectangleF(x, r.Y + 14, genislik, 20), tek);
            float degerY = r.Y + 34;
            using (var b = new SolidBrush(yazi))
                g.DrawString(_deger, fDeger, b, new RectangleF(x, degerY, r.Right - x - 14, fDeger.Height + 4), tek);

            // Vurgu çizgisi
            float cizgiY = degerY + fDeger.Height + 4;
            using (var b = new LinearGradientBrush(new PointF(x, 0), new PointF(x + 48, 0), _vurgu, Color.FromArgb(0, _vurgu)))
            using (var yol = Renk.Yuvarlak(new RectangleF(x, cizgiY, 48, 3), 1.5f))
                g.FillPath(b, yol);

            using (var b = new SolidBrush(_altUyari ? Renk.Kirmizi : soluk))
                g.DrawString(_altBilgi, fAlt, b, new RectangleF(x, cizgiY + 7, r.Right - x - 14, 18), tek);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _ikon?.Dispose();
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }
    }
}
