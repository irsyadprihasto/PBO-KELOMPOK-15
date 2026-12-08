using System;

namespace Logika
{
    /// <summary>
    /// [K1][K2][K3][K4][K7] Kelas induk abstrak untuk seluruh jenis tantangan kuis di VocaPlay.
    /// Tidak dapat diinstansiasi langsung; setiap turunan wajib meng-override PeriksaJawaban
    /// dan GetJawabanBenar.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public abstract class Tantangan
    {
        protected string id = string.Empty;
        protected string pertanyaan = string.Empty;
        protected int skor;
        protected string penjelasan = string.Empty;

        public string Id
        {
            get => id;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("ID tantangan tidak boleh kosong.", nameof(Id));
                id = value.Trim();
            }
        }

        public string Pertanyaan
        {
            get => pertanyaan;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Pertanyaan tidak boleh kosong.", nameof(Pertanyaan));
                pertanyaan = value.Trim();
            }
        }

        public int Skor
        {
            get => skor;
            protected set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(Skor), "Skor soal harus lebih besar dari 0.");
                skor = value;
            }
        }

        public string Penjelasan
        {
            get => penjelasan;
            protected set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Penjelasan edukatif tidak boleh kosong.", nameof(Penjelasan));
                penjelasan = value.Trim();
            }
        }

        /// <summary>
        /// [K2] Relasi komposisi/asosiasi dengan data Kosakata (jika tantangan membahas kosakata tertentu).
        /// </summary>
        public Kosakata? KosakataTerkait { get; protected set; }

        public string? PathGambar { get; protected set; }
        public virtual string? PathAudio => KosakataTerkait?.PathAudio;

        protected Tantangan(string id, string pertanyaan, int skor, string penjelasan,
                            Kosakata? kosakataTerkait = null, string? pathGambar = null)
        {
            Id = id;
            Pertanyaan = pertanyaan;
            Skor = skor;
            Penjelasan = penjelasan;
            KosakataTerkait = kosakataTerkait;
            PathGambar = !string.IsNullOrWhiteSpace(pathGambar)
                ? pathGambar.Trim()
                : kosakataTerkait?.PathGambar;
        }

        /// <summary>
        /// [K3][K4] Kontrak polimorfik untuk memeriksa jawaban pengguna.
        /// Melempar JawabanTidakValidException jika input kosong atau tidak valid.
        /// </summary>
        public abstract bool PeriksaJawaban(string jawaban);

        /// <summary>
        /// [K3][K4] Mengembalikan kunci jawaban yang benar.
        /// </summary>
        public abstract string GetJawabanBenar();

        public string DapatkanPenjelasan() => Penjelasan;

        public virtual bool PutarAudio()
        {
            if (KosakataTerkait != null)
                return KosakataTerkait.PutarAudio();

            return AudioPemutar.Putar(PathAudio, GetJawabanBenar());
        }

        public override string ToString() => $"[{Id}] {Pertanyaan} (Skor: {Skor})";
    }
}
