using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Logika
{
    /// <summary>
    /// [K7] Helper pemutar audio WAV berbasis API native Windows (winmm.dll)
    /// tanpa ketergantungan pada Windows Forms.
    /// </summary>
    public static class AudioPemutar
    {
        private const uint SND_ASYNC = 0x0001;
        private const uint SND_NODEFAULT = 0x0002;
        private const uint SND_FILENAME = 0x00020000;

        /// <summary>
        /// Callback opsional (misalnya Text-to-Speech di lapisan Aplikasi) saat file WAV tidak tersedia.
        /// </summary>
        public static Action<string>? HandlerTeksFallback { get; set; }

        [DllImport("winmm.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool PlaySound(string? pszSound, IntPtr hmod, uint fdwSound);

        public static string KePathLengkap(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return string.Empty;

            if (Path.IsPathRooted(path))
                return path;

            string dariBase = Path.Combine(AppContext.BaseDirectory, path);
            if (File.Exists(dariBase))
                return dariBase;

            return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\..", path));
        }

        public static bool AdaFileAudio(string? pathAudio)
        {
            if (string.IsNullOrWhiteSpace(pathAudio))
                return false;

            string lengkap = KePathLengkap(pathAudio);
            if (!File.Exists(lengkap))
                return false;

            // Header WAV minimal 44 byte; file 0 byte diabaikan dengan aman.
            return new FileInfo(lengkap).Length > 44;
        }

        public static bool Putar(string? pathAudio, string? teksFallback = null)
        {
            try
            {
                if (AdaFileAudio(pathAudio) && OperatingSystem.IsWindows())
                {
                    string lengkap = KePathLengkap(pathAudio!);
                    if (PlaySound(lengkap, IntPtr.Zero, SND_FILENAME | SND_ASYNC | SND_NODEFAULT))
                        return true;
                }
            }
            catch
            {
                // Jangan sampai kendala audio membuat aplikasi berhenti.
            }

            if (!string.IsNullOrWhiteSpace(teksFallback) && HandlerTeksFallback != null)
            {
                try
                {
                    HandlerTeksFallback.Invoke(teksFallback);
                    return true;
                }
                catch
                {
                    // Abaikan jika fallback suara tidak tersedia.
                }
            }

            return false;
        }

        public static void Hentikan()
        {
            try
            {
                if (OperatingSystem.IsWindows())
                    PlaySound(null, IntPtr.Zero, 0);
            }
            catch
            {
                // Abaikan error saat menghentikan audio.
            }
        }
    }
}
