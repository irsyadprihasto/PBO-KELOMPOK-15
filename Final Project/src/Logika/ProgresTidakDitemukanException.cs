namespace Logika;

public class ProgresTidakDitemukanException : Exception
{
    public ProgresTidakDitemukanException()
        : base("Data progres belajar tidak ditemukan.")
    {
    }

    public ProgresTidakDitemukanException(string message)
        : base(message)
    {
    }

    public ProgresTidakDitemukanException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
