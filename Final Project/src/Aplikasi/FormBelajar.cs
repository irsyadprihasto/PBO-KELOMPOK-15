using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    /// <summary>
    /// [K3 Polimorfisme - Class: Tantangan, PilihanGanda, IsianKata, TebakAudio]
    /// [K5 Exception - Class: JawabanTidakValidException]
    /// [K6 Event - Class: PengelolaProgres]
    /// [K7 Pemisahan UI &amp; Logika - Class: FormBelajar (proyek Aplikasi) memanggil proyek Logika]
    /// Layar latihan interaktif (GUI Windows Forms) yang menampilkan soal dari LevelKuis
    /// secara polimorfik, melakukan validasi input dengan JawabanTidakValidException,
    /// menampilkan umpan balik edukatif, dan memutar audio kosakata.
    ///
    /// Alur integrasi dengan modul lain:
    /// - Menerima LevelKuis (berisi List&lt;Tantangan&gt; dari KatalogLevel) dan PengelolaProgres dari FormPilihLevel.
    /// - Memanggil method polimorfik Tantangan.PeriksaJawaban(), GetJawabanBenar(), dan PutarAudio().
    /// - Memperbarui skor &amp; menyelesaikan level melalui PengelolaProgres (memicu event SkorBerubah &amp; LevelSelesai).
    /// - Mengirim hasil akhir sesi ke FormHasil.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class FormBelajar : Form
    {
        // [K1] Enkapsulasi: dependensi level dan pengelola progres disimpan private readonly.
        private readonly LevelKuis _level;
        private readonly PengelolaProgres _pengelolaProgres;

        // State internal sesi kuis saat ini (indeks soal, skor sesi, jumlah benar/salah, status jawab).
        private int _indexSoal;
        private int _skorSesi;
        private int _benarSesi;
        private int _salahSesi;
        private bool _sudahDijawab;

        private Panel _kanvas = null!;
        private Label _lblIndikatorSoal = null!;
        private BarProgres _barProgres = null!;
        private Label _lblSkorLive = null!;

        private Label _lblTipeSoal = null!;
        private Label _lblPertanyaan = null!;
        private KotakGambar _kotakGambar = null!;
        private TombolGame _btnAudio = null!;
        private Label _lblFonetik = null!;

        private readonly TombolGame[] _tombolOpsi = new TombolGame[4];
        private Panel _panelIsian = null!;
        private Label _lblPetunjukIsian = null!;
        private TextBox _txtJawaban = null!;
        private TombolGame _btnPeriksaIsian = null!;

        private PanelBulat _panelFeedback = null!;
        private Label _lblStatusFeedback = null!;
        private Label _lblPenjelasan = null!;
        private TombolGame _btnLanjut = null!;

        public bool MintaUlangiKuis { get; private set; }

        public FormBelajar(LevelKuis level, PengelolaProgres pengelolaProgres)
        {
            _level = level ?? throw new ArgumentNullException(nameof(level));
            _pengelolaProgres = pengelolaProgres ?? throw new ArgumentNullException(nameof(pengelolaProgres));

            _level.MulaiLevel();
            InisialisasiTampilan();

            // [K6] Berlangganan event SkorBerubah dari PengelolaProgres
            _pengelolaProgres.SkorBerubah += OnSkorBerubah;
            FormClosed += (_, _) =>
            {
                _pengelolaProgres.SkorBerubah -= OnSkorBerubah;
                AudioPemutar.Hentikan();
            };

            MuatSoal();
        }

        private void OnSkorBerubah(object? sender, SkorBerubahEventArgs e)
        {
            _lblSkorLive.Text = $"Skor Total: {e.SkorTerbaru}";
        }

        private void InisialisasiTampilan()
        {
            Text = $"VocaPlay - Level {_level.NomorLevel:D2} ({_level.NamaTema})";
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

            var btnKembali = Tema.TombolNetral("<- Kembali", new Rectangle(24, 13, 130, 42));
            btnKembali.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            header.Controls.Add(btnKembali);

            header.Controls.Add(Tema.BuatLabel(
                $"LEVEL {_level.NomorLevel:D2} - {_level.NamaTema.ToUpperInvariant()}",
                Tema.FontHeadlineMd, Tema.PrimaryDeep, new Rectangle(170, 12, 430, 44)));

            _lblIndikatorSoal = Tema.BuatLabel("Soal 1 dari 5", Tema.FontLabelLg, Tema.Muted,
                new Rectangle(610, 14, 150, 40), ContentAlignment.MiddleRight);
            header.Controls.Add(_lblIndikatorSoal);

            _barProgres = new BarProgres
            {
                Bounds = new Rectangle(772, 24, 110, 20),
                Nilai = 0
            };
            header.Controls.Add(_barProgres);

            _lblSkorLive = Tema.BuatLabel($"Skor Total: {_pengelolaProgres.Progres.Skor}",
                Tema.FontLabelLg, Tema.OnSecondarySoft, new Rectangle(890, 14, 150, 40),
                ContentAlignment.MiddleRight);
            header.Controls.Add(_lblSkorLive);

            Controls.Add(header);

            _kanvas = new Panel
            {
                Size = new Size(980, 575),
                BackColor = Color.Transparent
            };
            Controls.Add(_kanvas);

            // Kartu soal utama
            var kartuSoal = new PanelBulat
            {
                Bounds = new Rectangle(10, 8, 960, 412),
                WarnaIsi = Tema.Kartu,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 22
            };
            _kanvas.Controls.Add(kartuSoal);

            _lblTipeSoal = Tema.BuatLabel("PILIH JAWABAN YANG BENAR", Tema.FontLabelLg, Tema.PrimaryDeep,
                new Rectangle(28, 18, 900, 28));
            kartuSoal.Controls.Add(_lblTipeSoal);

            _lblPertanyaan = Tema.BuatLabel("", Tema.FontHeadlineMd, Tema.OnSurface,
                new Rectangle(28, 48, 904, 62));
            kartuSoal.Controls.Add(_lblPertanyaan);

            // Kolom kiri: Gambar + Tombol Audio + Fonetik
            _kotakGambar = new KotakGambar
            {
                Bounds = new Rectangle(32, 122, 220, 186),
                WarnaLatar = Tema.PrimarySoft,
                WarnaBorder = Tema.Outline,
                TebalBorder = 2,
                Radius = 18,
                TeksCadangan = "Gambar"
            };
            kartuSoal.Controls.Add(_kotakGambar);

            _btnAudio = Tema.TombolKuning("Dengarkan Kata", new Rectangle(32, 318, 220, 46));
            _btnAudio.Click += (_, _) => PutarAudioSoalSekarang();
            kartuSoal.Controls.Add(_btnAudio);

            _lblFonetik = Tema.BuatLabel("", Tema.FontBodyMd, Tema.Muted,
                new Rectangle(32, 368, 220, 32), ContentAlignment.MiddleCenter);
            kartuSoal.Controls.Add(_lblFonetik);

            // Kolom kanan: 4 tombol opsi (untuk PilihanGanda & TebakAudio)
            int startX = 282;
            int startY = 126;
            int lebarOpsi = 312;
            int tinggiOpsi = 104;
            int jarakX = 20;
            int jarakY = 20;

            for (int i = 0; i < 4; i++)
            {
                int kolom = i % 2;
                int baris = i / 2;
                int indeks = i;

                var btn = Tema.TombolSekunder("", new Rectangle(
                    startX + kolom * (lebarOpsi + jarakX),
                    startY + baris * (tinggiOpsi + jarakY),
                    lebarOpsi, tinggiOpsi));
                btn.Font = Tema.FontTitleLg;
                btn.Click += (_, _) => TanganiKlikOpsi(indeks);
                _tombolOpsi[i] = btn;
                kartuSoal.Controls.Add(btn);
            }

            // Kolom kanan: Panel IsianKata
            _panelIsian = new Panel
            {
                Bounds = new Rectangle(282, 126, 644, 240),
                BackColor = Color.Transparent,
                Visible = false
            };
            _lblPetunjukIsian = Tema.BuatLabel("Petunjuk kata:", Tema.FontBodyLg, Tema.PrimaryDeep,
                new Rectangle(0, 10, 640, 36));
            _panelIsian.Controls.Add(_lblPetunjukIsian);

            _txtJawaban = new TextBox
            {
                Bounds = new Rectangle(0, 56, 440, 46),
                Font = Tema.FontHeadlineMd,
                BorderStyle = BorderStyle.FixedSingle
            };
            _txtJawaban.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter && !_sudahDijawab)
                {
                    e.SuppressKeyPress = true;
                    PeriksaJawabanPengguna(_txtJawaban.Text);
                }
            };
            _panelIsian.Controls.Add(_txtJawaban);

            _btnPeriksaIsian = Tema.TombolSukses("Periksa Jawaban", new Rectangle(456, 54, 188, 48));
            _btnPeriksaIsian.Click += (_, _) => PeriksaJawabanPengguna(_txtJawaban.Text);
            _panelIsian.Controls.Add(_btnPeriksaIsian);

            _panelIsian.Controls.Add(Tema.BuatLabel(
                "Ketik jawaban kata Bahasa Inggris dengan huruf yang benar lalu klik Periksa Jawaban.",
                Tema.FontBodyMd, Tema.Muted, new Rectangle(0, 122, 640, 60)));
            kartuSoal.Controls.Add(_panelIsian);

            // Panel Feedback Edukatif (bawah)
            _panelFeedback = new PanelBulat
            {
                Bounds = new Rectangle(10, 434, 960, 132),
                WarnaIsi = Tema.SuccessSoft,
                WarnaBorder = Tema.Success,
                TebalBorder = 2,
                Radius = 18,
                Visible = false
            };
            _lblStatusFeedback = Tema.BuatLabel("", Tema.FontHeadlineMd, Tema.OnSuccessSoft,
                new Rectangle(24, 12, 680, 34));
            _lblPenjelasan = Tema.BuatLabel("", Tema.FontBodyMd, Tema.OnSurface,
                new Rectangle(24, 48, 690, 72));
            _btnLanjut = Tema.TombolPrimer("Soal Berikutnya ->", new Rectangle(730, 38, 206, 54));
            _btnLanjut.Click += (_, _) => LanjutSoalBerikutnya();

            _panelFeedback.Controls.Add(_lblStatusFeedback);
            _panelFeedback.Controls.Add(_lblPenjelasan);
            _panelFeedback.Controls.Add(_btnLanjut);
            _kanvas.Controls.Add(_panelFeedback);

            AturPosisiKanvas();
            SizeChanged += (_, _) => AturPosisiKanvas();
        }

        private void AturPosisiKanvas()
        {
            int x = Math.Max(16, (ClientSize.Width - _kanvas.Width) / 2);
            int y = Math.Max(74, 68 + (ClientSize.Height - 68 - _kanvas.Height) / 2);
            _kanvas.Location = new Point(x, y);
        }

        /// <summary>
        /// Mengambil objek Tantangan aktif berdasarkan _indexSoal dari LevelKuis.DaftarTantangan.
        /// </summary>
        private Tantangan SoalSekarang => _level.DaftarTantangan[_indexSoal];

        /// <summary>
        /// Memuat soal saat ini ke UI secara polimorfik:
        /// - Mengatur indikator soal & progress bar.
        /// - Menyesuaikan tampilan berdasarkan tipe turunan Tantangan (PilihanGanda, TebakAudio, IsianKata).
        /// - Memutar audio kosakata otomatis.
        /// </summary>
        private void MuatSoal()
        {
            _sudahDijawab = false;
            _panelFeedback.Visible = false;

            int total = _level.DaftarTantangan.Count;
            _lblIndikatorSoal.Text = $"Soal {_indexSoal + 1} dari {total}";
            _barProgres.Nilai = (int)Math.Round((_indexSoal * 100.0) / Math.Max(1, total));

            Tantangan soal = SoalSekarang;
            _lblPertanyaan.Text = soal.Pertanyaan;

            // Pada TebakAudio, gambar kosakata disembunyikan dulu sebelum menjawab agar tidak membocorkan jawaban.
            if (soal is TebakAudio)
            {
                _kotakGambar.MuatGambar(null);
                _kotakGambar.TeksCadangan = "Dengarkan Audio";
                _lblFonetik.Text = "Klik tombol di atas untuk mendengar";
            }
            else
            {
                _kotakGambar.MuatGambar(soal.PathGambar);
                _kotakGambar.TeksCadangan = soal.KosakataTerkait?.Kata ?? "Gambar";
                _lblFonetik.Text = soal.KosakataTerkait?.Fonetik != null
                    ? $"Pengucapan: {soal.KosakataTerkait.Fonetik}"
                    : string.Empty;
            }

            if (soal is PilihanGanda pg)
            {
                _lblTipeSoal.Text = "PILIH JAWABAN YANG BENAR (PILIHAN GANDA)";
                _panelIsian.Visible = false;
                TampilkanOpsiPilihan(pg.Pilihan);
            }
            else if (soal is TebakAudio ta)
            {
                _lblTipeSoal.Text = "DENGARKAN AUDIO & TEBAK KATA YANG BENAR";
                if (ta.Pilihan.Count > 0)
                {
                    _panelIsian.Visible = false;
                    TampilkanOpsiPilihan(ta.Pilihan);
                }
                else
                {
                    SembunyikanSemuaOpsi();
                    _panelIsian.Visible = true;
                    _lblPetunjukIsian.Text = "Ketik kata yang kamu dengar dari audio:";
                    _txtJawaban.Clear();
                    _txtJawaban.Enabled = true;
                    _btnPeriksaIsian.Enabled = true;
                    _txtJawaban.Focus();
                }
            }
            else if (soal is IsianKata ik)
            {
                _lblTipeSoal.Text = "LENGKAPI KATA BAHASA INGGRIS (ISIAN KATA)";
                SembunyikanSemuaOpsi();
                _panelIsian.Visible = true;
                _lblPetunjukIsian.Text = ik.PetunjukHuruf != null
                    ? $"Petunjuk: {ik.PetunjukHuruf}"
                    : "Tulis kata Bahasa Inggris yang tepat:";
                _txtJawaban.Clear();
                _txtJawaban.Enabled = true;
                _btnPeriksaIsian.Enabled = true;
                _txtJawaban.Focus();
            }

            PutarAudioSoalSekarang();
        }

        private void TampilkanOpsiPilihan(IReadOnlyList<string> opsi)
        {
            for (int i = 0; i < _tombolOpsi.Length; i++)
            {
                bool ada = i < opsi.Count;
                _tombolOpsi[i].Visible = ada;
                _tombolOpsi[i].Enabled = ada;
                _tombolOpsi[i].WarnaIsi = Tema.Kartu;
                _tombolOpsi[i].WarnaBorder = Tema.Outline;
                _tombolOpsi[i].WarnaTeks = Tema.OnSurface;

                if (ada)
                {
                    _tombolOpsi[i].Tag = opsi[i];
                    _tombolOpsi[i].Text = $"{(char)('A' + i)}. {opsi[i]}";
                }
                else
                {
                    _tombolOpsi[i].Tag = null;
                }
            }
        }

        private void SembunyikanSemuaOpsi()
        {
            foreach (TombolGame btn in _tombolOpsi)
                btn.Visible = false;
        }

        private void PutarAudioSoalSekarang()
        {
            Tantangan soal = SoalSekarang;
            bool berhasil = soal.PutarAudio();
            if (!berhasil && soal.KosakataTerkait?.Fonetik != null)
            {
                _lblFonetik.Text = $"Cara baca: {soal.KosakataTerkait.Fonetik}";
            }
        }

        private void TanganiKlikOpsi(int indeks)
        {
            if (_sudahDijawab)
                return;

            string? nilai = _tombolOpsi[indeks].Tag as string;
            PeriksaJawabanPengguna(nilai ?? string.Empty, indeks);
        }

        /// <summary>
        /// Memeriksa jawaban siswa dengan memanggil method polimorfik Tantangan.PeriksaJawaban() [K3],
        /// memperbarui progres ke PengelolaProgres [K6], serta menangkap JawabanTidakValidException [K5]
        /// jika input kosong/tidak valid tanpa mengurangi kesempatan siswa.
        /// </summary>
        private void PeriksaJawabanPengguna(string jawaban, int indeksDipilih = -1)
        {
            if (_sudahDijawab)
                return;

            try
            {
                Tantangan soal = SoalSekarang;
                // [K3 Polimorfisme - Class: Tantangan/PilihanGanda/IsianKata/TebakAudio] Pemanggilan method polimorfik PeriksaJawaban
                bool benar = soal.PeriksaJawaban(jawaban);

                _sudahDijawab = true;

                if (benar)
                {
                    _benarSesi++;
                    _skorSesi += soal.Skor;
                }
                else
                {
                    _salahSesi++;
                }

                // [K6] Memperbarui progres di PengelolaProgres & memicu event SkorBerubah
                _pengelolaProgres.PerbaruiProgres(benar ? soal.Skor : 0, benar);

                // Tampilkan gambar dan fonetik penuh setelah menjawab (terutama untuk TebakAudio)
                if (soal.PathGambar != null)
                    _kotakGambar.MuatGambar(soal.PathGambar);
                if (soal.KosakataTerkait?.Fonetik != null)
                    _lblFonetik.Text = $"Pengucapan: {soal.KosakataTerkait.Fonetik}";

                WarnaiTombolSetelahJawab(soal, benar, indeksDipilih);
                KunciInput();
                TampilkanFeedbackEdukatif(soal, benar);
            }
            catch (JawabanTidakValidException ex)
            {
                // [K5 Exception - Class: JawabanTidakValidException] Validasi input: anak tidak kehilangan kesempatan jika belum mengisi jawaban valid.
                MessageBox.Show(ex.Message, "Periksa Jawaban", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_panelIsian.Visible)
                    _txtJawaban.Focus();
            }
        }

        private void WarnaiTombolSetelahJawab(Tantangan soal, bool benar, int indeksDipilih)
        {
            string kunci = soal.GetJawabanBenar();

            for (int i = 0; i < _tombolOpsi.Length; i++)
            {
                if (!_tombolOpsi[i].Visible)
                    continue;

                string teksOpsi = _tombolOpsi[i].Tag as string ?? string.Empty;
                if (string.Equals(teksOpsi, kunci, StringComparison.OrdinalIgnoreCase))
                {
                    _tombolOpsi[i].WarnaIsi = Tema.SuccessSoft;
                    _tombolOpsi[i].WarnaBorder = Tema.Success;
                    _tombolOpsi[i].WarnaTeks = Tema.OnSuccessSoft;
                }
                else if (!benar && i == indeksDipilih)
                {
                    _tombolOpsi[i].WarnaIsi = Tema.ErrorSoft;
                    _tombolOpsi[i].WarnaBorder = Tema.Error;
                    _tombolOpsi[i].WarnaTeks = Tema.OnErrorSoft;
                }
            }
        }

        private void KunciInput()
        {
            foreach (TombolGame btn in _tombolOpsi)
                btn.Enabled = false;
            _txtJawaban.Enabled = false;
            _btnPeriksaIsian.Enabled = false;
        }

        private void TampilkanFeedbackEdukatif(Tantangan soal, bool benar)
        {
            _panelFeedback.WarnaIsi = benar ? Tema.SuccessSoft : Tema.ErrorSoft;
            _panelFeedback.WarnaBorder = benar ? Tema.Success : Tema.Error;

            _lblStatusFeedback.ForeColor = benar ? Tema.OnSuccessSoft : Tema.OnErrorSoft;
            _lblStatusFeedback.Text = benar
                ? $"Benar! (+{soal.Skor} poin)"
                : $"Kurang tepat! Jawaban benar: {soal.GetJawabanBenar()}";

            string infoKosakata = soal.KosakataTerkait != null
                ? $"  [{soal.KosakataTerkait}]"
                : string.Empty;

            _lblPenjelasan.Text = soal.DapatkanPenjelasan() + infoKosakata;
            _btnLanjut.Text = _indexSoal + 1 >= _level.DaftarTantangan.Count
                ? "Lihat Hasil ->"
                : "Soal Berikutnya ->";

            _panelFeedback.Visible = true;
            _panelFeedback.Invalidate();
        }

        /// <summary>
        /// Berpindah ke soal berikutnya atau menyelesaikan level jika semua soal sudah dikerjakan,
        /// lalu memanggil PengelolaProgres.SelesaikanLevel() [K6] dan membuka FormHasil.
        /// </summary>
        private void LanjutSoalBerikutnya()
        {
            _indexSoal++;
            if (_indexSoal < _level.DaftarTantangan.Count)
            {
                MuatSoal();
                return;
            }

            _barProgres.Nilai = 100;
            int skorMaks = _level.HitungSkorMaksimal();

            // [K6 Event - Class: PengelolaProgres] Simpan progres & picu event LevelSelesai
            _pengelolaProgres.SelesaikanLevel(_level, _skorSesi, skorMaks, _benarSesi, _salahSesi);

            Hide();
            using var formHasil = new FormHasil(_level, _skorSesi, skorMaks, _benarSesi, _salahSesi);
            DialogResult hasil = formHasil.ShowDialog(this);
            MintaUlangiKuis = (hasil == DialogResult.Retry);
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
