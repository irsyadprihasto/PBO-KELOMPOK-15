using System;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1 Enkapsulasi - Class: IsianKata]
    /// [K2 Pewarisan - Class: IsianKata : Tantangan]
    /// [K3 Polimorfisme - Class: IsianKata]
    /// [K5 Exception - Class: JawabanTidakValidException]
    /// [K7 Logika Murni - Class: IsianKata (proyek Logika)]
    /// Jenis tantangan isian kata (melengkapi/menulis kata) yang mewarisi Tantangan dengan validasi input ketat.
    ///
    /// Alur data:
    /// - Dibuat di KatalogLevel dengan kunci jawaban dan opsional PetunjukHuruf (misal "A _ _ L E").
    /// - Ditampilkan di FormBelajar menggunakan TextBox input (_panelIsian).
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class IsianKata : Tantangan
    {
        // [K1 Enkapsulasi - Class: IsianKata] Kunci jawaban disimpan private readonly agar aman dari modifikasi luar.
        private readonly string _jawabanBenar;

        public string JawabanBenar => _jawabanBenar;

        // [K1 Enkapsulasi - Class: IsianKata] Petunjuk huruf hanya bisa di-set melalui konstruktor (private set).
        public string? PetunjukHuruf { get; private set; }

        /// <summary>
        /// [K2] Memanggil konstruktor induk Tantangan (: base(...)) dan memvalidasi jawabanBenar.
        /// </summary>
        public IsianKata(string id, string pertanyaan, int skor, string penjelasan,
                         string jawabanBenar, Kosakata? kosakataTerkait = null,
                         string? petunjukHuruf = null, string? pathGambar = null)
            : base(id, pertanyaan, skor, penjelasan, kosakataTerkait, pathGambar)
        {
            if (string.IsNullOrWhiteSpace(jawabanBenar))
                throw new ArgumentException("Jawaban benar tidak boleh kosong.", nameof(jawabanBenar));

            _jawabanBenar = jawabanBenar.Trim();
            PetunjukHuruf = string.IsNullOrWhiteSpace(petunjukHuruf) ? null : petunjukHuruf.Trim();
        }

        /// <summary>
        /// [K3][K5] Override polimorfik dari Tantangan.PeriksaJawaban().
        /// Memvalidasi agar input tidak kosong dan wajib mengandung huruf (char.IsLetter)
        /// sebelum dicocokkan secara case-insensitive. Jika tidak valid, melempar JawabanTidakValidException
        /// agar ditangkap oleh FormBelajar tanpa mengurangi kesempatan siswa.
        /// </summary>
        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Isi jawaban katamu terlebih dahulu ya!");

            string bersih = jawaban.Trim();

            // [K5] Validasi input: harus mengandung huruf (bukan hanya angka/simbol).
            if (!bersih.Any(char.IsLetter))
                throw new JawabanTidakValidException("Jawaban harus berupa huruf atau kata Bahasa Inggris.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// [K3] Override polimorfik untuk mengembalikan kunci jawaban isian kata.
        /// </summary>
        public override string GetJawabanBenar() => _jawabanBenar;

        /// <summary>
        /// [K3] Override ToString() dengan label [IsianKata].
        /// </summary>
        public override string ToString() => $"[IsianKata] {base.ToString()}";
    }
}
