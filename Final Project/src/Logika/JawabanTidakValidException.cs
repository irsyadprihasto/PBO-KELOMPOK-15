using System;

namespace Logika
{
    /// <summary>
    /// [K5][K7] Custom exception untuk menangani input jawaban yang kosong,
    /// tidak valid, atau tidak sesuai format pada kuis.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public class JawabanTidakValidException : Exception
    {
        public JawabanTidakValidException()
            : base("Jawaban tidak valid atau masih kosong.")
        {
        }

        public JawabanTidakValidException(string message)
            : base(message)
        {
        }

        public JawabanTidakValidException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
