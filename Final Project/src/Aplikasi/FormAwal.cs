using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    /// <summary>
    /// Layar awal aplikasi VocaPlay: pemilihan kelas (Kelas 1-3), ringkasan progres,
    /// petunjuk cara memakai aplikasi, serta akses ke riwayat latihan.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class FormAwal : Form
    {
        private readonly PengelolaProgres _pengelolaProgres;
        private string _kelasTerpilih;

        private Panel _kanvas = null!;
        private Label _lblRingkasanProgres = null!;
        private readonly List<(string Kelas, PanelBulat Kartu, Label Judul, Label Sub)> _kartuKelas = new();

        public FormAwal(PengelolaProgres pengelolaProgres)
        {
            _pengelolaProgres = pengelolaProgres ?? throw new ArgumentNullException(nameof(pengelolaProgres));
            _kelasTerpilih = _pengelolaProgres.Progres.Kelas;

            InisialisasiTampilan();
            PerbaruiPilihanKelas(_kelasTerpilih);
            PerbaruiRingkasanProgres();
        }

        private void InisialisasiTampilan()
        {
            Text = "VocaPlay - Aplikasi Belajar Kosakata Bahasa Inggris";
            ClientSize = new Size(1060, 680);
            MinimumSize = new Size(980, 650);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Tema.Surface;

            // Header bar
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Tema.Kartu
            };

            var logo = new KotakGambar
            {
                Bounds = new Rectangle(28, 12, 44, 44),
                Lingkaran = true,
                WarnaLatar = Tema.PrimarySoft,
                WarnaBorder = Tema.Primary,
                TebalBorder = 2,
                TeksCadangan = "V",
                WarnaTeksCadangan = Tema.PrimaryDeep
            };
            logo.MuatGambar(@"Assets\Images\maskot.png");
            header.Controls.Add(logo);

            header.Controls.Add(Tema.BuatLabel("VocaPlay", Tema.FontHeadlineMd, Tema.PrimaryDeep,
                new Rectangle(82, 12, 160, 44)));

            header.Controls.Add(Tema.BuatLabel("Aplikasi Belajar Bahasa Inggris SD Kelas 1-3",
                Tema.FontBodyMd, Tema.Muted, new Rectangle(246, 14, 430, 40)));

            var btnPetunjuk = Tema.TombolSekunder("Petunjuk", new Rectangle(720, 12, 142, 44));
            btnPetunjuk.Click += (_, _) => TampilkanPetunjuk();
            header.Controls.Add(btnPetunjuk);

            var btnRiwayat = Tema.TombolKuning("Riwayat", new Rectangle(874, 12, 152, 44));
            btnRiwayat.Click += (_, _) => TampilkanRiwayat();
            header.Controls.Add(btnRiwayat);

            Controls.Add(header);

            _kanvas = new Panel
            {
                Size = new Size(960, 560),
                BackColor = Color.Transparent
            };
            Controls.Add(_kanvas);

            // Kartu utama sesuai wireframe halaman awal
            var kartuUtama = new PanelBulat
            {
                Bounds = new Rectangle(70, 14, 820, 532),
                WarnaIsi = Tema.Kartu,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 26
            };
            _kanvas.Controls.Add(kartuUtama);

            kartuUtama.Controls.Add(Tema.BuatLabel("BELAJAR & BERMAIN", Tema.FontLabelLg, Tema.PrimaryDeep,
                new Rectangle(40, 26, 740, 28), ContentAlignment.MiddleCenter));
            kartuUtama.Controls.Add(Tema.BuatLabel("VocaPlay", Tema.FontDisplayLg, Tema.OnSurface,
                new Rectangle(40, 56, 740, 48), ContentAlignment.MiddleCenter));
            kartuUtama.Controls.Add(Tema.BuatLabel("English Vocabulary Quiz", Tema.FontTitleLg, Tema.Muted,
                new Rectangle(40, 104, 740, 32), ContentAlignment.MiddleCenter));

            // Strip ringkasan progres
            var stripProgres = new PanelBulat
            {
                Bounds = new Rectangle(90, 148, 640, 48),
                WarnaIsi = Tema.PrimarySoft,
                WarnaBorder = Tema.Primary,
                TebalBorder = 1,
                Radius = 16
            };
            _lblRingkasanProgres = Tema.BuatLabel("", Tema.FontBodyMd, Tema.OnPrimarySoft,
                new Rectangle(16, 4, 608, 40), ContentAlignment.MiddleCenter);
            stripProgres.Controls.Add(_lblRingkasanProgres);
            kartuUtama.Controls.Add(stripProgres);

            kartuUtama.Controls.Add(Tema.BuatLabel("Pilih kelasmu:", Tema.FontTitleLg, Tema.OnSurface,
                new Rectangle(40, 214, 740, 32), ContentAlignment.MiddleCenter));

            // 3 kartu pilihan kelas
            BuatKartuPilihanKelas(kartuUtama, "Kelas 1", "Dasar", "Hewan, Buah, Warna, Angka", new Rectangle(60, 258, 216, 134));
            BuatKartuPilihanKelas(kartuUtama, "Kelas 2", "Pemula", "Keluarga, Makanan, Rumah, Tubuh", new Rectangle(302, 258, 216, 134));
            BuatKartuPilihanKelas(kartuUtama, "Kelas 3", "Lanjutan", "Sekolah, Pekerjaan, Cuaca, Aksi", new Rectangle(544, 258, 216, 134));

            var btnMulai = Tema.TombolPrimer("Mulai Belajar ->", new Rectangle(260, 424, 300, 56));
            btnMulai.Font = Tema.FontTitleLg;
            btnMulai.Click += (_, _) => BukaPilihLevel();
            kartuUtama.Controls.Add(btnMulai);

            kartuUtama.Controls.Add(Tema.BuatLabel(
                "Tanpa akun, tanpa iklan, progres tersimpan otomatis di komputer.",
                Tema.FontBodyMd, Tema.Muted, new Rectangle(40, 488, 740, 28), ContentAlignment.MiddleCenter));

            AturPosisiKanvas();
            SizeChanged += (_, _) => AturPosisiKanvas();
        }

        private void BuatKartuPilihanKelas(Control induk, string kelas, string tingkat, string topik, Rectangle batas)
        {
            var kartu = new PanelBulat
            {
                Bounds = batas,
                WarnaIsi = Tema.SurfaceContainer,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 18
            };

            var lblJudul = Tema.BuatLabel(kelas, Tema.FontHeadlineMd, Tema.OnSurface,
                new Rectangle(12, 14, batas.Width - 24, 34), ContentAlignment.MiddleCenter);
            var lblTingkat = Tema.BuatLabel(tingkat, Tema.FontLabelLg, Tema.PrimaryDeep,
                new Rectangle(12, 48, batas.Width - 24, 26), ContentAlignment.MiddleCenter);
            var lblTopik = Tema.BuatLabel(topik, Tema.FontBodyMd, Tema.Muted,
                new Rectangle(10, 76, batas.Width - 20, 48), ContentAlignment.TopCenter);

            kartu.Controls.Add(lblJudul);
            kartu.Controls.Add(lblTingkat);
            kartu.Controls.Add(lblTopik);

            Tema.BuatBisaDiklik(kartu, () => PerbaruiPilihanKelas(kelas));

            _kartuKelas.Add((kelas, kartu, lblJudul, lblTingkat));
            induk.Controls.Add(kartu);
        }

        private void PerbaruiPilihanKelas(string kelas)
        {
            _kelasTerpilih = kelas;
            _pengelolaProgres.PilihKelas(kelas);

            foreach (var item in _kartuKelas)
            {
                bool aktif = string.Equals(item.Kelas, kelas, StringComparison.OrdinalIgnoreCase);
                item.Kartu.WarnaIsi = aktif ? Tema.PrimarySoft : Tema.SurfaceContainer;
                item.Kartu.WarnaBorder = aktif ? Tema.Primary : Tema.Outline;
                item.Kartu.TebalBorder = aktif ? 3 : 2;
                item.Judul.ForeColor = aktif ? Tema.PrimaryDeep : Tema.OnSurface;
                item.Kartu.Invalidate();
            }
        }

        private void PerbaruiRingkasanProgres()
        {
            ProgresBelajar p = _pengelolaProgres.Progres;
            int totalLevel = 0;
            int levelSelesai = 0;
            foreach (string k in KatalogLevel.DaftarKelas)
            {
                totalLevel += KatalogLevel.GetDaftarLevel(k).Count;
                levelSelesai += p.HitungLevelSelesaiDiKelas(k);
            }

            _lblRingkasanProgres.Text =
                $"Total Skor: {p.Skor}   |   Benar: {p.JumlahBenar}   |   Level Selesai: {levelSelesai} / {totalLevel}";
        }

        private void BukaPilihLevel()
        {
            Hide();
            using var formLevel = new FormPilihLevel(_kelasTerpilih, _pengelolaProgres);
            formLevel.ShowDialog(this);
            PerbaruiRingkasanProgres();
            Show();
        }

        private void TampilkanPetunjuk()
        {
            using var dialog = new Form
            {
                Text = "Petunjuk Cara Memakai VocaPlay",
                ClientSize = new Size(760, 520),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Tema.Surface
            };

            var kartu = new PanelBulat
            {
                Bounds = new Rectangle(24, 20, 712, 412),
                WarnaIsi = Tema.Kartu,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 20
            };
            dialog.Controls.Add(kartu);

            kartu.Controls.Add(Tema.BuatLabel("Petunjuk Cara Memakai VocaPlay", Tema.FontHeadlineLg, Tema.PrimaryDeep,
                new Rectangle(24, 18, 660, 40)));

            string[] langkah =
            {
                "1. Pilih kelas yang sesuai (Kelas 1, Kelas 2, atau Kelas 3) pada layar awal.",
                "2. Klik tombol 'Mulai Belajar' untuk membuka daftar level dan tema kosakata.",
                "3. Pilih salah satu level (misal Level 01 - Animals) untuk memulai latihan.",
                "4. Klik tombol 'Dengarkan Kata' untuk mendengar cara pengucapan Bahasa Inggris.",
                "5. Jawab soal pilihan ganda, isian kata, maupun tebak audio, lalu baca penjelasannya.",
                "6. Setelah selesai, lihat skor dan bintang pada layar hasil. Progres tersimpan otomatis!"
            };

            int y = 72;
            foreach (string teks in langkah)
            {
                kartu.Controls.Add(Tema.BuatLabel(teks, Tema.FontBodyLg, Tema.OnSurface,
                    new Rectangle(26, y, 660, 52)));
                y += 54;
            }

            var btnTutup = Tema.TombolPrimer("Mengerti", new Rectangle(290, 448, 180, 48));
            btnTutup.Click += (_, _) => dialog.Close();
            dialog.Controls.Add(btnTutup);

            dialog.ShowDialog(this);
        }

        private void TampilkanRiwayat()
        {
            using var dialog = new Form
            {
                Text = "Riwayat Latihan & Progres Belajar",
                ClientSize = new Size(820, 560),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Tema.Surface
            };

            dialog.Controls.Add(Tema.BuatLabel("Riwayat Latihan Tersimpan", Tema.FontHeadlineLg, Tema.PrimaryDeep,
                new Rectangle(28, 18, 500, 40)));

            var daftarBox = new ListBox
            {
                Bounds = new Rectangle(28, 70, 764, 404),
                Font = Tema.FontBodyMd,
                BackColor = Tema.Kartu,
                ForeColor = Tema.OnSurface,
                BorderStyle = BorderStyle.FixedSingle,
                ItemHeight = 30
            };

            void MuatIsiRiwayat()
            {
                daftarBox.Items.Clear();
                IReadOnlyList<RiwayatSesi> riwayat = _pengelolaProgres.Progres.DapatkanRiwayatTerbaru();
                if (riwayat.Count == 0)
                {
                    daftarBox.Items.Add("Belum ada riwayat latihan. Selesaikan satu level terlebih dahulu!");
                    return;
                }

                foreach (RiwayatSesi sesi in riwayat)
                {
                    string bintang = new string('\u2605', sesi.Bintang) + new string('\u2606', 3 - sesi.Bintang);
                    daftarBox.Items.Add($"{sesi.WaktuSelesai:dd/MM/yyyy HH:mm}  |  {sesi.Kelas} Lv.{sesi.NomorLevel:D2} ({sesi.NamaTema})  |  Skor {sesi.Skor}/{sesi.SkorMaksimal}  |  {bintang}");
                }
            }

            MuatIsiRiwayat();
            dialog.Controls.Add(daftarBox);

            var btnReset = Tema.TombolSekunder("Reset Progres", new Rectangle(28, 492, 190, 46));
            btnReset.Click += (_, _) =>
            {
                DialogResult konfirmasi = MessageBox.Show(
                    "Apakah kamu yakin ingin menghapus seluruh skor dan riwayat latihan?",
                    "Konfirmasi Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (konfirmasi == DialogResult.Yes)
                {
                    _pengelolaProgres.ResetProgres();
                    MuatIsiRiwayat();
                    PerbaruiRingkasanProgres();
                }
            };
            dialog.Controls.Add(btnReset);

            var btnTutup = Tema.TombolPrimer("Tutup", new Rectangle(612, 492, 180, 46));
            btnTutup.Click += (_, _) => dialog.Close();
            dialog.Controls.Add(btnTutup);

            dialog.ShowDialog(this);
        }

        private void AturPosisiKanvas()
        {
            int x = Math.Max(16, (ClientSize.Width - _kanvas.Width) / 2);
            int y = Math.Max(72, 68 + (ClientSize.Height - 68 - _kanvas.Height) / 2);
            _kanvas.Location = new Point(x, y);
        }
    }
}
