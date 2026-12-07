using System;
using System.Drawing;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    /// <summary>
    /// Layar hasil kuis yang menampilkan skor sesi, bintang, jumlah benar/salah,
    /// status penyimpanan progres, serta pilihan mengulang kuis atau kembali ke menu.
    /// Bagian tugas: Yudhistira Eka Pratama (5025251136).
    /// </summary>
    public class FormHasil : Form
    {
        private readonly LevelKuis _level;
        private readonly int _skorSesi;
        private readonly int _skorMaksimal;
        private readonly int _benar;
        private readonly int _salah;

        private Panel _kanvas = null!;

        public FormHasil(LevelKuis level, int skorSesi, int skorMaksimal, int benar, int salah)
        {
            _level = level ?? throw new ArgumentNullException(nameof(level));
            _skorSesi = Math.Max(0, skorSesi);
            _skorMaksimal = Math.Max(1, skorMaksimal);
            _benar = Math.Max(0, benar);
            _salah = Math.Max(0, salah);

            InisialisasiTampilan();
        }

        private void InisialisasiTampilan()
        {
            Text = "VocaPlay - Hasil Kuis";
            ClientSize = new Size(1060, 680);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Surface;

            // Header bar
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Tema.Kartu
            };
            header.Controls.Add(Tema.BuatLabel("VocaPlay", Tema.FontHeadlineMd, Tema.PrimaryDeep,
                new Rectangle(32, 12, 240, 40)));
            header.Controls.Add(Tema.BuatLabel($"Level {_level.NomorLevel:D2} - {_level.NamaTema}",
                Tema.FontTitleLg, Tema.Muted, new Rectangle(620, 12, 400, 40), ContentAlignment.MiddleRight));
            Controls.Add(header);

            _kanvas = new Panel
            {
                Size = new Size(960, 560),
                BackColor = Color.Transparent
            };
            Controls.Add(_kanvas);

            var kartuUtama = new PanelBulat
            {
                Bounds = new Rectangle(90, 20, 780, 520),
                WarnaIsi = Tema.Kartu,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 24
            };
            _kanvas.Controls.Add(kartuUtama);

            kartuUtama.Controls.Add(Tema.BuatLabel("KUIS SELESAI", Tema.FontLabelLg, Tema.PrimaryDeep,
                new Rectangle(40, 24, 700, 28), ContentAlignment.MiddleCenter));
            kartuUtama.Controls.Add(Tema.BuatLabel("Hasil Kuis", Tema.FontDisplayLg, Tema.OnSurface,
                new Rectangle(40, 52, 700, 48), ContentAlignment.MiddleCenter));
            kartuUtama.Controls.Add(Tema.BuatLabel("Kerja bagus! Kamu sudah menyelesaikan semua soal di level ini.",
                Tema.FontBodyMd, Tema.Muted, new Rectangle(40, 100, 700, 30), ContentAlignment.MiddleCenter));

            int persentase = (int)Math.Round((_skorSesi * 100.0) / _skorMaksimal);
            int bintang = RiwayatSesi.HitungBintang(persentase);

            // Lingkaran skor
            var kotakSkor = new PanelBulat
            {
                Bounds = new Rectangle(315, 140, 150, 118),
                WarnaIsi = Tema.PrimarySoft,
                WarnaBorder = Tema.Primary,
                TebalBorder = 3,
                Radius = 24
            };
            kotakSkor.Controls.Add(Tema.BuatLabel($"{persentase}", Tema.FontDisplayLg, Tema.PrimaryDeep,
                new Rectangle(10, 16, 130, 52), ContentAlignment.MiddleCenter));
            kotakSkor.Controls.Add(Tema.BuatLabel($"Skor {_skorSesi} / {_skorMaksimal}", Tema.FontBodyMd, Tema.OnPrimarySoft,
                new Rectangle(6, 72, 138, 30), ContentAlignment.MiddleCenter));
            kartuUtama.Controls.Add(kotakSkor);

            var kontrolBintang = new KontrolBintang
            {
                Bounds = new Rectangle(310, 266, 160, 36),
                Jumlah = bintang
            };
            kartuUtama.Controls.Add(kontrolBintang);

            string pujian = bintang switch
            {
                3 => "Luar biasa! Penguasaan kosakatamu sangat hebat!",
                2 => "Bagus sekali! Terus berlatih agar makin lancar!",
                1 => "Cukup baik! Ayo coba lagi supaya hasilnya maksimal!",
                _ => "Jangan menyerah! Yuk pelajari lagi kosakatanya!"
            };
            kartuUtama.Controls.Add(Tema.BuatLabel(pujian, Tema.FontTitleLg, Tema.OnSurface,
                new Rectangle(40, 304, 700, 32), ContentAlignment.MiddleCenter));

            // 3 kartu ringkasan statistik
            int totalSoal = _benar + _salah;
            BuatKartuStat(kartuUtama, new Rectangle(75, 348, 195, 86), "Jawaban Benar", _benar.ToString(), Tema.SuccessSoft, Tema.OnSuccessSoft);
            BuatKartuStat(kartuUtama, new Rectangle(292, 348, 195, 86), "Jawaban Salah", _salah.ToString(), Tema.ErrorSoft, Tema.OnErrorSoft);
            BuatKartuStat(kartuUtama, new Rectangle(510, 348, 195, 86), "Total Soal", totalSoal.ToString(), Tema.SecondarySoft, Tema.OnSecondarySoft);

            // Tombol aksi
            var btnUlangi = Tema.TombolSekunder("Ulangi Kuis", new Rectangle(165, 452, 210, 50));
            btnUlangi.Click += (_, _) =>
            {
                DialogResult = DialogResult.Retry;
                Close();
            };

            var btnKembali = Tema.TombolPrimer("Kembali ke Menu", new Rectangle(405, 452, 220, 50));
            btnKembali.Click += (_, _) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };

            kartuUtama.Controls.Add(btnUlangi);
            kartuUtama.Controls.Add(btnKembali);

            AturPosisiKanvas();
            SizeChanged += (_, _) => AturPosisiKanvas();
        }

        private static void BuatKartuStat(Control induk, Rectangle batas, string judul, string angka,
                                          Color warnaIsi, Color warnaTeks)
        {
            var kartu = new PanelBulat
            {
                Bounds = batas,
                WarnaIsi = warnaIsi,
                Radius = 16
            };
            kartu.Controls.Add(Tema.BuatLabel(angka, Tema.FontHeadlineLg, warnaTeks,
                new Rectangle(10, 8, batas.Width - 20, 40), ContentAlignment.MiddleCenter));
            kartu.Controls.Add(Tema.BuatLabel(judul, Tema.FontBodyMd, warnaTeks,
                new Rectangle(10, 48, batas.Width - 20, 30), ContentAlignment.MiddleCenter));
            induk.Controls.Add(kartu);
        }

        private void AturPosisiKanvas()
        {
            int x = Math.Max(16, (ClientSize.Width - _kanvas.Width) / 2);
            int y = Math.Max(72, 64 + (ClientSize.Height - 64 - _kanvas.Height) / 2);
            _kanvas.Location = new Point(x, y);
        }
    }
}
