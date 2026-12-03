using System;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1][K2][K3][K5] Jenis tantangan isian kata (melengkapi/menulis kata)
    /// yang mewarisi Tantangan dengan validasi input ketat.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class IsianKata : Tantangan
    {
        private readonly string _jawabanBenar;

        public string JawabanBenar => _jawabanBenar;
        public string? PetunjukHuruf { get; private set; }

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

        public override bool PeriksaJawaban(string jawaban)
        {
            if (string.IsNullOrWhiteSpace(jawaban))
                throw new JawabanTidakValidException("Isi jawaban katamu terlebih dahulu ya!");

            string bersih = jawaban.Trim();

            // Validasi input: harus mengandung huruf (bukan hanya angka/simbol).
            if (!bersih.Any(char.IsLetter))
                throw new JawabanTidakValidException("Jawaban harus berupa huruf atau kata Bahasa Inggris.");

            return string.Equals(bersih, _jawabanBenar, StringComparison.OrdinalIgnoreCase);
        }

        public override string GetJawabanBenar() => _jawabanBenar;

        public override string ToString() => $"[IsianKata] {base.ToString()}";
    }
}
