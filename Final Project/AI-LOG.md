# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt (ringkas), bagian yang dipakai, dan apa yang
diubah dari hasil AI. Tulis "tidak memakai AI" bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 (akun GitHub: ...)

TULIS_DI_SINI

## Anggota 2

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