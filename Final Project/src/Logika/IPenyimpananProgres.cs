namespace Logika;

public interface IPenyimpananProgres
{
    void Simpan(ProgresBelajar progres);
    ProgresBelajar Muat();
    bool AdaData();
    void Hapus();
}
