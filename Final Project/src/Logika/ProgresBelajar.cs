using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace Logika
{
    /// <summary>
    /// [K1][K7] Catatan satu sesi latihan yang telah diselesaikan untuk fitur Riwayat Latihan.
    /// </summary>
    public class RiwayatSesi
    {
        public string Kelas { get; private set; }
        public int NomorLevel { get; private set; }
        public string NamaTema { get; private set; }
        public int Skor { get; private set; }
        public int SkorMaksimal { get; private set; }
        public int Benar { get; private set; }
        public int Salah { get; private set; }
        public DateTime WaktuSelesai { get; private set; }

        [JsonConstructor]
        public RiwayatSesi(string kelas, int nomorLevel, string namaTema,
                           int skor, int skorMaksimal, int benar, int salah, DateTime waktuSelesai)
        {
            Kelas = string.IsNullOrWhiteSpace(kelas) ? "Kelas 1" : kelas.Trim();
            NomorLevel = Math.Max(1, nomorLevel);
            NamaTema = string.IsNullOrWhiteSpace(namaTema) ? "Umum" : namaTema.Trim();
            Skor = Math.Max(0, skor);
            SkorMaksimal = Math.Max(1, skorMaksimal);
            Benar = Math.Max(0, benar);
            Salah = Math.Max(0, salah);
            WaktuSelesai = waktuSelesai;
        }

        [JsonIgnore]
        public int Persentase => (int)Math.Round((Skor * 100.0) / SkorMaksimal);

        [JsonIgnore]
        public int Bintang => HitungBintang(Persentase);

        public static int HitungBintang(int persentase)
        {
            if (persentase >= 80) return 3;
            if (persentase >= 50) return 2;
            if (persentase > 0) return 1;
            return 0;
        }

        public override string ToString() =>
            $"{WaktuSelesai:dd/MM HH:mm} | {Kelas} Lv.{NomorLevel:D2} ({NamaTema}) | Skor {Skor}/{SkorMaksimal} ({Persentase}%)";
    }

    /// <summary>
    /// [K1][K7] Menyimpan skor, jumlah jawaban benar dan salah, level terakhir,
    /// serta riwayat progres belajar pengguna.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class ProgresBelajar
    {
        private string _kelas = "Kelas 1";
        private int _skor;
        private int _jumlahBenar;
        private int _jumlahSalah;
        private int _levelTerakhir;

        [JsonInclude]
        public string Kelas
        {
            get => _kelas;
            private set => _kelas = string.IsNullOrWhiteSpace(value) ? "Kelas 1" : value.Trim();
        }

        [JsonInclude]
        public int Skor
        {
            get => _skor;
            private set => _skor = Math.Max(0, value);
        }

        [JsonInclude]
        public int JumlahBenar
        {
            get => _jumlahBenar;
            private set => _jumlahBenar = Math.Max(0, value);
        }

        [JsonInclude]
        public int JumlahSalah
        {
            get => _jumlahSalah;
            private set => _jumlahSalah = Math.Max(0, value);
        }

        [JsonInclude]
        public int LevelTerakhir
        {
            get => _levelTerakhir;
            private set => _levelTerakhir = Math.Max(0, value);
        }

        [JsonInclude]
        public Dictionary<string, int> PersentaseTerbaikPerLevel { get; private set; }

        [JsonInclude]
        public List<RiwayatSesi> Riwayat { get; private set; }

        public ProgresBelajar() : this("Kelas 1")
        {
        }

        public ProgresBelajar(string kelas)
        {
            Kelas = kelas;
            PersentaseTerbaikPerLevel = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Riwayat = new List<RiwayatSesi>();
        }

        [JsonConstructor]
        public ProgresBelajar(string kelas, int skor, int jumlahBenar, int jumlahSalah,
                              int levelTerakhir, Dictionary<string, int>? persentaseTerbaikPerLevel,
                              List<RiwayatSesi>? riwayat)
        {
            Kelas = kelas;
            Skor = skor;
            JumlahBenar = jumlahBenar;
            JumlahSalah = jumlahSalah;
            LevelTerakhir = levelTerakhir;
            PersentaseTerbaikPerLevel = persentaseTerbaikPerLevel != null
                ? new Dictionary<string, int>(persentaseTerbaikPerLevel, StringComparer.OrdinalIgnoreCase)
                : new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Riwayat = riwayat != null ? new List<RiwayatSesi>(riwayat) : new List<RiwayatSesi>();
        }

        public void AturKelas(string kelas)
        {
            if (string.IsNullOrWhiteSpace(kelas))
                throw new ArgumentException("Kelas tidak boleh kosong.", nameof(kelas));
            Kelas = kelas;
        }

        public void PerbaruiSkor(int tambahanSkor, bool benar)
        {
            if (tambahanSkor < 0)
                throw new ArgumentOutOfRangeException(nameof(tambahanSkor), "Tambahan skor tidak boleh negatif.");

            if (benar)
            {
                Skor += tambahanSkor;
                JumlahBenar++;
            }
            else
            {
                JumlahSalah++;
            }
        }

        public void CatatLevelSelesai(string kelas, int nomorLevel, string namaTema,
                                      int skorSesi, int skorMaksimal, int benar, int salah)
        {
            AturKelas(kelas);
            if (nomorLevel > LevelTerakhir)
                LevelTerakhir = nomorLevel;

            var sesi = new RiwayatSesi(kelas, nomorLevel, namaTema, skorSesi, skorMaksimal, benar, salah, DateTime.Now);
            Riwayat.Add(sesi);

            string kunci = BuatKunciLevel(kelas, nomorLevel);
            if (!PersentaseTerbaikPerLevel.TryGetValue(kunci, out int terbaikLama) || sesi.Persentase > terbaikLama)
            {
                PersentaseTerbaikPerLevel[kunci] = sesi.Persentase;
            }
        }

        public int? AmbilPersentaseTerbaik(string kelas, int nomorLevel)
        {
            string kunci = BuatKunciLevel(kelas, nomorLevel);
            return PersentaseTerbaikPerLevel.TryGetValue(kunci, out int nilai) ? nilai : null;
        }

        public int AmbilBintangTerbaik(string kelas, int nomorLevel)
        {
            int? persen = AmbilPersentaseTerbaik(kelas, nomorLevel);
            return persen.HasValue ? RiwayatSesi.HitungBintang(persen.Value) : 0;
        }

        public int HitungLevelSelesaiDiKelas(string kelas)
        {
            string prefix = kelas.Trim() + "|";
            return PersentaseTerbaikPerLevel.Keys.Count(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<RiwayatSesi> DapatkanRiwayatTerbaru() =>
            Riwayat.OrderByDescending(r => r.WaktuSelesai).ToList().AsReadOnly();

        public void ResetProgres()
        {
            Skor = 0;
            JumlahBenar = 0;
            JumlahSalah = 0;
            LevelTerakhir = 0;
            PersentaseTerbaikPerLevel.Clear();
            Riwayat.Clear();
        }

        private static string BuatKunciLevel(string kelas, int nomorLevel) =>
            $"{kelas.Trim()}|{nomorLevel}";

        public override string ToString() =>
            $"{Kelas} | Total Skor: {Skor} | Benar: {JumlahBenar} | Salah: {JumlahSalah} | Level Terakhir: {LevelTerakhir}";
    }
}
