namespace Logika;

public class Kosakata
{
    public string Kata { get; private set; }
    public string Arti { get; private set; }
    public string? PathGambar { get; private set; }
    public string? PathAudio { get; private set; }

    public Kosakata(
        string kata,
        string arti,
        string? pathGambar = null,
        string? pathAudio = null)
    {
        if (string.IsNullOrWhiteSpace(kata))
            throw new ArgumentException("Kata tidak boleh kosong.");

        if (string.IsNullOrWhiteSpace(arti))
            throw new ArgumentException("Arti kata tidak boleh kosong.");

        Kata = kata.Trim();
        Arti = arti.Trim();
        PathGambar = pathGambar;
        PathAudio = pathAudio;
    }

    public override string ToString()
    {
        return $"{Kata} - {Arti}";
    }
}
