using System;
using System.Windows.Forms;
using Logika;

namespace Aplikasi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Hubungkan fallback suara pengucapan bahasa Inggris apabila file WAV belum tersedia.
            AudioPemutar.HandlerTeksFallback = AudioService.UcapkanTeks;

            // [K4][K5] Menggunakan IDisposable + using pada PenyimpananJson
            // serta Dependency Injection ke PengelolaProgres.
            using var penyimpanan = new PenyimpananJson();
            var pengelolaProgres = new PengelolaProgres(penyimpanan);
            pengelolaProgres.MuatProgres();

            Application.Run(new FormAwal(pengelolaProgres));
        }
    }
}
