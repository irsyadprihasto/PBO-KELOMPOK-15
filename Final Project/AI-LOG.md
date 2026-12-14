# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1: Muhammad Irsyad Prihasto (akun GitHub: irsyadprihasto)

### Penggunaan saat penyusunan ide & materi
- **Prompt ringkas:** Membantu menyusun ide pembeda aplikasi pembelajaran kosakata SD kelas 1–3 (VocaPlay), merapikan penyusunan soal latihan (`PilihanGanda`, `IsianKata`, `TebakAudio`), serta meninjau kesesuaian rancangan OOP (K1–K7) di proposal.
- **Bagian yang dipakai:** Struktur alur materi per kelas/level dan contoh kalimat pertanyaan serta penjelasan edukatif soal.
- **Yang diubah:** Pertanyaan, pilihan jawaban, dan penjelasan disesuaikan kembali agar cocok untuk siswa SD kelas 1–3, sementara data wawancara dan persona disusun murni dari hasil wawancara narasumber (N1–N3).

### Penggunaan saat pengembangan kode
- **Prompt ringkas:** Membantu memperbaiki struktur proyek agar sesuai proposal dan pembagian tugas anggota (pemisahan proyek `Logika` murni dan `Aplikasi` Windows Forms, hierarki `Tantangan` beserta `PilihanGanda`, `IsianKata`, `TebakAudio`, `JawabanTidakValidException`, `FormBelajar`, kontrol UI Windows Forms, serta skrip bantu generator gambar PNG kosakata).
- **Bagian yang dipakai:** Kerangka kelas `Tantangan`, `PilihanGanda`, `IsianKata`, `TebakAudio`, `JawabanTidakValidException`, `FormBelajar`, helper tema/kontrol UI, serta verifikasi kriteria K1–K7.
- **Yang diubah:** Menyesuaikan pembagian kelas dan file sesuai tugas masing-masing anggota pada proposal, mengatur ukuran font isi minimal 14 pt untuk layar 1366×768, mengganti aset gambar/audio sesuai kebutuhan aplikasi, dan meninjau ulang seluruh alur kode agar siap dijelaskan saat ujian lisan.

### Penggunaan saat dokumentasi & pengujian akhir
- **Tujuan:** Memastikan pembagian tugas sesuai proposal, menambahkan komentar dokumentasi kriteria K1–K7 beserta nama class pada kode bagian Anggota 1, menelusuri alur pemanggilan audio/TTS, serta menyusun dokumentasi teknis untuk Laporan Akhir dan pengujian manual.
- **Prompt (ringkas):**
  1. Meminta pengecekan pemerataan pembagian tugas kelompok dan penyesuaiannya dengan proposal.
  2. Meminta penambahan komentar detail (kriteria K1–K7, nama class terkait, serta alur asal dan tujuan data) pada `Tantangan.cs`, `PilihanGanda.cs`, `IsianKata.cs`, `TebakAudio.cs`, `JawabanTidakValidException.cs`, dan `FormBelajar.cs`.
  3. Menanyakan letak pemanggilan Text-to-Speech (TTS) di `FormBelajar.cs` serta struktur class `AudioPemutar` dan `AudioService`.
  4. Meminta pembuatan Class Diagram proyek VocaPlay (format Mermaid) dan membandingkannya dengan diagram rancangan awal di proposal.
  5. Meminta penyusunan isian tabel Pemetaan K1–K7 dan Status Persyaratan (`P1–P7`, `K1–K7`) sesuai kode aktual untuk Laporan Akhir dan `README.md`.
  6. Menanyakan cara menjalankan hasil `dotnet publish` di folder `terbit/` serta menyusun skenario pengujian manual (`W1–W5`, fitur utama `F1–F5`, dan kasus tepi `T1–T5`).
- **Bagian yang dipakai:** Komentar dokumentasi XML dan komentar inline pada ke-6 file bagian Anggota 1 (`Tantangan.cs`, `PilihanGanda.cs`, `IsianKata.cs`, `TebakAudio.cs`, `JawabanTidakValidException.cs`, `FormBelajar.cs`), serta referensi isian tabel Laporan Akhir dan `README.md`.
- **Apa yang diubah / diverifikasi:** Logika program tidak diubah; hanya menambahkan komentar penjelasan K1–K7 dan alur integrasi (diverifikasi dengan `dotnet build`, 0 Warning, 0 Error), serta menyesuaikan seluruh isian dokumentasi dengan nama class, berkas, dan perilaku aktual di proyek `Logika` dan `Aplikasi`.

## Anggota 2

## Anggota 3
