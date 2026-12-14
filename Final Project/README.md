# VocaPlay

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): https://github.com/irsyadprihasto/PBO-KELOMPOK-15/releases/tag/terbit
- Comend rilis: .\terbit\Aplikasi.exe
## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| Muhammad Irsyad Prihasto | 5025251185 | irsyadprihasto |
| Yudhistira Eka Pratama | 5025251136 | Yep-Py |
| Vijvika Nala Sanuratri | 5025251214 | VijvikaNala |

## Ide dan pembeda

- Ide dalam satu kalimat: Aplikasi pembelajaran Bahasa Inggris untuk siswa SD kelas 1–3 yang membantu mengenali kosakata dan memahami pengucapannya melalui latihan interaktif.
- Apa yang membuatnya berbeda dari aplikasi serupa lain: Menggabungkan latihan pilihan ganda, melengkapi kata, dan mengenali kosakata melalui audio dalam satu aplikasi desktop yang disesuaikan dengan jenjang kelas.

## Untuk guru

- Mata pelajaran dan jenjang: Bahasa Inggris untuk siswa SD kelas 1–3.
- Tujuan belajar: Membantu siswa mengenali kosakata Bahasa Inggris sederhana, memahami arti kata, dan mengidentifikasi pengucapan kata melalui audio.
- Cakupan materi (dan sumber rujukannya): Kosakata dasar Bahasa Inggris yang dekat dengan kehidupan sehari-hari siswa, seperti warna, angka, buah, hewan, anggota tubuh, keluarga, dan benda-benda di lingkungan sekolah. Materi disusun dalam tiga level latihan sesuai jenjang kemampuan siswa. Sumber materi akan dicantumkan berdasarkan buku pelajaran Bahasa Inggris SD dan referensi pembelajaran yang akan digunakan.
- Cara menjalankan dan memakai: Guru menjalankan aplikasi VocaPlay pada komputer Windows. Siswa memilih kelas 1, 2, atau 3, kemudian memilih level latihan yang tersedia. Siswa mengerjakan soal pilihan ganda, melengkapi kata, atau mengenali kosakata melalui audio. Setelah menjawab, aplikasi menampilkan hasil dan penjelasan. Di akhir latihan, siswa dapat melihat skor dan progres belajarnya.

## Rancangan

Jelaskan singkat arsitektur aplikasi dan pola desain yang dipakai (mis. Strategy untuk penilaian). Tempel diagram kelas (Mermaid)
yang cocok dengan kode.

```mermaid
classDiagram
    direction TB

    class Kosakata {
        -string _kata
        -string _arti
        +string Kata
        +string Arti
        +string? PathGambar
        +string? PathAudio
        +string? Fonetik
        +Kosakata(kata, arti, pathGambar, pathAudio, fonetik)
        +PutarAudio() bool
        +ToString() string
    }

    class LevelKuis {
        -int _nomorLevel
        -string _kelas
        -string _namaTema
        -List~Tantangan~ _daftarTantangan
        +int NomorLevel
        +string Kelas
        +string NamaTema
        +string DeskripsiSingkat
        +bool SedangBerjalan
        +bool SudahSelesai
        +IReadOnlyList~Tantangan~ DaftarTantangan
        +LevelKuis(nomorLevel, kelas, namaTema, deskripsiSingkat)
        +TambahTantangan(tantangan) void
        +MulaiLevel() void
        +SelesaiLevel() void
        +HitungSkorMaksimal() int
        +ToString() string
    }

    class KatalogLevel {
        -Dictionary~string, Kosakata~ _kosakata$
        -Dictionary~string, List~LevelKuis~~ _data$
        +IReadOnlyList~string~ DaftarKelas$
        +IReadOnlyDictionary~string, Kosakata~ SemuaKosakata$
        +GetDaftarLevel(kelas)$ IReadOnlyList~LevelKuis~
        +GetLevel(kelas, nomorLevel)$ LevelKuis
        +TotalButirSoal()$ int
    }

    class Tantangan {
        <<abstract>>
        #string id
        #string pertanyaan
        #int skor
        #string penjelasan
        +string Id
        +string Pertanyaan
        +int Skor
        +string Penjelasan
        +Kosakata? KosakataTerkait
        +string? PathGambar
        +string? PathAudio
        +PeriksaJawaban(jawaban)* bool
        +GetJawabanBenar()* string
        +DapatkanPenjelasan() string
        +PutarAudio() bool
        +ToString() string
    }

    class PilihanGanda {
        -List~string~ _pilihan
        -string _jawabanBenar
        +IReadOnlyList~string~ Pilihan
        +string JawabanBenar
        +PeriksaJawaban(jawaban) bool
        +GetJawabanBenar() string
        +ToString() string
    }

    class IsianKata {
        -string _jawabanBenar
        +string JawabanBenar
        +string? PetunjukHuruf
        +PeriksaJawaban(jawaban) bool
        +GetJawabanBenar() string
        +ToString() string
    }

    class TebakAudio {
        -string _pathAudio
        -string _jawabanBenar
        -List~string~ _pilihan
        +string? PathAudio
        +string JawabanBenar
        +IReadOnlyList~string~ Pilihan
        +PutarAudio() bool
        +PeriksaJawaban(jawaban) bool
        +GetJawabanBenar() string
        +ToString() string
    }

    class IPenyimpananProgres {
        <<interface>>
        +Simpan(progres) void
        +Muat() ProgresBelajar
        +AdaData() bool
        +Hapus() void
    }

    class PenyimpananJson {
        -string _jalur
        -bool _disposed
        +string PathFile
        +Simpan(progres) void
        +Muat() ProgresBelajar
        +AdaData() bool
        +Hapus() void
        +Dispose() void
    }

    class PenyimpananMemori {
        -ProgresBelajar? _dataProgres
        +Simpan(progres) void
        +Muat() ProgresBelajar
        +AdaData() bool
        +Hapus() void
    }

    class PengelolaProgres {
        -IPenyimpananProgres _penyimpanan
        +ProgresBelajar Progres
        +bool DataSebelumnyaDitemukan
        +PilihKelas(kelas) void
        +PerbaruiProgres(tambahanSkor, jawabanBenar) void
        +SelesaikanLevel(level, skorSesi, skorMaksimal, benar, salah) void
        +SimpanProgres() void
        +MuatProgres() void
        +ResetProgres() void
    }

    class ProgresBelajar {
        +string Kelas
        +int Skor
        +int JumlahBenar
        +int JumlahSalah
        +int LevelTerakhir
        +Dictionary~string, int~ PersentaseTerbaikPerLevel
        +List~RiwayatSesi~ Riwayat
        +AturKelas(kelas) void
        +PerbaruiSkor(tambahanSkor, benar) void
        +CatatLevelSelesai(kelas, nomorLevel, namaTema, skorSesi, skorMaksimal, benar, salah) void
        +AmbilPersentaseTerbaik(kelas, nomorLevel) int?
        +AmbilBintangTerbaik(kelas, nomorLevel) int
        +HitungLevelSelesaiDiKelas(kelas) int
        +DapatkanRiwayatTerbaru() IReadOnlyList~RiwayatSesi~
        +ResetProgres() void
    }

    class RiwayatSesi {
        +string Kelas
        +int NomorLevel
        +string NamaTema
        +int Skor
        +int SkorMaksimal
        +int Benar
        +int Salah
        +DateTime WaktuSelesai
        +int Persentase
        +int Bintang
        +HitungBintang(persentase)$ int
    }

    Tantangan <|-- PilihanGanda
    Tantangan <|-- IsianKata
    Tantangan <|-- TebakAudio

    LevelKuis *-- "0..*" Tantangan : komposisi
    Tantangan o-- "0..1" Kosakata : kosakata terkait
    KatalogLevel ..> Kosakata : membuat & menyimpan
    KatalogLevel ..> LevelKuis : menyusun level

    IPenyimpananProgres <|.. PenyimpananJson
    IPenyimpananProgres <|.. PenyimpananMemori
    PengelolaProgres --> IPenyimpananProgres : dependensi / DI
    PengelolaProgres --> ProgresBelajar : mengelola
    ProgresBelajar *-- "0..*" RiwayatSesi : komposisi
```

Aplikasi VocaPlay menggunakan pemisahan antara proyek Logika dan proyek Aplikasi. Proyek Logika berisi kelas-kelas yang mengatur soal, kosakata, level latihan, serta progres belajar. Sementara itu, proyek Aplikasi menggunakan Windows Forms untuk menampilkan antarmuka dan menghubungkan interaksi pengguna dengan logika aplikasi.

Kelas Tantangan menjadi abstract class yang memiliki tiga turunan, yaitu PilihanGanda, IsianKata, dan TebakAudio. Ketiganya memiliki cara pemeriksaan jawaban masing-masing. Kelas LevelKuis mengelola kumpulan tantangan, sedangkan Kosakata menyimpan informasi kata, arti, serta lokasi file gambar dan audio.

Pengelolaan progres dilakukan oleh PengelolaProgres dengan bantuan interface IPenyimpanan. Interface tersebut memiliki dua implementasi, yaitu PenyimpananBerkas untuk penyimpanan permanen dan PenyimpananMemori untuk penyimpanan sementara. Ketergantungan penyimpanan diberikan melalui constructor (Dependency Injection).

Event digunakan untuk memberi tahu perubahan skor dan penyelesaian level agar tampilan aplikasi dapat diperbarui.

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | selesai | Aplikasi VocaPlay berjalan dari paket rilis (`terbit/`), progres tersimpan lokal di JSON, terdapat petunjuk pemakaian, dan sudah diuji coba. *(Ubah ke `sebagian` jika uji coba pengguna belum selesai)* |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Terpenuhi pada `Tantangan`, `PilihanGanda`, `IsianKata`, `TebakAudio`, `LevelKuis`, `Kosakata`, `IPenyimpananProgres`, `PenyimpananJson` (`IDisposable` + `using` + constructor chaining), `PenyimpananMemori`, `PengelolaProgres`, `JawabanTidakValidException`, dan `ProgresTidakDitemukanException`. |
| K6 | Event | selesai | Event `SkorBerubah` dan `LevelSelesai` dideklarasikan di `PengelolaProgres` dan dilanggani (`+=`) di `FormBelajar`. |
| K7 | Logika murni | selesai | Seluruh class logika dipisah di proyek `Logika` tanpa referensi `System.Windows.Forms` maupun `System.Drawing`; dijembatani oleh `IPenyimpananProgres` dan `AudioPemutar.HandlerTeksFallback`. |

## Yang belum selesai

Bug tracking dengan uji coba aspek-aspek UI dan logika secara menyeluruh.
