using System;

namespace Logika
{
    /// <summary>
    /// [K5 Exception - Class: JawabanTidakValidException : Exception]
    /// [K7 Logika Murni - Class: JawabanTidakValidException (proyek Logika)]
    /// Custom exception turunan System.Exception untuk menangani input jawaban
    /// yang kosong, tidak mengandung huruf, atau tidak sesuai opsi pada kuis.
    ///
    /// Alur penggunaan:
    /// - Dilempar (throw) oleh PilihanGanda, IsianKata, dan TebakAudio di method PeriksaJawaban().
    /// - Ditangkap (catch) oleh FormBelajar.PeriksaJawabanPengguna() agar siswa mendapat
    ///   pesan peringatan tanpa kehilangan kesempatan menjawab.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class JawabanTidakValidException : Exception
    {
        /// <summary>
        /// Konstruktor default dengan pesan kesalahan standar.
        /// </summary>
        public JawabanTidakValidException()
            : base("Jawaban tidak valid atau masih kosong.")
        {
        }

        /// <summary>
        /// Konstruktor dengan pesan kesalahan khusus (paling sering dipakai di PeriksaJawaban).
        /// </summary>
        public JawabanTidakValidException(string message)
            : base(message)
        {
        }

        /// <summary>
        /// Konstruktor dengan pesan kesalahan dan innerException untuk membungkus exception lain.
        /// </summary>
        public JawabanTidakValidException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
