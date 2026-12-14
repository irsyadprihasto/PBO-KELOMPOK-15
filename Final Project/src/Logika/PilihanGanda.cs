using System;
using System.Collections.Generic;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1 Enkapsulasi - Class: PilihanGanda]
    /// [K2 Pewarisan - Class: PilihanGanda : Tantangan]
    /// [K3 Polimorfisme - Class: PilihanGanda]
    /// [K5 Exception - Class: JawabanTidakValidException]
    /// [K7 Logika Murni - Class: PilihanGanda (proyek Logika)]
    /// Jenis tantangan pilihan ganda yang mewarisi Tantangan dan menggunakan data Kosakata.
    ///
    /// Alur data:
    /// - Dibuat di KatalogLevel dengan daftar opsi dan kunci jawaban.
    /// - Ditampilkan di FormBelajar sebagai 4 tombol opsi (A, B, C, D).
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class PilihanGanda : Tantangan
    {
        // [K1 Enkapsulasi - Class: PilihanGanda] Daftar pilihan dan kunci jawaban disimpan private readonly
        // agar tidak bisa diubah sembarangan dari luar kelas.
        private readonly List<string> _pilihan;
        private readonly string _jawabanBenar;

        // [K1 Enkapsulasi - Class: PilihanGanda] Ekspos daftar pilihan sebagai IReadOnlyList agar pemanggil (FormBelajar)
        // hanya bisa membaca opsi tanpa bisa menambah/menghapus isi list.
        public IReadOnlyList<string> Pilihan => _pilihan.AsReadOnly();
        public string JawabanBenar => _jawabanBenar;

        /// <summary>
        /// [K2] Memanggil konstruktor induk Tantangan (: base(...)) lalu memvalidasi
        /// minimal 2 opsi dan memastikan jawabanBenar ada di dalam daftar pilihan.
        /// </summary>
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

        /// <summary>
        /// [K3][K5] Override polimorfik dari Tantangan.PeriksaJawaban().
        /// Melempar JawabanTidakValidException jika input kosong atau bukan bagian dari opsi,
        /// lalu membandingkan jawaban secara case-insensitive.
        /// </summary>
        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Silakan pilih salah satu jawaban terlebih dahulu ya!");

            string bersih = jawaban.Trim();
            if (!_pilihan.Any(p => string.Equals(p, bersih, StringComparison.OrdinalIgnoreCase)))
                throw new JawabanTidakValidException("Pilihan jawaban tidak ditemukan pada opsi soal ini.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// [K3] Override polimorfik untuk mengembalikan kunci jawaban pilihan ganda.
        /// </summary>
        public override string GetJawabanBenar() => _jawabanBenar;

        /// <summary>
        /// [K3] Override ToString() dengan memanggil base.ToString() dan menambahkan jumlah pilihan.
        /// </summary>
        public override string ToString() =>
            $"[PilihanGanda] {base.ToString()} ({_pilihan.Count} pilihan)";
    }
}
