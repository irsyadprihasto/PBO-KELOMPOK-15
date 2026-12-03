using System;
using System.Collections.Generic;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1][K2][K3][K5] Jenis tantangan pilihan ganda yang mewarisi Tantangan
    /// dan menggunakan data Kosakata.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class PilihanGanda : Tantangan
    {
        private readonly List<string> _pilihan;
        private readonly string _jawabanBenar;

        public IReadOnlyList<string> Pilihan => _pilihan.AsReadOnly();
        public string JawabanBenar => _jawabanBenar;

        public PilihanGanda(string id, string pertanyaan, int skor, string penjelasan,
                            IEnumerable<string> pilihan, string jawabanBenar,
                            Kosakata? kosakataTerkait = null, string? pathGambar = null)
            : base(id, pertanyaan, skor, penjelasan, kosakataTerkait, pathGambar)
        {
            if (pilihan == null)
                throw new ArgumentNullException(nameof(pilihan));

            _pilihan = pilihan
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Trim())
                .ToList();

            if (_pilihan.Count < 2)
                throw new ArgumentException("Pilihan ganda minimal harus memiliki 2 opsi.", nameof(pilihan));

            if (string.IsNullOrWhiteSpace(jawabanBenar))
                throw new ArgumentException("Jawaban benar tidak boleh kosong.", nameof(jawabanBenar));

            _jawabanBenar = jawabanBenar.Trim();

            if (!_pilihan.Any(p => string.Equals(p, _jawabanBenar, StringComparison.OrdinalIgnoreCase)))
                throw new ArgumentException("Jawaban benar harus termasuk dalam daftar pilihan.", nameof(jawabanBenar));
        }

        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Silakan pilih salah satu jawaban terlebih dahulu ya!");

            string bersih = jawaban.Trim();
            if (!_pilihan.Any(p => string.Equals(p, bersih, StringComparison.OrdinalIgnoreCase)))
                throw new JawabanTidakValidException("Pilihan jawaban tidak ditemukan pada opsi soal ini.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        public override string GetJawabanBenar() => _jawabanBenar;

        public override string ToString() =>
            $"[PilihanGanda] {base.ToString()} ({_pilihan.Count} pilihan)";
    }
}
