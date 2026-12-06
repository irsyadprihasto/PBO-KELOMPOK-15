using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1][K2][K3][K5] Jenis tantangan tebak kata berdasarkan audio pengucapan
    /// yang mewarisi Tantangan.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class TebakAudio : Tantangan
    {
        private readonly string _pathAudio;
        private readonly string _jawabanBenar;
        private readonly List<string> _pilihan;

        public override string? PathAudio => _pathAudio;
        public string JawabanBenar => _jawabanBenar;
        public IReadOnlyList<string> Pilihan => _pilihan.AsReadOnly();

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

        public override bool PutarAudio()
        {
            return AudioPemutar.Putar(_pathAudio, _jawabanBenar);
        }

        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Dengarkan audio lalu pilih atau ketik kata yang tepat ya!");

            string bersih = jawaban.Trim();
            if (!bersih.Any(char.IsLetter))
                throw new JawabanTidakValidException("Jawaban harus berupa kata Bahasa Inggris yang valid.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        public override string GetJawabanBenar() => _jawabanBenar;

        public override string ToString() =>
            $"[TebakAudio] {base.ToString()} (Audio: {Path.GetFileName(_pathAudio)})";
    }
}
