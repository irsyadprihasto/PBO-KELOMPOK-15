using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1 Enkapsulasi - Class: TebakAudio]
    /// [K2 Pewarisan - Class: TebakAudio : Tantangan]
    /// [K3 Polimorfisme - Class: TebakAudio]
    /// [K5 Exception - Class: JawabanTidakValidException]
    /// [K7 Logika Murni - Class: TebakAudio (proyek Logika)]
    /// Jenis tantangan tebak kata berdasarkan audio pengucapan yang mewarisi Tantangan.
    ///
    /// Alur data:
    /// - Dibuat di KatalogLevel dengan path audio wajib dan opsi pilihan (atau isian jika opsi kosong).
    /// - Di FormBelajar, gambar disembunyikan sebelum menjawab agar tidak membocorkan jawaban.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class TebakAudio : Tantangan
    {
        // [K1 Enkapsulasi - Class: TebakAudio] Field disimpan private readonly agar konsisten selama sesi kuis.
        private readonly string _pathAudio;
        private readonly string _jawabanBenar;
        private readonly List<string> _pilihan;

        // [K3 Polimorfisme - Class: TebakAudio] Override property virtual PathAudio dari Tantangan agar mengembalikan _pathAudio khusus soal ini.
        public override string? PathAudio => _pathAudio;
        public string JawabanBenar => _jawabanBenar;
        public IReadOnlyList<string> Pilihan => _pilihan.AsReadOnly();

        /// <summary>
        /// [K2] Memanggil konstruktor induk Tantangan (: base(...)) dan memvalidasi pathAudio serta jawabanBenar.
        /// </summary>
        public TebakAudio(string id, string pertanyaan, int skor, string penjelasan,
                          string pathAudio, string jawabanBenar,
                          IEnumerable<string>? pilihan = null,
                          Kosakata? kosakataTerkait = null, string? pathGambar = null)
            : base(id, pertanyaan, skor, penjelasan, kosakataTerkait, pathGambar)
        {
            if (string.IsNullOrWhiteSpace(pathAudio))
                throw new ArgumentException("Path audio tidak boleh kosong untuk soal TebakAudio.", nameof(pathAudio));

            if (string.IsNullOrWhiteSpace(jawabanBenar))
                throw new ArgumentException("Jawaban benar tidak boleh kosong.", nameof(jawabanBenar));

            _pathAudio = pathAudio.Trim();
            _jawabanBenar = jawabanBenar.Trim();
            _pilihan = pilihan == null
                ? new List<string>()
                : pilihan.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p.Trim()).ToList();

            if (_pilihan.Count > 0 && !_pilihan.Any(p => string.Equals(p, _jawabanBenar, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Jawaban benar harus ada di dalam daftar pilihan audio.", nameof(pilihan));
        }

        /// <summary>
        /// [K3] Override polimorfik dari Tantangan.PutarAudio(): langsung memutar _pathAudio
        /// melalui AudioPemutar.Putar() dengan fallback teks _jawabanBenar.
        /// </summary>
        public override bool PutarAudio()
        {
            return AudioPemutar.Putar(_pathAudio, _jawabanBenar);
        }

        /// <summary>
        /// [K3][K5] Override polimorfik dari Tantangan.PeriksaJawaban().
        /// Memvalidasi input tidak kosong dan mengandung huruf; jika tidak valid melempar JawabanTidakValidException.
        /// </summary>
        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Dengarkan audio lalu pilih atau ketik kata yang tepat ya!");

            string bersih = jawaban.Trim();
            if (!bersih.Any(char.IsLetter))
                throw new JawabanTidakValidException("Jawaban harus berupa kata Bahasa Inggris yang valid.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// [K3] Override polimorfik untuk mengembalikan kunci jawaban tebak audio.
        /// </summary>
        public override string GetJawabanBenar() => _jawabanBenar;

        /// <summary>
        /// [K3] Override ToString() dengan menyertakan nama file audio.
        /// </summary>
        public override string ToString() =>
            $"[TebakAudio] {base.ToString()} (Audio: {Path.GetFileName(_pathAudio)})";
    }
}
