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

    public void Simpan(ProgresBelajar progres)
    {
        if (progres == null)
            throw new ArgumentNullException(nameof(progres));

        File.WriteAllText(_jalur, JsonSerializer.Serialize(progres, _opsiJson));
    }

    public ProgresBelajar Muat()
    {
        if (!File.Exists(_jalur))
            throw new ProgresTidakDitemukanException($"File progres tidak ditemukan di '{_jalur}'.");

        try
        {
            return JsonSerializer.Deserialize<ProgresBelajar>(File.ReadAllText(_jalur), _opsiJson)
                ?? throw new ProgresTidakDitemukanException("Data progres tidak dapat dibaca.");
        }
        catch (Exception e) when (e is IOException or JsonException)
        {
            throw new ProgresTidakDitemukanException("Format file progres JSON tidak valid.", e);
        }
    }
    public bool AdaData() => false;
    public void Hapus() { }
}