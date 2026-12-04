using System.ComponentModel;
using System.Drawing.Drawing2D;
using AkilliLiman.UI.Yardimcilar;
using DevExpress.Skins;
using DevExpress.XtraEditors;

namespace AkilliLiman.UI.Kontroller
{
    public enum MesajTuru { Kullanici, Asistan, Arac, Bilgi, Hata }

    /// <summary>
    /// Mesajlaşma uygulaması görünümünde sohbet paneli: kullanıcı mesajları sağda mavi balonda,
    /// asistan yanıtları solda avatarla, ajan araç çağrıları küçük etiketler hâlinde, "yazıyor..." animasyonu.
    /// Sağ tıkla mesaj ya da tüm sohbet kopyalanabilir.
    /// </summary>
    [ToolboxItem(true)]
    public class SohbetPaneli : XtraScrollableControl
    {
        private sealed record Mesaj(MesajTuru Tur, string Baslik, string Metin, DateTime Zaman);

        private readonly List<Mesaj> _mesajlar = new();
        private readonly Tuval _tuval;
        private readonly System.Windows.Forms.Timer _animasyon = new() { Interval = 350 };
        private bool _yaziyor;
        private int _nokta;

        public SohbetPaneli()
        {
            _tuval = new Tuval(this) { Location = Point.Empty };
            Controls.Add(_tuval);
            AlwaysScrollActiveControlIntoView = false;
            _animasyon.Tick += (_, _) => { _nokta = (_nokta + 1) % 4; _tuval.Invalidate(); };

            var menu = new ContextMenuStrip();
            menu.Items.Add("Mesajı kopyala", null, (_, _) =>
            {
                if (_tuval.SagTiklanan is { } m) Clipboard.SetText(m.Metin);
            });
            menu.Items.Add("Tüm sohbeti kopyala", null, (_, _) =>
            {
                if (_mesajlar.Count > 0)
                    Clipboard.SetText(string.Join(Environment.NewLine + Environment.NewLine,
                        _mesajlar.Select(m => $"[{m.Zaman:HH:mm}] {m.Baslik}{Environment.NewLine}{m.Metin}")));
            });
            _tuval.ContextMenuStrip = menu;
        }

        public void MesajEkle(MesajTuru tur, string metin, string baslik = null)
        {
            baslik ??= tur switch
            {
                MesajTuru.Kullanici => "Siz",
                MesajTuru.Asistan => "Liman Asistanı",
                MesajTuru.Arac => "Araç",
                MesajTuru.Hata => "Hata",
                _ => "",
            };
            _mesajlar.Add(new Mesaj(tur, baslik, (metin ?? "").Trim().Replace("\r\n", "\n"), DateTime.Now));
            Yerlestir(sonaKaydir: true);
        }

        public void Temizle()
        {
            _mesajlar.Clear();
            Yerlestir(false);
        }

        /// <summary>Asistan yanıt hazırlarken animasyonlu "yazıyor..." balonu.</summary>
        public void YaziyorGoster(bool goster)
        {
            _yaziyor = goster;
            if (goster) _animasyon.Start(); else _animasyon.Stop();
            Yerlestir(sonaKaydir: true);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (_tuval != null) Yerlestir(false);
        }

        private void Yerlestir(bool sonaKaydir)
        {
            int genislik = Math.Max(200, ClientSize.Width);
            _tuval.Width = genislik;
            _tuval.Height = Math.Max(ClientSize.Height, _tuval.Hesapla(genislik));
            _tuval.Invalidate();
            if (sonaKaydir && IsHandleCreated)
                BeginInvoke(() => AutoScrollPosition = new Point(0, _tuval.Height));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _animasyon.Dispose();
            base.Dispose(disposing);
        }

        /// <summary>Balonları çizen iç yüzey; dış panel bunu kaydırır.</summary>
        private sealed class Tuval : Control
        {
            private readonly SohbetPaneli _p;
            private readonly List<(Mesaj M, Rectangle Balon, Rectangle Metin)> _yerlesim = new();
            private Rectangle _yaziyorBalon;
            private readonly Font _font = new("Segoe UI", 10f);
            private readonly Font _kucuk = new("Segoe UI", 8.25f);
            private readonly Font _arac = new("Consolas", 8.75f);
            private readonly Font _avatar = new("Segoe UI Semibold", 9f, FontStyle.Bold);
            private const int Kenar = 18, Avatar = 34, Aralik = 14, Ic = 12;

            public Mesaj SagTiklanan { get; private set; }

            public Tuval(SohbetPaneli p)
            {
                _p = p;
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            }

            private Font FontFor(MesajTuru t) => t == MesajTuru.Arac ? _arac : t == MesajTuru.Bilgi ? _kucuk : _font;

            public int Hesapla(int genislik)
            {
                _yerlesim.Clear();
                int y = Kenar;
                int azami = (int)(genislik * 0.72);
                const TextFormatFlags bayrak = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

                foreach (var m in _p._mesajlar)
                {
                    var f = FontFor(m.Tur);
                    int sinir = m.Tur switch
                    {
                        MesajTuru.Bilgi => genislik - 2 * Kenar - 80,
                        MesajTuru.Arac => genislik - 2 * Kenar - Avatar - 40,
                        _ => azami - 2 * Ic,
                    };
                    var olcu = TextRenderer.MeasureText(m.Metin.Length == 0 ? " " : m.Metin, f, new Size(Math.Max(60, sinir), 0), bayrak);
                    int w = Math.Min(sinir, olcu.Width) + 2 * Ic, h = olcu.Height + 2 * (m.Tur == MesajTuru.Arac ? 5 : Ic) - (m.Tur == MesajTuru.Arac ? 0 : 2);
                    if (m.Tur is MesajTuru.Kullanici or MesajTuru.Asistan or MesajTuru.Hata) y += 18; // başlık satırı

                    int x = m.Tur switch
                    {
                        MesajTuru.Kullanici => genislik - Kenar - w,
                        MesajTuru.Bilgi => (genislik - w) / 2,
                        MesajTuru.Arac => Kenar + Avatar + 10,
                        _ => Kenar + Avatar + 10,
                    };
                    var balon = new Rectangle(x, y, w, h);
                    var metin = Rectangle.Inflate(balon, -Ic, m.Tur == MesajTuru.Arac ? -5 : -Ic + 1);
                    _yerlesim.Add((m, balon, metin));
                    y += h + (m.Tur == MesajTuru.Arac ? 6 : Aralik);
                }
                if (_p._yaziyor)
                {
                    y += 6;
                    _yaziyorBalon = new Rectangle(Kenar + Avatar + 10, y, 74, 38);
                    y += 38 + Aralik;
                }
                return y + Kenar;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var skin = CommonSkins.GetSkin(_p.LookAndFeel);
                bool koyu = Renk.KoyuTema;
                Color zemin = skin.GetSystemColor(SystemColors.Control);
                Color kart = skin.GetSystemColor(SystemColors.Window);
                Color yazi = skin.GetSystemColor(SystemColors.WindowText);
                Color soluk = Renk.Karistir(kart, yazi, 0.5);
                using (var b = new SolidBrush(zemin)) g.FillRectangle(b, ClientRectangle);

                const TextFormatFlags bayrak = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
                foreach (var (m, balon, metin) in _yerlesim)
                {
                    if (!balon.IntersectsWith(e.ClipRectangle) && balon.Bottom + 20 < e.ClipRectangle.Top) continue;
                    switch (m.Tur)
                    {
                        case MesajTuru.Kullanici:
                            Baslik(g, $"{m.Baslik} · {m.Zaman:HH:mm}", balon.Right, balon.Y - 17, soluk, sagaYasli: true);
                            using (var yol = Renk.Yuvarlak(balon, 14))
                            using (var b = new LinearGradientBrush(balon, Renk.Mavi, Color.FromArgb(0, 99, 177), 90f))
                                g.FillPath(b, yol);
                            TextRenderer.DrawText(g, m.Metin, _font, metin, Color.White, bayrak);
                            break;

                        case MesajTuru.Asistan:
                        case MesajTuru.Hata:
                            bool hata = m.Tur == MesajTuru.Hata;
                            AvatarCiz(g, new Rectangle(Kenar, balon.Y - 2, Avatar, Avatar), hata);
                            Baslik(g, $"{m.Baslik} · {m.Zaman:HH:mm}", balon.X, balon.Y - 17, soluk, false);
                            using (var yol = Renk.Yuvarlak(balon, 14))
                            {
                                using (var b = new SolidBrush(hata ? Color.FromArgb(koyu ? 60 : 24, Renk.Kirmizi) : kart)) g.FillPath(b, yol);
                                using var p = new Pen(hata ? Color.FromArgb(120, Renk.Kirmizi) : Renk.Karistir(kart, yazi, 0.12));
                                g.DrawPath(p, yol);
                            }
                            TextRenderer.DrawText(g, m.Metin, _font, metin, yazi, bayrak);
                            break;

                        case MesajTuru.Arac:
                            using (var yol = Renk.Yuvarlak(balon, 8))
                            {
                                using (var b = new SolidBrush(Color.FromArgb(koyu ? 55 : 22, Renk.Mor))) g.FillPath(b, yol);
                                using var p = new Pen(Color.FromArgb(90, Renk.Mor));
                                g.DrawPath(p, yol);
                            }
                            TextRenderer.DrawText(g, m.Metin, _arac, metin, koyu ? Renk.Acik(Renk.Mor, 0.45) : Renk.Karistir(Renk.Mor, Color.Black, 0.2), bayrak);
                            break;

                        case MesajTuru.Bilgi:
                            using (var yol = Renk.Yuvarlak(balon, balon.Height / 2f))
                            using (var b = new SolidBrush(Color.FromArgb(koyu ? 40 : 14, yazi)))
                                g.FillPath(b, yol);
                            TextRenderer.DrawText(g, m.Metin, _kucuk, metin, soluk, bayrak | TextFormatFlags.HorizontalCenter);
                            break;
                    }
                }

                if (_p._yaziyor)
                {
                    var r = _yaziyorBalon;
                    AvatarCiz(g, new Rectangle(Kenar, r.Y + 2, Avatar, Avatar), false);
                    using (var yol = Renk.Yuvarlak(r, 14))
                    {
                        using (var b = new SolidBrush(kart)) g.FillPath(b, yol);
                        using var p = new Pen(Renk.Karistir(kart, yazi, 0.12));
                        g.DrawPath(p, yol);
                    }
                    for (int i = 0; i < 3; i++)
                    {
                        bool aktif = i == _p._nokta % 3;
                        int d = aktif ? 10 : 8;
                        using var b = new SolidBrush(aktif ? Renk.Mavi : soluk);
                        g.FillEllipse(b, r.X + 16 + i * 16 - (d - 8) / 2, r.Y + r.Height / 2 - d / 2, d, d);
                    }
                }
            }

            private void Baslik(Graphics g, string metin, int x, int y, Color renk, bool sagaYasli)
            {
                var boyut = TextRenderer.MeasureText(metin, _kucuk);
                TextRenderer.DrawText(g, metin, _kucuk, new Point(sagaYasli ? x - boyut.Width : x, y), renk);
            }

            private void AvatarCiz(Graphics g, Rectangle r, bool hata)
            {
                using (var b = new LinearGradientBrush(r, hata ? Renk.Kirmizi : Renk.Mor, hata ? Renk.Turuncu : Renk.Turkuaz, 45f))
                    g.FillEllipse(b, r);
                TextRenderer.DrawText(g, hata ? "!" : "AI", _avatar, r, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button == MouseButtons.Right)
                    SagTiklanan = _yerlesim.FirstOrDefault(x => x.Balon.Contains(e.Location)).M;
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing) { _font.Dispose(); _kucuk.Dispose(); _arac.Dispose(); _avatar.Dispose(); }
                base.Dispose(disposing);
            }
        }
    }
}
