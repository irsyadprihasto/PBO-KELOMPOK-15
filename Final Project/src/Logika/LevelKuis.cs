using System;
using System.Collections.Generic;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K1][K2][K3][K7] Mengatur kumpulan soal (Tantangan) berdasarkan kelas dan level kuis.
    /// Menerapkan komposisi (memiliki List&lt;Tantangan&gt;) dan enkapsulasi.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class LevelKuis
    {
        private int _nomorLevel;
        private string _kelas = string.Empty;
        private string _namaTema = string.Empty;
        private readonly List<Tantangan> _daftarTantangan = new List<Tantangan>();

        public int NomorLevel
        {
            get => _nomorLevel;
            private set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(NomorLevel), "Nomor level harus minimal 1.");
                _nomorLevel = value;
            }
        }

        public string Kelas
        {
            get => _kelas;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kelas tidak boleh kosong.", nameof(Kelas));
                _kelas = value.Trim();
            }
        }

        public string NamaTema
        {
            get => _namaTema;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama tema tidak boleh kosong.", nameof(NamaTema));
                _namaTema = value.Trim();
            }
        }

        public string DeskripsiSingkat { get; private set; }
        public bool SedangBerjalan { get; private set; }
        public bool SudahSelesai { get; private set; }

        public IReadOnlyList<Tantangan> DaftarTantangan => _daftarTantangan.AsReadOnly();

        public LevelKuis(int nomorLevel, string kelas, string namaTema, string? deskripsiSingkat = null)
        {
            NomorLevel = nomorLevel;
            Kelas = kelas;
            NamaTema = namaTema;
            DeskripsiSingkat = string.IsNullOrWhiteSpace(deskripsiSingkat)
                ? $"Belajar kosakata tema {NamaTema}"
                : deskripsiSingkat.Trim();
        }

        public void TambahTantangan(Tantangan tantangan)
        {
            if (tantangan == null)
                throw new ArgumentNullException(nameof(tantangan));

            _daftarTantangan.Add(tantangan);
        }

        public void MulaiLevel()
        {
            if (_daftarTantangan.Count == 0)
                throw new InvalidOperationException("Level belum memiliki soal untuk dimulai.");

            SedangBerjalan = true;
            SudahSelesai = false;
        }

        public void SelesaiLevel()
        {
            SedangBerjalan = false;
            SudahSelesai = true;
        }

        public int HitungSkorMaksimal() => _daftarTantangan.Sum(t => t.Skor);

        public override string ToString() =>
            $"Level {NomorLevel:D2} - {NamaTema} ({Kelas}, {_daftarTantangan.Count} soal)";
    }
}
