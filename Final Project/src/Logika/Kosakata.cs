using System;

namespace Logika
{
    /// <summary>
    /// [K1][K7] Menyimpan informasi kosakata Bahasa Inggris: kata, arti, cara pengucapan (fonetik),
    /// serta referensi gambar dan audio jika tersedia.
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public class Kosakata
    {
        private string _kata = string.Empty;
        private string _arti = string.Empty;

        public string Kata
        {
            get => _kata;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Kata Bahasa Inggris tidak boleh kosong.", nameof(Kata));
                _kata = value.Trim();
            }
        }

        public string Arti
        {
            get => _arti;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Arti kata tidak boleh kosong.", nameof(Arti));
                _arti = value.Trim();
            }
        }

        public string? PathGambar { get; private set; }
        public string? PathAudio { get; private set; }
        public string? Fonetik { get; private set; }

        public Kosakata(string kata, string arti, string? pathGambar = null,
                        string? pathAudio = null, string? fonetik = null)
        {
            Kata = kata;
            Arti = arti;
            PathGambar = string.IsNullOrWhiteSpace(pathGambar) ? null : pathGambar.Trim();
            PathAudio = string.IsNullOrWhiteSpace(pathAudio) ? null : pathAudio.Trim();
            Fonetik = string.IsNullOrWhiteSpace(fonetik) ? null : fonetik.Trim();
        }

        public bool PutarAudio()
        {
            return AudioPemutar.Putar(PathAudio, Kata);
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(Fonetik)
                ? $"{Kata} = {Arti}"
                : $"{Kata} {Fonetik} = {Arti}";
        }
    }
}
