using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Aplikasi
{
    /// <summary>
    /// Token warna, font (teks isi minimal 14 pt sesuai syarat paket wajib D3),
    /// dan helper komponen UI untuk seluruh form Windows Forms VocaPlay.
    /// </summary>
    public static class Tema
    {
        private static readonly HashSet<string> _fontTerpasang =
            new HashSet<string>(FontFamily.Families.Select(f => f.Name), StringComparer.OrdinalIgnoreCase);

        private static readonly string[] _keluargaDisplay = { "Baloo 2", "Segoe UI" };
        private static readonly string[] _keluargaBody = { "Nunito", "Segoe UI" };

        // Palet Warna VocaPlay
        public static readonly Color Primary = ColorTranslator.FromHtml("#4DA6FF");
        public static readonly Color OnPrimary = ColorTranslator.FromHtml("#001C37");
        public static readonly Color PrimarySoft = ColorTranslator.FromHtml("#EAF1FF");
        public static readonly Color OnPrimarySoft = ColorTranslator.FromHtml("#003259");
        public static readonly Color PrimaryDeep = ColorTranslator.FromHtml("#0061A5");

        public static readonly Color Secondary = ColorTranslator.FromHtml("#FFC93C");
        public static readonly Color OnSecondary = ColorTranslator.FromHtml("#251A00");
        public static readonly Color SecondarySoft = ColorTranslator.FromHtml("#FFEFD2");
        public static readonly Color OnSecondarySoft = ColorTranslator.FromHtml("#3F2E00");

        public static readonly Color Success = ColorTranslator.FromHtml("#4CC38A");
        public static readonly Color OnSuccess = ColorTranslator.FromHtml("#002916");
        public static readonly Color SuccessSoft = ColorTranslator.FromHtml("#E4F8EE");
        public static readonly Color OnSuccessSoft = ColorTranslator.FromHtml("#003820");

        public static readonly Color Error = ColorTranslator.FromHtml("#FF6B6B");
        public static readonly Color OnError = ColorTranslator.FromHtml("#3B0000");
        public static readonly Color ErrorSoft = ColorTranslator.FromHtml("#FFEDEA");
        public static readonly Color OnErrorSoft = ColorTranslator.FromHtml("#690005");

        public static readonly Color Surface = ColorTranslator.FromHtml("#FFF8E7");
        public static readonly Color OnSurface = ColorTranslator.FromHtml("#1E1C12");
        public static readonly Color Kartu = ColorTranslator.FromHtml("#FFFFFF");
        public static readonly Color SurfaceContainer = ColorTranslator.FromHtml("#F7F0DF");
        public static readonly Color OnSurfaceContainer = ColorTranslator.FromHtml("#333025");
        public static readonly Color Outline = ColorTranslator.FromHtml("#CCC6B6");
        public static readonly Color Muted = ColorTranslator.FromHtml("#625E51");

        // Tipografi: seluruh teks isi minimal 14 pt sesuai syarat wajib D3
        public static readonly Font FontDisplayLg = BuatFont(_keluargaDisplay, 28F, FontStyle.Bold);
        public static readonly Font FontHeadlineLg = BuatFont(_keluargaDisplay, 22F, FontStyle.Bold);
        public static readonly Font FontHeadlineMd = BuatFont(_keluargaDisplay, 18F, FontStyle.Bold);
        public static readonly Font FontTitleLg = BuatFont(_keluargaBody, 16F, FontStyle.Bold);
        public static readonly Font FontBodyLg = BuatFont(_keluargaBody, 14.5F, FontStyle.Regular);
        public static readonly Font FontBodyMd = BuatFont(_keluargaBody, 14F, FontStyle.Regular);
        public static readonly Font FontLabelLg = BuatFont(_keluargaBody, 14F, FontStyle.Bold);
        public static readonly Font FontBintang = new Font("Segoe UI Symbol", 18F, FontStyle.Regular, GraphicsUnit.Point);

        public static Font BuatFont(string[] keluarga, float ukuranPt, FontStyle gaya)
        {
            foreach (string nama in keluarga)
            {
                if (_fontTerpasang.Contains(nama))
                    return new Font(nama, ukuranPt, gaya, GraphicsUnit.Point);
            }
            return new Font("Segoe UI", ukuranPt, gaya, GraphicsUnit.Point);
        }

        public static GraphicsPath PersegiBulat(RectangleF r, float radius)
        {
            var path = new GraphicsPath();
            float d = Math.Min(radius * 2f, Math.Min(r.Width, r.Height));
            if (d <= 0f)
            {
                path.AddRectangle(r);
                return path;
            }

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static Color Terangkan(Color c, double faktor)
        {
            return Color.FromArgb(c.A,
                (int)(c.R + (255 - c.R) * faktor),
                (int)(c.G + (255 - c.G) * faktor),
                (int)(c.B + (255 - c.B) * faktor));
        }

        public static Label BuatLabel(string teks, Font font, Color warna, Rectangle batas,
                                      ContentAlignment rata = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = teks,
                Font = font,
                ForeColor = warna,
                Bounds = batas,
                AutoSize = false,
                TextAlign = rata,
                BackColor = Color.Transparent,
                UseMnemonic = false
            };
        }

        public static TombolGame BuatTombol(string teks, Rectangle batas, Color isi, Color border,
                                            Color warnaTeks, int tebalBawah = 4, int radius = 14)
        {
            return new TombolGame
            {
                Text = teks,
                Bounds = batas,
                WarnaIsi = isi,
                WarnaBorder = border,
                WarnaTeks = warnaTeks,
                TebalBawah = tebalBawah,
                Radius = radius,
                Font = FontLabelLg
            };
        }

        public static TombolGame TombolPrimer(string teks, Rectangle b) =>
            BuatTombol(teks, b, Primary, PrimaryDeep, OnPrimary);

        public static TombolGame TombolSukses(string teks, Rectangle b) =>
            BuatTombol(teks, b, Success, OnSuccessSoft, OnSuccess);

        public static TombolGame TombolKuning(string teks, Rectangle b) =>
            BuatTombol(teks, b, Secondary, OnSecondarySoft, OnSecondary);

        public static TombolGame TombolSekunder(string teks, Rectangle b) =>
            BuatTombol(teks, b, Kartu, Outline, OnSurface);

        public static TombolGame TombolNetral(string teks, Rectangle b) =>
            BuatTombol(teks, b, SurfaceContainer, Outline, OnSurfaceContainer, 2, 12);

        public static void BuatBisaDiklik(Control kontrol, Action aksi)
        {
            kontrol.Cursor = Cursors.Hand;
            kontrol.Click += (_, _) => aksi();
            foreach (Control anak in kontrol.Controls)
                BuatBisaDiklik(anak, aksi);
        }
    }
}
