using System;

namespace Logika
{
    /// <summary>
    /// [K1 Enkapsulasi - Class: Tantangan]
    /// [K2 Komposisi &amp; Pewarisan - Class: Tantangan, Kosakata, PilihanGanda, IsianKata, TebakAudio]
    /// [K3 Polimorfisme - Class: Tantangan, PilihanGanda, IsianKata, TebakAudio]
    /// [K4 Abstract Class - Class: Tantangan]
    /// [K7 Logika Murni - Class: Tantangan (proyek Logika)]
    /// Kelas induk abstrak untuk seluruh jenis tantangan kuis di VocaPlay.
    /// Tidak dapat diinstansiasi langsung; setiap turunan (PilihanGanda, IsianKata, TebakAudio)
    /// wajib meng-override PeriksaJawaban dan GetJawabanBenar.
    ///
    /// Posisi dalam arsitektur:
    /// - [K7 Logika Murni - Class: Tantangan] Berada di proyek Logika (tanpa ketergantungan Windows Forms).
    /// - Diisi oleh KatalogLevel, disimpan dalam LevelKuis.DaftarTantangan, dan ditampilkan
    ///   secara polimorfik oleh FormBelajar.
    /// Bagian tugas: Muhammad Irsyad Prihasto (5025251185).
    /// </summary>
    public abstract class Tantangan
    {
        // [K1 Enkapsulasi - Class: Tantangan] Field dibuat protected agar hanya bisa diakses oleh kelas ini
        // dan kelas turunannya, sementara perubahan nilai tetap melewati validasi di property setter.
        protected string id = string.Empty;
        protected string pertanyaan = string.Empty;
        protected int skor;
        protected string penjelasan = string.Empty;

        /// <summary>
        /// [K1 Enkapsulasi - Class: Tantangan] ID unik soal (misal "K1-L1-S1") dengan validasi tidak boleh kosong.
        /// </summary>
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

        /// <summary>
        /// [K1 Enkapsulasi - Class: Tantangan] Teks pertanyaan yang ditampilkan ke siswa di FormBelajar.
        /// </summary>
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

        /// <summary>
        /// [K1 Enkapsulasi - Class: Tantangan] Bobot poin soal (wajib > 0). Nilainya dijumlahkan ke _skorSesi
        /// dan dikirim ke PengelolaProgres.PerbaruiProgres() saat jawaban benar.
        /// </summary>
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

        /// <summary>
        /// [K1 Enkapsulasi - Class: Tantangan] Umpan balik edukatif yang ditampilkan di panel feedback FormBelajar
        /// setelah siswa menjawab (baik benar maupun salah).
        /// </summary>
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
        /// [K2 Komposisi - Class: Tantangan &amp; Kosakata] Menghubungkan soal dengan objek Kosakata
        /// (Kata, Arti, Fonetik, PathGambar, PathAudio) yang dibuat di KatalogLevel.
        /// </summary>
        public Kosakata? KosakataTerkait { get; protected set; }

        /// <summary>
        /// [K1 Enkapsulasi - Class: Tantangan] Path gambar soal; otomatis mengambil dari KosakataTerkait.PathGambar jika tidak diisi khusus.
        /// </summary>
        public string? PathGambar { get; protected set; }

        /// <summary>
        /// [K3 Polimorfisme (virtual) - Class: Tantangan, TebakAudio] Mengambil path audio dari KosakataTerkait.
        /// Dapat di-override oleh turunan seperti TebakAudio yang punya path audio sendiri.
        /// </summary>
        public virtual string? PathAudio => KosakataTerkait?.PathAudio;

        /// <summary>
        /// Konstruktor protected: hanya dipanggil oleh kelas turunan melalui ": base(...)".
        /// Memastikan seluruh properti tervalidasi sejak objek dibuat.
        /// </summary>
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
        /// [K3][K4] Kontrak polimorfik (abstract): setiap jenis soal wajib mengimplementasikan
        /// cara memeriksa jawaban siswa. Melempar JawabanTidakValidException [K5] jika input kosong/tidak valid.
        /// </summary>
        public abstract bool PeriksaJawaban(string jawaban);

        /// <summary>
        /// [K3][K4] Kontrak polimorfik (abstract): mengembalikan kunci jawaban yang benar
        /// untuk ditampilkan di FormBelajar saat siswa menjawab salah atau untuk pewarnaan tombol.
        /// </summary>
        public abstract string GetJawabanBenar();

        /// <summary>
        /// Mengembalikan teks penjelasan edukatif untuk ditampilkan di panel feedback FormBelajar.
        /// </summary>
        public string DapatkanPenjelasan() => Penjelasan;

        /// <summary>
        /// [K3] Polimorfisme (virtual): memutar audio pengucapan.
        /// Jika ada KosakataTerkait, delegasikan ke Kosakata.PutarAudio(); jika tidak,
        /// gunakan AudioPemutar.Putar() dengan fallback teks dari GetJawabanBenar().
        /// </summary>
        public virtual bool PutarAudio()
        {
            if (KosakataTerkait != null)
                return KosakataTerkait.PutarAudio();

            return AudioPemutar.Putar(PathAudio, GetJawabanBenar());
        }

        /// <summary>
        /// [K3] Override ToString() dari System.Object untuk representasi ringkas soal (dipakai saat debugging/log).
        /// </summary>
        public override string ToString() => $"[{Id}] {Pertanyaan} (Skor: {Skor})";
    }
}
