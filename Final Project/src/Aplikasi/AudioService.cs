using System;
using System.Reflection;
using System.Threading.Tasks;

namespace Aplikasi
{
    /// <summary>
    /// Layanan suara cadangan berbasis Windows SAPI.SpVoice (tanpa pustaka eksternal).
    /// Digunakan otomatis ketika file WAV belum tersedia untuk kata tertentu.
    /// </summary>
    public static class AudioService
    {
        private static readonly object _kunci = new object();

        public static void UcapkanTeks(string teks)
        {
            if (string.IsNullOrWhiteSpace(teks) || !OperatingSystem.IsWindows())
                return;

            Task.Run(() =>
            {
                lock (_kunci)
                {
                    try
                    {
                        Type? tipeSapi = Type.GetTypeFromProgID("SAPI.SpVoice");
                        if (tipeSapi == null)
                            return;

                        object? suara = Activator.CreateInstance(tipeSapi);
                        if (suara == null)
                            return;

                        // Rate = -1 agar pelafalan cukup jelas dan tidak terlalu cepat untuk siswa SD.
                        tipeSapi.InvokeMember("Rate", BindingFlags.SetProperty, null, suara, new object[] { -1 });
                        tipeSapi.InvokeMember("Speak", BindingFlags.InvokeMethod, null, suara, new object[] { teks, 1 });
                    }
                    catch
                    {
                        // Abaikan secara aman jika layanan SAPI tidak aktif di sistem.
                    }
                }
            });
        }
    }
}
