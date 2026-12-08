using System;
using System.Collections.Generic;
using System.Linq;

namespace Logika
{
    /// <summary>
    /// [K2][K3][K7] Katalog materi kosakata dan level kuis untuk SD Kelas 1-3.
    /// Berisi 3 kelas x 4 level = 12 level dengan total 60 butir soal
    /// (menggabungkan PilihanGanda, IsianKata, dan TebakAudio).
    /// Bagian tugas: Vijvika Nala Sanuratri (5025251214).
    /// </summary>
    public static class KatalogLevel
    {
        private static readonly Dictionary<string, Kosakata> _kosakata = BuatKamusKosakata();
        private static readonly Dictionary<string, List<LevelKuis>> _data = BuatSemuaLevel();

        public static IReadOnlyList<string> DaftarKelas { get; } = new[] { "Kelas 1", "Kelas 2", "Kelas 3" };

        public static IReadOnlyDictionary<string, Kosakata> SemuaKosakata => _kosakata;

        public static IReadOnlyList<LevelKuis> GetDaftarLevel(string kelas)
        {
            if (string.IsNullOrWhiteSpace(kelas) || !_data.TryGetValue(kelas.Trim(), out List<LevelKuis>? daftar))
                throw new ArgumentException($"Kelas '{kelas}' tidak ditemukan.", nameof(kelas));

            return daftar.AsReadOnly();
        }

        public static LevelKuis GetLevel(string kelas, int nomorLevel)
        {
            LevelKuis? level = GetDaftarLevel(kelas).FirstOrDefault(l => l.NomorLevel == nomorLevel);
            if (level == null)
                throw new ArgumentException($"Level {nomorLevel} pada {kelas} tidak ditemukan.", nameof(nomorLevel));

            return level;
        }

        public static int TotalButirSoal() =>
            _data.Values.SelectMany(l => l).Sum(l => l.DaftarTantangan.Count);

        // ================= PEMBUAT KAMUS KOSAKATA =================

        private static Kosakata K(string kunci, string kata, string arti, string fonetik)
        {
            return new Kosakata(
                kata: kata,
                arti: arti,
                pathGambar: $@"Assets\Images\{kunci}.png",
                pathAudio: $@"Assets\Images\Audio\{kunci}.wav",
                fonetik: fonetik);
        }

        private static Dictionary<string, Kosakata> BuatKamusKosakata()
        {
            var kamus = new Dictionary<string, Kosakata>(StringComparer.OrdinalIgnoreCase);

            void Tambah(string kunci, string kata, string arti, string fonetik) =>
                kamus[kunci] = K(kunci, kata, arti, fonetik);

            // Kelas 1
            Tambah("cat", "Cat", "Kucing", "/kæt/");
            Tambah("dog", "Dog", "Anjing", "/dɔːɡ/");
            Tambah("bird", "Bird", "Burung", "/bɜːrd/");
            Tambah("fish", "Fish", "Ikan", "/fɪʃ/");
            Tambah("elephant", "Elephant", "Gajah", "/ˈel.ɪ.fənt/");

            Tambah("apple", "Apple", "Apel", "/ˈæp.əl/");
            Tambah("banana", "Banana", "Pisang", "/bəˈnæn.ə/");
            Tambah("orange", "Orange", "Jeruk", "/ˈɔːr.ɪndʒ/");
            Tambah("watermelon", "Watermelon", "Semangka", "/ˈwɔː.tər.mel.ən/");
            Tambah("grape", "Grape", "Anggur", "/ɡreɪp/");

            Tambah("red", "Red", "Merah", "/red/");
            Tambah("blue", "Blue", "Biru", "/bluː/");
            Tambah("green", "Green", "Hijau", "/ɡriːn/");
            Tambah("yellow", "Yellow", "Kuning", "/ˈjel.oʊ/");
            Tambah("purple", "Purple", "Ungu", "/ˈpɜːr.pəl/");

            Tambah("one", "One", "Satu", "/wʌn/");
            Tambah("two", "Two", "Dua", "/tuː/");
            Tambah("three", "Three", "Tiga", "/θriː/");
            Tambah("circle", "Circle", "Lingkaran", "/ˈsɜːr.kəl/");
            Tambah("star", "Star", "Bintang", "/stɑːr/");

            // Kelas 2
            Tambah("father", "Father", "Ayah", "/ˈfɑː.ðər/");
            Tambah("mother", "Mother", "Ibu", "/ˈmʌð.ər/");
            Tambah("brother", "Brother", "Saudara laki-laki", "/ˈbrʌð.ər/");
            Tambah("sister", "Sister", "Saudara perempuan", "/ˈsɪs.tər/");
            Tambah("grandfather", "Grandfather", "Kakek", "/ˈɡræn.fɑː.ðər/");

            Tambah("milk", "Milk", "Susu", "/mɪlk/");
            Tambah("water", "Water", "Air", "/ˈwɔː.tər/");
            Tambah("rice", "Rice", "Nasi", "/raɪs/");
            Tambah("bread", "Bread", "Roti", "/bred/");
            Tambah("egg", "Egg", "Telur", "/eɡ/");

            Tambah("bed", "Bed", "Tempat tidur", "/bed/");
            Tambah("chair", "Chair", "Kursi", "/tʃer/");
            Tambah("door", "Door", "Pintu", "/dɔːr/");
            Tambah("table", "Table", "Meja", "/ˈteɪ.bəl/");
            Tambah("kitchen", "Kitchen", "Dapur", "/ˈkɪtʃ.ən/");

            Tambah("eye", "Eye", "Mata", "/aɪ/");
            Tambah("nose", "Nose", "Hidung", "/noʊz/");
            Tambah("hand", "Hand", "Tangan", "/hænd/");
            Tambah("ear", "Ear", "Telinga", "/ɪr/");
            Tambah("mouth", "Mouth", "Mulut", "/maʊθ/");

            // Kelas 3
            Tambah("book", "Book", "Buku", "/bʊk/");
            Tambah("pencil", "Pencil", "Pensil", "/ˈpen.səl/");
            Tambah("bag", "Bag", "Tas", "/bæɡ/");
            Tambah("teacher", "Teacher", "Guru", "/ˈtiː.tʃər/");
            Tambah("school", "School", "Sekolah", "/skuːl/");

            Tambah("doctor", "Doctor", "Dokter", "/ˈdɑːk.tər/");
            Tambah("farmer", "Farmer", "Petani", "/ˈfɑːr.mər/");
            Tambah("driver", "Driver", "Sopir", "/ˈdraɪ.vər/");
            Tambah("cook", "Cook", "Koki / Juru masak", "/kʊk/");
            Tambah("pilot", "Pilot", "Pilot", "/ˈpaɪ.lət/");

            Tambah("sunny", "Sunny", "Cerah", "/ˈsʌn.i/");
            Tambah("rainy", "Rainy", "Hujan", "/ˈreɪ.ni/");
            Tambah("windy", "Windy", "Berangin", "/ˈwɪn.di/");
            Tambah("cloudy", "Cloudy", "Berawan", "/ˈklaʊ.di/");
            Tambah("snowy", "Snowy", "Bersalju", "/ˈsnoʊ.i/");

            Tambah("read", "Read", "Membaca", "/riːd/");
            Tambah("write", "Write", "Menulis", "/raɪt/");
            Tambah("sleep", "Sleep", "Tidur", "/sliːp/");
            Tambah("eat", "Eat", "Makan", "/iːt/");
            Tambah("run", "Run", "Berlari", "/rʌn/");

            return kamus;
        }

        // ================= HELPER PEMBUAT SOAL =================

        private static PilihanGanda PG(string id, string pertanyaan, string penjelasan,
                                       string kunciKosakata, string benar,
                                       string salah1, string salah2, string salah3)
        {
            var pilihan = new List<string> { salah1, salah2, salah3 };
            int posisi = Math.Abs(id.Sum(c => (int)c)) % 4;
            pilihan.Insert(posisi, benar);

            Kosakata kosa = _kosakata[kunciKosakata];
            return new PilihanGanda(id, pertanyaan, 20, penjelasan, pilihan, benar, kosa);
        }

        private static IsianKata IK(string id, string pertanyaan, string penjelasan,
                                    string kunciKosakata, string jawabanBenar, string petunjuk)
        {
            Kosakata kosa = _kosakata[kunciKosakata];
            return new IsianKata(id, pertanyaan, 20, penjelasan, jawabanBenar, kosa, petunjuk);
        }

        private static TebakAudio TA(string id, string pertanyaan, string penjelasan,
                                     string kunciKosakata, string benar,
                                     string salah1, string salah2, string salah3)
        {
            var pilihan = new List<string> { salah1, salah2, salah3 };
            int posisi = Math.Abs(id.Sum(c => (int)c) + 1) % 4;
            pilihan.Insert(posisi, benar);

            Kosakata kosa = _kosakata[kunciKosakata];
            string audio = kosa.PathAudio ?? $@"Assets\Images\Audio\{kunciKosakata}.wav";
            return new TebakAudio(id, pertanyaan, 20, penjelasan, audio, benar, pilihan, kosa);
        }

        private static LevelKuis Level(int nomor, string kelas, string tema, string deskripsi,
                                       params Tantangan[] soal)
        {
            var level = new LevelKuis(nomor, kelas, tema, deskripsi);
            foreach (Tantangan s in soal)
                level.TambahTantangan(s);
            return level;
        }

        // ================= DATA LEVEL & SOAL (60 BUTIR) =================

        private static Dictionary<string, List<LevelKuis>> BuatSemuaLevel()
        {
            return new Dictionary<string, List<LevelKuis>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Kelas 1"] = new List<LevelKuis>
                {
                    Level(1, "Kelas 1", "Animals", "Mengenal nama hewan di sekitar kita",
                        PG("K1L1-1", "What is the English word for 'kucing'?",
                           "Kata 'kucing' dalam Bahasa Inggris adalah 'Cat' (dibaca /kæt/).",
                           "cat", "Cat", "Dog", "Bird", "Fish"),
                        PG("K1L1-2", "Which animal can fly in the sky?",
                           "Burung ('Bird') memiliki sayap dan bisa terbang di langit.",
                           "bird", "Bird", "Cat", "Elephant", "Dog"),
                        PG("K1L1-3", "An animal that lives in water is called ___.",
                           "Ikan ('Fish') hidup di dalam air.",
                           "fish", "Fish", "Bird", "Cat", "Dog"),
                        IK("K1L1-4", "Complete the English word for 'anjing': D _ G",
                           "Anjing dalam Bahasa Inggris adalah 'Dog' (dibaca /dɔːɡ/).",
                           "dog", "dog", "D _ G (3 huruf)"),
                        TA("K1L1-5", "Listen to the audio! Which animal word did you hear?",
                           "Audio tersebut mengucapkan kata 'Bird' yang artinya burung.",
                           "bird", "Bird", "Cat", "Dog", "Fish")),

                    Level(2, "Kelas 1", "Fruits", "Mengenal nama buah-buahan yang lezat",
                        PG("K1L2-1", "What is the Indonesian meaning of 'Apple'?",
                           "'Apple' artinya buah apel yang sering berwarna merah atau hijau.",
                           "apple", "Apel", "Pisang", "Jeruk", "Anggur"),
                        PG("K1L2-2", "Which fruit is long and yellow?",
                           "Pisang ('Banana') berwarna kuning dan berbentuk melengkung.",
                           "banana", "Banana", "Apple", "Grape", "Orange"),
                        PG("K1L2-3", "What is the English word for 'semangka'?",
                           "Semangka dalam Bahasa Inggris adalah 'Watermelon'.",
                           "watermelon", "Watermelon", "Orange", "Apple", "Banana"),
                        IK("K1L2-4", "Complete the English word for 'jeruk': O R _ N G E",
                           "Jeruk dalam Bahasa Inggris adalah 'Orange'.",
                           "orange", "orange", "O R _ N G E (6 huruf)"),
                        TA("K1L2-5", "Listen to the audio! Choose the fruit word you hear.",
                           "Audio tersebut mengucapkan kata 'Grape' yang artinya anggur.",
                           "grape", "Grape", "Apple", "Banana", "Orange")),

                    Level(3, "Kelas 1", "Colors", "Mengenal warna-warna dasar sehari-hari",
                        PG("K1L3-1", "What color is the clear sky during the day?",
                           "Langit cerah berwarna biru ('Blue').",
                           "blue", "Blue", "Red", "Green", "Yellow"),
                        PG("K1L3-2", "What is the English word for 'hijau'?",
                           "Warna daun dan rumput adalah hijau ('Green').",
                           "green", "Green", "Yellow", "Purple", "Blue"),
                        PG("K1L3-3", "What color is a ripe banana?",
                           "Pisang yang matang berwarna kuning ('Yellow').",
                           "yellow", "Yellow", "Blue", "Red", "Purple"),
                        IK("K1L3-4", "Complete the English word for 'merah': R _ D",
                           "Merah dalam Bahasa Inggris adalah 'Red' (dibaca /red/).",
                           "red", "red", "R _ D (3 huruf)"),
                        TA("K1L3-5", "Listen to the audio! Which color is spoken?",
                           "Audio tersebut mengucapkan 'Purple' yang artinya ungu.",
                           "purple", "Purple", "Red", "Blue", "Green")),

                    Level(4, "Kelas 1", "Numbers & Shapes", "Mengenal angka dan bentuk sederhana",
                        PG("K1L4-1", "What comes after 'One'?",
                           "Setelah angka satu ('One') adalah dua ('Two').",
                           "two", "Two", "Three", "Star", "Circle"),
                        PG("K1L4-2", "A ball has a round shape like a ___.",
                           "Bentuk bulat seperti bola dan roda disebut 'Circle' (lingkaran).",
                           "circle", "Circle", "Star", "One", "Two"),
                        PG("K1L4-3", "What is the English word for 'bintang'?",
                           "Bintang di langit dalam Bahasa Inggris adalah 'Star'.",
                           "star", "Star", "Circle", "Three", "One"),
                        IK("K1L4-4", "Complete the English word for 'tiga': T H R _ _",
                           "Angka tiga dalam Bahasa Inggris adalah 'Three'.",
                           "three", "three", "T H R _ _ (5 huruf)"),
                        TA("K1L4-5", "Listen to the audio! Which word did you hear?",
                           "Audio tersebut mengucapkan 'One' yang artinya angka satu.",
                           "one", "One", "Two", "Three", "Star"))
                },

                ["Kelas 2"] = new List<LevelKuis>
                {
                    Level(1, "Kelas 2", "My Family", "Mengenal anggota keluarga inti",
                        PG("K2L1-1", "What is the English word for 'ayah'?",
                           "Ayah dalam Bahasa Inggris disebut 'Father'.",
                           "father", "Father", "Mother", "Brother", "Sister"),
                        PG("K2L1-2", "Who is your father's father?",
                           "Ayah dari ayahmu adalah kakekmu ('Grandfather').",
                           "grandfather", "Grandfather", "Brother", "Father", "Sister"),
                        PG("K2L1-3", "A girl who has the same parents as you is your ___.",
                           "Saudara perempuan disebut 'Sister'.",
                           "sister", "Sister", "Mother", "Brother", "Father"),
                        IK("K2L1-4", "Complete the English word for 'ibu': M _ T H E R",
                           "Ibu dalam Bahasa Inggris adalah 'Mother'.",
                           "mother", "mother", "M _ T H E R (6 huruf)"),
                        TA("K2L1-5", "Listen to the audio! Which family member is mentioned?",
                           "Audio tersebut mengucapkan 'Brother' yang artinya saudara laki-laki.",
                           "brother", "Brother", "Sister", "Father", "Mother")),

                    Level(2, "Kelas 2", "Food & Drinks", "Mengenal makanan dan minuman harian",
                        PG("K2L2-1", "Which white drink comes from a cow?",
                           "Susu ('Milk') berwarna putih dan sehat untuk tulang.",
                           "milk", "Milk", "Water", "Rice", "Bread"),
                        PG("K2L2-2", "What do we drink when we feel thirsty?",
                           "Saat haus kita minum air ('Water').",
                           "water", "Water", "Bread", "Egg", "Rice"),
                        PG("K2L2-3", "What is the English word for 'nasi'?",
                           "Nasi yang biasa kita makan setiap hari dalam Bahasa Inggris adalah 'Rice'.",
                           "rice", "Rice", "Bread", "Milk", "Egg"),
                        IK("K2L2-4", "Complete the English word for 'roti': B R _ A D",
                           "Roti dalam Bahasa Inggris adalah 'Bread'.",
                           "bread", "bread", "B R _ A D (5 huruf)"),
                        TA("K2L2-5", "Listen to the audio! Which food word did you hear?",
                           "Audio tersebut mengucapkan 'Egg' yang artinya telur.",
                           "egg", "Egg", "Rice", "Milk", "Bread")),

                    Level(3, "Kelas 2", "My Home", "Mengenal benda dan ruangan di rumah",
                        PG("K2L3-1", "We sleep at night on a comfortable ___.",
                           "Kita tidur di atas tempat tidur ('Bed').",
                           "bed", "Bed", "Chair", "Door", "Table"),
                        PG("K2L3-2", "We sit on a ___ when studying.",
                           "Kita duduk di atas kursi ('Chair').",
                           "chair", "Chair", "Bed", "Kitchen", "Door"),
                        PG("K2L3-3", "Mother cooks delicious food in the ___.",
                           "Tempat memasak makanan di rumah adalah dapur ('Kitchen').",
                           "kitchen", "Kitchen", "Door", "Table", "Chair"),
                        IK("K2L3-4", "Complete the English word for 'pintu': D _ O R",
                           "Pintu dalam Bahasa Inggris adalah 'Door'.",
                           "door", "door", "D _ O R (4 huruf)"),
                        TA("K2L3-5", "Listen to the audio! Which object in the house is spoken?",
                           "Audio tersebut mengucapkan 'Table' yang artinya meja.",
                           "table", "Table", "Chair", "Bed", "Door")),

                    Level(4, "Kelas 2", "My Body", "Mengenal bagian-bagian tubuh kita",
                        PG("K2L4-1", "We use our ___ to see colorful pictures.",
                           "Kita melihat menggunakan mata ('Eye').",
                           "eye", "Eye", "Ear", "Nose", "Hand"),
                        PG("K2L4-2", "We listen to music using our ___.",
                           "Kita mendengar suara dan musik dengan telinga ('Ear').",
                           "ear", "Ear", "Eye", "Mouth", "Nose"),
                        PG("K2L4-3", "We smell flowers with our ___.",
                           "Kita mencium bau dengan hidung ('Nose').",
                           "nose", "Nose", "Mouth", "Hand", "Eye"),
                        IK("K2L4-4", "Complete the English word for 'tangan': H _ N D",
                           "Tangan dalam Bahasa Inggris adalah 'Hand'.",
                           "hand", "hand", "H _ N D (4 huruf)"),
                        TA("K2L4-5", "Listen to the audio! Which body part did you hear?",
                           "Audio tersebut mengucapkan 'Mouth' yang artinya mulut.",
                           "mouth", "Mouth", "Nose", "Eye", "Ear"))
                },

                ["Kelas 3"] = new List<LevelKuis>
                {
                    Level(1, "Kelas 3", "Things at School", "Mengenal benda dan suasana di sekolah",
                        PG("K3L1-1", "Who teaches students inside the classroom?",
                           "Orang yang mengajar murid di sekolah adalah guru ('Teacher').",
                           "teacher", "Teacher", "Book", "Bag", "Pencil"),
                        PG("K3L1-2", "We write notes in our notebook using a ___.",
                           "Kita menulis menggunakan pensil ('Pencil').",
                           "pencil", "Pencil", "Bag", "Book", "School"),
                        PG("K3L1-3", "We carry our books to school inside a ___.",
                           "Kita membawa buku pelajaran menggunakan tas ('Bag').",
                           "bag", "Bag", "Pencil", "Teacher", "Book"),
                        IK("K3L1-4", "Complete the English word for 'sekolah': S C H _ _ L",
                           "Sekolah dalam Bahasa Inggris adalah 'School'.",
                           "school", "school", "S C H _ _ L (6 huruf)"),
                        TA("K3L1-5", "Listen to the audio! Which school item did you hear?",
                           "Audio tersebut mengucapkan 'Book' yang artinya buku.",
                           "book", "Book", "Bag", "Pencil", "Teacher")),

                    Level(2, "Kelas 3", "Jobs & Professions", "Mengenal berbagai pekerjaan di masyarakat",
                        PG("K3L2-1", "Who helps sick people get better at the hospital?",
                           "Dokter ('Doctor') memeriksa dan mengobati orang sakit di rumah sakit.",
                           "doctor", "Doctor", "Farmer", "Driver", "Cook"),
                        PG("K3L2-2", "Who grows rice and fresh vegetables on the farm?",
                           "Petani ('Farmer') menanam padi dan sayuran di sawah/kebun.",
                           "farmer", "Farmer", "Pilot", "Doctor", "Cook"),
                        PG("K3L2-3", "Who flies an airplane in the sky?",
                           "Orang yang menerbangkan pesawat adalah 'Pilot'.",
                           "pilot", "Pilot", "Driver", "Farmer", "Doctor"),
                        IK("K3L2-4", "Complete the English word for 'sopir': D R _ V E R",
                           "Sopir dalam Bahasa Inggris adalah 'Driver'.",
                           "driver", "driver", "D R _ V E R (6 huruf)"),
                        TA("K3L2-5", "Listen to the audio! Which job is spoken?",
                           "Audio tersebut mengucapkan 'Cook' yang artinya koki/juru masak.",
                           "cook", "Cook", "Doctor", "Driver", "Farmer")),

                    Level(3, "Kelas 3", "Weather", "Mengenal kondisi cuaca dalam Bahasa Inggris",
                        PG("K3L3-1", "The sun is shining brightly. The weather is ___.",
                           "Saat matahari bersinar terang, cuacanya cerah ('Sunny').",
                           "sunny", "Sunny", "Rainy", "Snowy", "Cloudy"),
                        PG("K3L3-2", "We need an umbrella when the weather is ___.",
                           "Kita memakai payung saat cuaca sedang hujan ('Rainy').",
                           "rainy", "Rainy", "Sunny", "Windy", "Cloudy"),
                        PG("K3L3-3", "Strong air blows the leaves and flies a kite. It is ___.",
                           "Saat angin bertiup kencang, cuacanya berangin ('Windy').",
                           "windy", "Windy", "Snowy", "Sunny", "Rainy"),
                        IK("K3L3-4", "Complete the English word for 'berawan': C L _ U D Y",
                           "Berawan dalam Bahasa Inggris adalah 'Cloudy'.",
                           "cloudy", "cloudy", "C L _ U D Y (6 huruf)"),
                        TA("K3L3-5", "Listen to the audio! Which weather word did you hear?",
                           "Audio tersebut mengucapkan 'Snowy' yang artinya bersalju.",
                           "snowy", "Snowy", "Sunny", "Rainy", "Windy")),

                    Level(4, "Kelas 3", "Daily Activities", "Mengenal kata kerja aktivitas sehari-hari",
                        PG("K3L4-1", "Before going to school, we ___ breakfast in the morning.",
                           "Makan dalam Bahasa Inggris adalah 'Eat'.",
                           "eat", "Eat", "Sleep", "Run", "Write"),
                        PG("K3L4-2", "We ___ books in the library to learn new things.",
                           "Membaca dalam Bahasa Inggris adalah 'Read'.",
                           "read", "Read", "Sleep", "Run", "Eat"),
                        PG("K3L4-3", "At night, we close our eyes and ___ on the bed.",
                           "Tidur dalam Bahasa Inggris adalah 'Sleep'.",
                           "sleep", "Sleep", "Run", "Write", "Read"),
                        IK("K3L4-4", "Complete the English word for 'menulis': W R _ T E",
                           "Menulis dalam Bahasa Inggris adalah 'Write'.",
                           "write", "write", "W R _ T E (5 huruf)"),
                        TA("K3L4-5", "Listen to the audio! Which action word did you hear?",
                           "Audio tersebut mengucapkan 'Run' yang artinya berlari.",
                           "run", "Run", "Read", "Eat", "Sleep"))
                }
            };
        }
    }
}
