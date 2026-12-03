using System;

namespace Logika
{
    public class SkorBerubahEventArgs : EventArgs
    {
        public int SkorTerbaru { get; }
        public int JumlahBenar { get; }
        public int JumlahSalah { get; }
        public bool JawabanTerakhirBenar { get; }

        public SkorBerubahEventArgs(int skorTerbaru, int jumlahBenar, int jumlahSalah, bool jawabanTerakhirBenar)
        {
            SkorTerbaru = skorTerbaru;
            JumlahBenar = jumlahBenar;
            JumlahSalah = jumlahSalah;
            JawabanTerakhirBenar = jawabanTerakhirBenar;
        }
    }

    public class LevelSelesaiEventArgs : EventArgs
    {
        public LevelKuis Level { get; }
        public int SkorSesi { get; }
        public int SkorMaksimal { get; }
        public int Benar { get; }
        public int Salah { get; }
        public int Bintang { get; }

        public LevelSelesaiEventArgs(LevelKuis level, int skorSesi, int skorMaksimal,
                                     int benar, int salah, int bintang)
        {
            Level = level;
            SkorSesi = skorSesi;
            SkorMaksimal = skorMaksimal;
            Benar = benar;
            Salah = salah;
            Bintang = bintang;
        }
    }

    /// <summary>
    /// [K1][K4][K5][K6][K7] Mengelola hasil kuis, pembaruan progres belajar, event,
    /// serta persistensi melalui Dependency Injection IPenyimpananProgres.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class PengelolaProgres
    {
        private readonly IPenyimpananProgres _penyimpanan;

        public ProgresBelajar Progres { get; private set; }
        public bool DataSebelumnyaDitemukan { get; private set; }

        /// <summary>
        /// [K6] Event dipicu setiap kali skor atau jumlah benar/salah berubah.
        /// </summary>
        public event EventHandler<SkorBerubahEventArgs>? SkorBerubah;

        /// <summary>
        /// [K6] Event dipicu ketika sebuah level kuis selesai dikerjakan.
        /// </summary>
        public event EventHandler<LevelSelesaiEventArgs>? LevelSelesai;

        /// <summary>
        /// [K4] Dependency Injection: menerima abstraksi IPenyimpananProgres dari luar.
        /// </summary>
        public PengelolaProgres(IPenyimpananProgres penyimpanan)
        {
            _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
            Progres = new ProgresBelajar();
        }

        public void PilihKelas(string kelas)
        {
            Progres.AturKelas(kelas);
        }

        public void PerbaruiProgres(int tambahanSkor, bool jawabanBenar)
        {
            Progres.PerbaruiSkor(tambahanSkor, jawabanBenar);
            SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(
                Progres.Skor, Progres.JumlahBenar, Progres.JumlahSalah, jawabanBenar));
        }

        public void SelesaikanLevel(LevelKuis level, int skorSesi, int skorMaksimal, int benar, int salah)
        {
            if (level == null)
                throw new ArgumentNullException(nameof(level));

            level.SelesaiLevel();
            Progres.CatatLevelSelesai(level.Kelas, level.NomorLevel, level.NamaTema,
                                      skorSesi, skorMaksimal, benar, salah);
            SimpanProgres();

            int persentase = skorMaksimal > 0 ? (int)Math.Round((skorSesi * 100.0) / skorMaksimal) : 0;
            int bintang = RiwayatSesi.HitungBintang(persentase);

            LevelSelesai?.Invoke(this, new LevelSelesaiEventArgs(
                level, skorSesi, skorMaksimal, benar, salah, bintang));
        }

        public void SimpanProgres()
        {
            _penyimpanan.Simpan(Progres);
        }

        /// <summary>
        /// [K5] Memuat progres dari IPenyimpananProgres dan menangani ProgresTidakDitemukanException
        /// apabila pengguna belum pernah menyimpan progres sebelumnya.
        /// </summary>
        public void MuatProgres()
        {
            try
            {
                Progres = _penyimpanan.Muat();
                DataSebelumnyaDitemukan = true;
            }
            catch (ProgresTidakDitemukanException)
            {
                Progres = new ProgresBelajar();
                DataSebelumnyaDitemukan = false;
            }
        }

        public void ResetProgres()
        {
            Progres.ResetProgres();
            SimpanProgres();
        }
    }
}
