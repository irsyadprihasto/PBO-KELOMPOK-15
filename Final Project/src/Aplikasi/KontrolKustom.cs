using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    public class PanelBulat : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 18;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaIsi { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaBorder { get; set; } = Color.Transparent;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TebalBorder { get; set; } = 0;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaTeks { get; set; } = Color.Black;

        public PanelBulat()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float t = TebalBorder;
            var r = new RectangleF(t / 2f, t / 2f, Width - 1 - t, Height - 1 - t);
            using (GraphicsPath path = Tema.PersegiBulat(r, Radius))
            {
                using (var kuas = new SolidBrush(WarnaIsi))
                    g.FillPath(kuas, path);

                if (TebalBorder > 0)
                {
                    using (var pena = new Pen(WarnaBorder, TebalBorder))
                        g.DrawPath(pena, path);
                }
            }

            if (!string.IsNullOrEmpty(Text))
            {
                TextRenderer.DrawText(g, Text, Font, ClientRectangle, WarnaTeks,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }
        }
    }

    public class TombolGame : Control
    {
        private bool _hover;
        private bool _tekan;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaIsi { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaBorder { get; set; } = Color.Gray;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaTeks { get; set; } = Color.Black;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 14;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TebalBawah { get; set; } = 4;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TebalBorder { get; set; } = 2;

        public TombolGame()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            SetStyle(ControlStyles.Selectable, false);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false;
            _tekan = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _tekan = true;
                Invalidate();
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _tekan = false;
            Invalidate();
            base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = Width - 1;
            int h = Height - 1;
            int geser = _tekan ? Math.Min(2, TebalBawah) : 0;
            int tinggiMuka = Math.Max(1, h - TebalBawah);

            Color isi = !Enabled ? Color.FromArgb(232, 228, 218)
                      : _hover ? Tema.Terangkan(WarnaIsi, 0.12)
                      : WarnaIsi;
            Color border = Enabled ? WarnaBorder : Tema.Outline;
            Color teks = Enabled ? WarnaTeks : Tema.Muted;

            var muka = new RectangleF(0, geser, w, tinggiMuka);

            if (TebalBawah > 0)
            {
                var dasar = new RectangleF(0, geser, w, h - geser);
                using (GraphicsPath path = Tema.PersegiBulat(dasar, Radius))
                using (var kuas = new SolidBrush(border))
                    g.FillPath(kuas, path);
            }

            using (GraphicsPath path = Tema.PersegiBulat(muka, Radius))
            {
                using (var kuas = new SolidBrush(isi))
                    g.FillPath(kuas, path);

                if (TebalBorder > 0)
                {
                    using (var pena = new Pen(border, TebalBorder) { Alignment = PenAlignment.Inset })
                        g.DrawPath(pena, path);
                }
            }

            TextRenderer.DrawText(g, Text, Font, Rectangle.Round(muka), teks,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    public class BarProgres : Control
    {
        private int _nilai;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Nilai
        {
            get => _nilai;
            set
            {
                _nilai = Math.Clamp(value, 0, 100);
                Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaIsi { get; set; } = Tema.Primary;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaLatar { get; set; } = Tema.SurfaceContainer;

        public BarProgres()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float radius = Height / 2f;

            using (GraphicsPath path = Tema.PersegiBulat(new RectangleF(0, 0, Width - 1, Height - 1), radius))
            using (var kuas = new SolidBrush(WarnaLatar))
                g.FillPath(kuas, path);

            if (_nilai > 0)
            {
                float lebarIsi = Math.Max(Height - 1, (Width - 1) * _nilai / 100f);
                using (GraphicsPath path = Tema.PersegiBulat(new RectangleF(0, 0, lebarIsi, Height - 1), radius))
                using (var kuas = new SolidBrush(WarnaIsi))
                    g.FillPath(kuas, path);
            }
        }
    }

    public class KotakGambar : Control
    {
        private Image? _gambar;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaLatar { get; set; } = Tema.PrimarySoft;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaBorder { get; set; } = Tema.Outline;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TebalBorder { get; set; } = 1;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Radius { get; set; } = 16;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Lingkaran { get; set; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string TeksCadangan { get; set; } = "";
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color WarnaTeksCadangan { get; set; } = Tema.Muted;

        public KotakGambar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Tema.FontHeadlineMd;
        }

        public void MuatGambar(string? path)
        {
            _gambar?.Dispose();
            _gambar = null;

            if (!string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    string lengkap = AudioPemutar.KePathLengkap(path);
                    if (File.Exists(lengkap))
                    {
                        using var asli = Image.FromFile(lengkap);
                        _gambar = new Bitmap(asli);
                    }
                }
                catch (Exception ex) when (ex is OutOfMemoryException || ex is IOException || ex is ArgumentException)
                {
                    _gambar = null;
                }
            }

            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                _gambar?.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            float t = TebalBorder;
            var r = new RectangleF(t / 2f, t / 2f, Width - 1 - t, Height - 1 - t);

            using GraphicsPath path = Lingkaran
                ? BuatElips(r)
                : Tema.PersegiBulat(r, Radius);

            using (var kuas = new SolidBrush(WarnaLatar))
                g.FillPath(kuas, path);

            if (_gambar != null)
            {
                float skala = Math.Min(r.Width * 0.82f / _gambar.Width, r.Height * 0.82f / _gambar.Height);
                float gw = _gambar.Width * skala;
                float gh = _gambar.Height * skala;
                g.DrawImage(_gambar, r.X + (r.Width - gw) / 2f, r.Y + (r.Height - gh) / 2f, gw, gh);
            }
            else if (!string.IsNullOrEmpty(TeksCadangan))
            {
                TextRenderer.DrawText(g, TeksCadangan, Font, ClientRectangle, WarnaTeksCadangan,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
            }

            if (TebalBorder > 0)
            {
                using var pena = new Pen(WarnaBorder, TebalBorder);
                g.DrawPath(pena, path);
            }
        }

        private static GraphicsPath BuatElips(RectangleF r)
        {
            var gp = new GraphicsPath();
            gp.AddEllipse(r);
            return gp;
        }
    }

    public class KontrolBintang : Control
    {
        private int _jumlah;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Jumlah
        {
            get => _jumlah;
            set
            {
                _jumlah = Math.Clamp(value, 0, 3);
                Invalidate();
            }
        }

        public KontrolBintang()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
            Font = Tema.FontBintang;
            Size = new Size(96, 32);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            int lebarBintang = Math.Max(1, Width / 3);
            for (int i = 0; i < 3; i++)
            {
                TextRenderer.DrawText(e.Graphics, "\u2605", Font,
                    new Rectangle(i * lebarBintang, 0, lebarBintang, Height),
                    i < _jumlah ? Tema.Secondary : Tema.Outline,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
            }
        }
    }
}
