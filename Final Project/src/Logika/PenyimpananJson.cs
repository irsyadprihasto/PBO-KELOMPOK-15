using System.Text.Json;

namespace Logika;

public class PenyimpananJson : IPenyimpananProgres
{
    private readonly string _jalur;
    private readonly JsonSerializerOptions _opsiJson = new() { WriteIndented = true };

    public string PathFile => _jalur;

    public PenyimpananJson()
        : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "VocaPlay", "progres.json"))
    {
    }

    public PenyimpananJson(string pathFile)
    {
        if (string.IsNullOrWhiteSpace(pathFile))
            throw new ArgumentException("Path file JSON tidak boleh kosong.", nameof(pathFile));

        _jalur = pathFile.Trim();
        var folder = Path.GetDirectoryName(_jalur);
        if (!string.IsNullOrEmpty(folder))
            Directory.CreateDirectory(folder);
    }

    public void Simpan(ProgresBelajar progres) => throw new NotImplementedException();
    public ProgresBelajar Muat() => throw new NotImplementedException();
    public bool AdaData() => false;
    public void Hapus() { }
}