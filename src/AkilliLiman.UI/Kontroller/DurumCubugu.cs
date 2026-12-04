using System.ComponentModel;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Skins;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    /// <summary>Ana pencerenin altındaki durum çubuğu: renkli durum noktalarıyla bilgi öğeleri ve sağda ek metin.</summary>
    [ToolboxItem(true)]
    public class DurumCubugu : XtraUserControl
    {
        private readonly Dictionary<string, (Color Renk, string Metin)> _ogeler = new();
        private string _sagMetin = "";

        public DurumCubugu()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
        }

        [Category("Durum"), DefaultValue("")]
        public string SagMetin { get => _sagMetin; set { _sagMetin = value; Invalidate(); } }

        /// <summary>Anahtar ile bir öğe ekler ya da günceller (ör. "db", "ai", "tarama").</summary>
        public void Ayarla(string anahtar, Color renk, string metin)
        {
            _ogeler[anahtar] = (renk, metin);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var skin = CommonSkins.GetSkin(LookAndFeel);
            Color zemin = skin.GetSystemColor(SystemColors.Control);
            Color yazi = skin.GetSystemColor(SystemColors.WindowText);
            Color soluk = Renk.Karistir(zemin, yazi, 0.6);
            using (var b = new SolidBrush(Renk.Karistir(zemin, yazi, 0.04))) g.FillRectangle(b, ClientRectangle);
            using (var p = new Pen(Renk.Karistir(zemin, yazi, 0.1))) g.DrawLine(p, 0, 0, Width, 0);

            using var f = new Font("Segoe UI", 8.75f);
            int x = 14, orta = Height / 2;
            foreach (var (renk, metin) in _ogeler.Values)
            {
                using (var b = new SolidBrush(renk)) g.FillEllipse(b, x, orta - 4, 8, 8);
                x += 14;
                TextRenderer.DrawText(g, metin, f, new Point(x, orta - 8), soluk);
                x += TextRenderer.MeasureText(metin, f).Width + 22;
            }
            if (!string.IsNullOrEmpty(_sagMetin))
            {
                var w = TextRenderer.MeasureText(_sagMetin, f).Width;
                TextRenderer.DrawText(g, _sagMetin, f, new Point(Width - w - 14, orta - 8), soluk);
            }
        }
    }
}
