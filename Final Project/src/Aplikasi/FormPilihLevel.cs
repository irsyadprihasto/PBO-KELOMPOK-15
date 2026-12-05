using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    /// <summary>
    /// Layar menu latihan untuk memilih level kuis sesuai kelas yang dipilih.
    /// Menampilkan tema, jumlah soal, bintang terbaik, dan persentase skor tiap level.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class FormPilihLevel : Form
    {
        private readonly string _kelas;
        private readonly PengelolaProgres _pengelolaProgres;

        private Panel _kanvas = null!;
        private Panel _wadahKartu = null!;
        private Label _lblRingkasanKelas = null!;

        public FormPilihLevel(string kelas, PengelolaProgres pengelolaProgres)
        {
            _kelas = string.IsNullOrWhiteSpace(kelas) ? "Kelas 1" : kelas;
            _pengelolaProgres = pengelolaProgres ?? throw new ArgumentNullException(nameof(pengelolaProgres));

            InisialisasiTampilan();
            MuatKartuLevel();
        }

        private void InisialisasiTampilan()
        {
            Text = $"VocaPlay - Pilih Level ({_kelas})";
            ClientSize = new Size(1060, 680);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Surface;

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 64,
                BackColor = Tema.Kartu
            };
            header.Controls.Add(Tema.BuatLabel("VocaPlay", Tema.FontHeadlineMd, Tema.PrimaryDeep,
                new Rectangle(32, 12, 220, 40)));

            var lencanaKelas = new PanelBulat
            {
                Bounds = new Rectangle(880, 14, 144, 36),
                WarnaIsi = Tema.PrimarySoft,
                WarnaBorder = Tema.Primary,
                TebalBorder = 2,
                Radius = 18,
                Text = _kelas,
                Font = Tema.FontLabelLg,
                WarnaTeks = Tema.PrimaryDeep
            };
            header.Controls.Add(lencanaKelas);
            Controls.Add(header);

            _kanvas = new Panel
            {
                Size = new Size(960, 570),
                BackColor = Color.Transparent
            };
            Controls.Add(_kanvas);

            var btnKembali = Tema.TombolNetral("<- Kembali", new Rectangle(0, 8, 138, 42));
            btnKembali.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            _kanvas.Controls.Add(btnKembali);

            _kanvas.Controls.Add(Tema.BuatLabel($"VOCABULARY QUIZ - {_kelas.ToUpperInvariant()}",
                Tema.FontLabelLg, Tema.PrimaryDeep, new Rectangle(160, 12, 500, 34)));

            _lblRingkasanKelas = Tema.BuatLabel("", Tema.FontBodyMd, Tema.Muted,
                new Rectangle(660, 12, 300, 34), ContentAlignment.MiddleRight);
            _kanvas.Controls.Add(_lblRingkasanKelas);

            _kanvas.Controls.Add(Tema.BuatLabel("Pilih Level", Tema.FontDisplayLg, Tema.OnSurface,
                new Rectangle(0, 58, 400, 48)));
            _kanvas.Controls.Add(Tema.BuatLabel("Pilih salah satu tema di bawah untuk mulai berlatih kosakata dan audio.",
                Tema.FontBodyMd, Tema.Muted, new Rectangle(0, 104, 820, 30)));

            _wadahKartu = new Panel
            {
                Bounds = new Rectangle(0, 148, 960, 412),
                BackColor = Color.Transparent
            };
            _kanvas.Controls.Add(_wadahKartu);

            AturPosisiKanvas();
            SizeChanged += (_, _) => AturPosisiKanvas();
        }

        private void AturPosisiKanvas()
        {
            int x = Math.Max(16, (ClientSize.Width - _kanvas.Width) / 2);
            int y = Math.Max(72, 64 + (ClientSize.Height - 64 - _kanvas.Height) / 2);
            _kanvas.Location = new Point(x, y);
        }

        private void MuatKartuLevel()
        {
            while (_wadahKartu.Controls.Count > 0)
            {
                Control c = _wadahKartu.Controls[0];
                _wadahKartu.Controls.RemoveAt(0);
                c.Dispose();
            }

            IReadOnlyList<LevelKuis> daftarLevel = KatalogLevel.GetDaftarLevel(_kelas);
            int selesai = _pengelolaProgres.Progres.HitungLevelSelesaiDiKelas(_kelas);
            _lblRingkasanKelas.Text = $"Level selesai: {selesai} / {daftarLevel.Count}";

            int lebarKartu = 465;
            int tinggiKartu = 188;
            int jarakX = 30;
            int jarakY = 24;

            for (int i = 0; i < daftarLevel.Count; i++)
            {
                LevelKuis level = daftarLevel[i];
                int kolom = i % 2;
                int baris = i / 2;

                var kartu = BuatKartuLevel(level, new Rectangle(
                    kolom * (lebarKartu + jarakX),
                    baris * (tinggiKartu + jarakY),
                    lebarKartu, tinggiKartu));
                _wadahKartu.Controls.Add(kartu);
            }
        }

        private PanelBulat BuatKartuLevel(LevelKuis level, Rectangle batas)
        {
            int? persenTerbaik = _pengelolaProgres.Progres.AmbilPersentaseTerbaik(_kelas, level.NomorLevel);
            int bintang = _pengelolaProgres.Progres.AmbilBintangTerbaik(_kelas, level.NomorLevel);
            bool pernahSelesai = persenTerbaik.HasValue;

            var kartu = new PanelBulat
            {
                Bounds = batas,
                WarnaIsi = Tema.Kartu,
                WarnaBorder = pernahSelesai ? Tema.Success : Tema.Outline,
                TebalBorder = 2,
                Radius = 20
            };

            var lencanaLevel = new PanelBulat
            {
                Bounds = new Rectangle(22, 18, 108, 32),
                WarnaIsi = pernahSelesai ? Tema.SuccessSoft : Tema.PrimarySoft,
                Radius = 14,
                Text = $"LEVEL {level.NomorLevel:D2}",
                Font = Tema.FontLabelLg,
                WarnaTeks = pernahSelesai ? Tema.OnSuccessSoft : Tema.PrimaryDeep
            };
            kartu.Controls.Add(lencanaLevel);

            var kontrolBintang = new KontrolBintang
            {
                Bounds = new Rectangle(batas.Width - 122, 18, 100, 32),
                Jumlah = bintang
            };
            kartu.Controls.Add(kontrolBintang);

            kartu.Controls.Add(Tema.BuatLabel(level.NamaTema, Tema.FontHeadlineMd, Tema.OnSurface,
                new Rectangle(22, 58, batas.Width - 44, 34)));

            kartu.Controls.Add(Tema.BuatLabel(level.DeskripsiSingkat, Tema.FontBodyMd, Tema.Muted,
                new Rectangle(22, 92, batas.Width - 44, 32)));

            string statusTeks = pernahSelesai
                ? $"{level.DaftarTantangan.Count} Soal  |  Skor Terbaik: {persenTerbaik}%"
                : $"{level.DaftarTantangan.Count} Soal  |  Belum dikerjakan";

            kartu.Controls.Add(Tema.BuatLabel(statusTeks, Tema.FontBodyMd,
                pernahSelesai ? Tema.OnSuccessSoft : Tema.PrimaryDeep,
                new Rectangle(22, 136, 300, 32)));

            var btnMain = Tema.TombolPrimer("Mulai ->", new Rectangle(batas.Width - 134, 130, 112, 42));
            btnMain.Click += (_, _) => BukaLevel(level);
            kartu.Controls.Add(btnMain);

            Tema.BuatBisaDiklik(kartu, () => BukaLevel(level));
            return kartu;
        }

        private void BukaLevel(LevelKuis level)
        {
            Hide();
            bool ulangi;
            do
            {
                ulangi = false;
                using var formBelajar = new FormBelajar(level, _pengelolaProgres);
                formBelajar.ShowDialog(this);
                ulangi = formBelajar.MintaUlangiKuis;
            }
            while (ulangi);

            MuatKartuLevel();
            Show();
        }
    }
}
