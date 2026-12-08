namespace Logika;

public class ProgresBelajar
{
    public int Kelas { get; private set; }
    public int Skor { get; private set; }
    public int JumlahBenar { get; private set; }
    public int JumlahSalah { get; private set; }
    public int LevelTerakhir { get; private set; }

    public ProgresBelajar(int kelas)
    {
        if (kelas < 1 || kelas > 3)
            throw new ArgumentException("Kelas harus berada antara 1 sampai 3.");

        Kelas = kelas;
        Skor = 0;
        JumlahBenar = 0;
        JumlahSalah = 0;
        LevelTerakhir = 0;
    }

    public void CatatJawaban(bool benar, int skorDiperoleh)
    {
        if (skorDiperoleh < 0)
            throw new ArgumentException("Skor tidak boleh negatif.");

        if (benar)
        {
            JumlahBenar++;
            Skor += skorDiperoleh;
        }
        else
        {
            JumlahSalah++;
        }
    }

    public void TandaiLevelSelesai(int nomorLevel)
    {
        if (nomorLevel < 1 || nomorLevel > 3)
            throw new ArgumentException("Level harus berada antara 1 sampai 3.");

        if (nomorLevel > LevelTerakhir)
            LevelTerakhir = nomorLevel;
    }

    public override string ToString()
    {
        return $"Kelas {Kelas} | Skor: {Skor} | Benar: {JumlahBenar} | Salah: {JumlahSalah} | Level terakhir: {LevelTerakhir}";
    }
}
