namespace Logika;

public class PenyimpananMemori : IPenyimpananProgres
{
    private ProgresBelajar? _dataProgres;

    public PenyimpananMemori() : this(null)
    {
    }

    public PenyimpananMemori(ProgresBelajar? dataAwal)
    {
        _dataProgres = dataAwal;
    }

    public void Simpan(ProgresBelajar progres)
    {
        if (progres == null)
            throw new ArgumentNullException(nameof(progres));
        _dataProgres = progres;
    }

    public ProgresBelajar Muat()
    {
        return _dataProgres
            ?? throw new ProgresTidakDitemukanException("Belum ada data progres tersimpan di memori.");
    }

    public bool AdaData() => _dataProgres != null;

    public void Hapus() => _dataProgres = null;
}
