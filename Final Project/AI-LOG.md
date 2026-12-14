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

1. Bagaimana cara menggunakan arsitektur GUI berikut untuk menambahkan form hasil?
   - Yang dipakai: Kerangka kode untuk class FormHasil
   - Yang diubah: -
3. Format-format penyimpanan data pada C#
   - Yang dipakai: Penggunaan `JsonSerializer` untuk menghasilkan representasi JSON dari class-class C#, dan sebaliknya
   - Yang diubah: - (Ide dipakai untuk merangkai kode PenyimpananJson)

## Anggota 3 (akun GitHub: VijvikaNala)
| No. | Prompt | Bagian yang Dipakai | Apa yang Diubah dari Hasil AI |
|---|---|---|---|
| 1 | Bagaimana merancang properti pada kelas `Kosakata` untuk menyimpan kata Bahasa Inggris beserta artinya? | Properti `Kata`, `Arti`, `PathGambar`, `PathAudio`, dan `Fonetik`. | Menambahkan validasi agar `Kata` dan `Arti` tidak boleh kosong atau hanya berisi spasi, meng-trim input, serta menormalkan path dan fonetik kosong menjadi `null`. |
| 2 | Bagaimana membuat helper untuk memutar audio dan mengatur format `ToString()` pada kelas `Kosakata`? | Method `PutarAudio()` dan override `ToString()`. | Menghubungkan `PutarAudio()` ke `AudioPemutar.Putar(PathAudio, Kata)` dan menyesuaikan format keluaran teks dengan atau tanpa fonetik. |
| 3 | Bagaimana menyimpan daftar soal pada kelas `LevelKuis` agar tetap aman dari perubahan langsung di luar kelas? | Field `List<Tantangan>` dan properti `DaftarTantangan` (`IReadOnlyList<Tantangan>`). | Menambahkan method `TambahTantangan` dengan pengecekan `ArgumentNullException` agar enkapsulasi daftar soal tetap terjaga. |
| 4 | Bagaimana mengatur status mulai dan selesai pada `LevelKuis` sekaligus menghitung skor maksimalnya? | Properti `SedangBerjalan`, `SudahSelesai`, serta method `MulaiLevel()`, `SelesaiLevel()`, dan `HitungSkorMaksimal()`. | Menambahkan validasi pada `MulaiLevel()` agar melempar `InvalidOperationException` jika soal masih kosong, serta validasi `NomorLevel > 0`, kelas, dan nama tema. |
| 5 | Bagaimana membuat banyak objek `Kosakata` secara ringkas untuk kamus di `KatalogLevel`? | Method helper `K(...)` dan kamus kosakata (`Dictionary<string, Kosakata>`). | Menggunakan `StringComparer.OrdinalIgnoreCase`, menyesuaikan pola path `Assets\Images\...`, dan melengkapi daftar kosakata sesuai tema SD Kelas 1–3. |
| 6 | Bagaimana mengambil daftar level atau satu level tertentu berdasarkan kelas dan nomor level di `KatalogLevel`? | Method `GetDaftarLevel(string kelas)`, `GetLevel(string kelas, int nomorLevel)`, dan `TotalButirSoal()`. | Menambahkan `.Trim()` pada pencarian nama kelas dan pesan `ArgumentException` yang spesifik per parameter apabila data tidak ditemukan. |
| 7 | Bagaimana menyusun struktur 12 level (Kelas 1–3, masing-masing 4 level) di `KatalogLevel` agar variasi soalnya seimbang? | Struktur dictionary `_data` dan helper pembuat level serta soal (`Level`, `PG`, `IK`, `TA`). | Menyusun materi kosakata dan soal per tema Kelas 1–3 beserta penjelasan dan petunjuk hurufnya. |
| 8 | Bagaimana menyusun tampilan dasar `FormAwal` di Windows Forms agar rapi dengan header dan kanvas di tengah layar? | Konfigurasi ukuran form (`1060 x 680`), panel `header`, logo `KotakGambar`, dan wadah `_kanvas`. | Menyesuaikan warna, font, dan komponen sesuai `Tema` serta memuat gambar maskot dengan teks cadangan `"V"`. |
| 9 | Bagaimana membuat kartu pilihan kelas (Kelas 1–3) yang interaktif pada `FormAwal`? | Struktur `_kartuKelas` dan method `PerbaruiPilihanKelas(...)`. | Mengatur tampilan aktif dan nonaktif kartu menggunakan `PanelBulat` dan `Tema`, serta menyinkronkan kelas terpilih ke `_pengelolaProgres`. |
| 10 | Bagaimana menampilkan ringkasan progres belajar pengguna pada `FormAwal`? | Label `_lblRingkasanProgres` dan method `PerbaruiRingkasanProgres()`. | Menyesuaikan format teks ringkasan total skor, jumlah benar, dan jumlah level selesai agar mudah dibaca. |
| 11 | Bagaimana membuat dialog `Petunjuk` cara penggunaan aplikasi dari tombol pada header `FormAwal`? | Event tombol `Petunjuk` dan tampilan dialog panduan singkat. | Menyusun langkah-langkah pemakaian aplikasi dengan bahasa sederhana yang mudah dipahami siswa SD maupun guru. |
| 12 | Bagaimana menjaga posisi `_kanvas` pada `FormAwal` agar tetap berada di tengah saat ukuran jendela diubah? | Perhitungan koordinat `AturPosisiKanvas()` saat form mengalami resize. | Menambahkan batas minimum koordinat `Math.Max(...)` agar kanvas tidak bertumpuk dengan header ketika ukuran jendela diperkecil. |
| 13 | Bagaimana menyusun tampilan awal `FormPilihLevel` lengkap dengan tombol kembali dan lencana kelas? | Konfigurasi `FormPilihLevel`, header, lencana kelas (`PanelBulat`), tombol `<- Kembali`, dan `_wadahKartu`. | Menyesuaikan gaya tombol dan lencana dengan `Tema`, serta mengatur `DialogResult.Cancel` saat tombol kembali ditekan. |
| 14 | Bagaimana menampilkan kartu setiap level secara dinamis pada `FormPilihLevel`? | Method `MuatKartuLevel()` dan pembuatan kartu level berdasarkan `KatalogLevel.GetDaftarLevel(_kelas)`. | Mengatur tata letak grid kartu level, lencana nomor level, judul tema, dan deskripsi singkat pada tiap level. |
| 15 | Bagaimana menampilkan indikator bintang dan informasi status pada setiap kartu level di `FormPilihLevel`? | Komponen `KontrolBintang` dan label status level pada kartu. | Membedakan tampilan border, lencana, dan teks status antara level yang sudah dikerjakan dan yang belum dikerjakan. |
| 16 | Bagaimana membuat kartu level pada `FormPilihLevel` dapat dibuka baik melalui tombol `Mulai ->` maupun klik langsung pada kartunya? | Event klik pada tombol `Mulai ->` dan helper `Tema.BuatBisaDiklik(kartu, ...)`. | Menyamakan aksi kedua event agar memanggil method pembuka level secara konsisten. | 
