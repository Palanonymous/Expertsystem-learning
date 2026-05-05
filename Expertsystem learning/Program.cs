using System;
using System.Collections.Generic;
using System.Linq;

// ====================================================================
//  SISTEM PAKAR DDA — Dynamic Difficulty Adjustment
//  Versi Belajar SUPER LENGKAP dengan Perbandingan
//
//  ── APA ITU "using"? ─────────────────────────────────────────────
//
//  "using" = meminjam alat dari gudang bawaan C#.
//  Tanpa "using", kita harus tulis nama alat secara LENGKAP.
//
//  TANPA using System:
//  ┌──────────────────────────────────────────────────────────────┐
//  │  System.Console.WriteLine("Halo");  // panjang              │
//  │  double x = System.Math.Max(1.0, 2.0);                      │
//  └──────────────────────────────────────────────────────────────┘
//
//  DENGAN using System:
//  ┌──────────────────────────────────────────────────────────────┐
//  │  Console.WriteLine("Halo");   // cukup singkat ini          │
//  │  double x = Math.Max(1.0, 2.0);                             │
//  └──────────────────────────────────────────────────────────────┘
//
//  using System.Collections.Generic → untuk Dictionary dan List
//  using System.Linq                → untuk method .Any()
//
//  ── APA ITU "namespace"? ─────────────────────────────────────────
//
//  Namespace = folder virtual untuk kode kita.
//  Gunanya agar nama class kita tidak bentrok dengan nama
//  class di library lain yang kebetulan sama.
//
//  TANPA namespace (berisiko nama bentrok):
//  ┌──────────────────────────────────────────────────────────────┐
//  │  class Program { ... }   // bisa sama dengan Program lain   │
//  └──────────────────────────────────────────────────────────────┘
//
//  DENGAN namespace (dijamin tidak bentrok):
//  ┌──────────────────────────────────────────────────────────────┐
//  │  namespace SistemPakarDDA {                                 │
//  │      class Program { ... }  // jelas milik kita             │
//  │  }                                                          │
//  └──────────────────────────────────────────────────────────────┘
//
//  ── 5 CLASS DALAM PROGRAM INI ────────────────────────────────────
//  1. WorkingMemory   = papan tulis sementara
//  2. Rule            = satu aturan JIKA → MAKA
//  3. KnowledgeBase   = gudang semua pengetahuan pakar
//  4. InferenceEngine = otak yang menjalankan aturan
//  5. Program         = titik awal program
//
//  ── SARAN URUTAN BACA ────────────────────────────────────────────
//  Mulai dari CLASS 5 (Program, paling bawah) → naik ke atas
// ====================================================================

namespace SistemPakarDDA
{
    // ================================================================
    //  CLASS 1 — WorkingMemory
    //  ────────────────────────────────────────────────────────────────
    //  Fungsi: "Papan tulis" tempat menyimpan semua informasi
    //          sementara selama sesi konsultasi berjalan.
    //
    //  ── APA ITU "class"? ──────────────────────────────────────────
    //
    //  Class = cetakan / blueprint untuk membuat objek.
    //  ANALOGI: class = cetakan kue bintang,
    //           objek = kue bintang yang sudah jadi dari cetakan itu.
    //  Dari 1 class bisa dibuat BANYAK objek.
    //
    //  TANPA class (semua variabel bebas berserakan):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  string jawaban_Q1 = "";                                    │
    //  │  string jawaban_Q2 = "";                                    │
    //  │  double cf_skill   = 0.0;                                   │
    //  │  double cf_survival = 0.0;                                  │
    //  │  string alasan_hard = "";                                   │
    //  │  // ← kalau tambah data baru, variabel makin banyak        │
    //  │  //   susah dikelola, mudah tertukar antar variabel         │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN class (semua rapi dalam satu wadah):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  var wm = new WorkingMemory();  // buat satu papan tulis    │
    //  │  wm.SimpanJawaban("Q1", true); // simpan ke papan          │
    //  │  wm.SimpanCF("SkillTinggi", 0.93);                         │
    //  │  // ← semua data dalam satu tempat, tidak berserakan       │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  ── APA ITU "private" dan "public"? ──────────────────────────
    //
    //  Bayangkan class sebagai sebuah kantor:
    //  "private" = laci rahasia di dalam kantor.
    //              Hanya staf kantor (method dalam class ini)
    //              yang boleh membuka dan mengisinya.
    //  "public"  = meja resepsionis.
    //              Siapa saja dari luar boleh mendekati dan pakai.
    //
    //  TANPA private (semua terbuka, berbahaya):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  public Dictionary<string, bool> _jawaban = ...;            │
    //  │  // kode lain bisa langsung ubah tanpa kontrol:             │
    //  │  wm._jawaban["Q1"] = false;  // ← bisa diubah sembarangan  │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN private (terlindungi, hanya bisa lewat method):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  private Dictionary<string, bool> _jawaban = ...;           │
    //  │  wm._jawaban["Q1"] = false;  // ← ERROR! tidak bisa        │
    //  │  wm.SimpanJawaban("Q1", false); // ← harus lewat method    │
    //  └──────────────────────────────────────────────────────────────┘
    // ================================================================
    class WorkingMemory
    {
        // ────────────────────────────────────────────────────────────
        //  VARIABEL 1: _jawaban
        //
        //  Nama "_jawaban": garis bawah (_) di depan hanyalah
        //  KEBIASAAN programmer C# untuk menandai variabel private.
        //  Namanya boleh apa saja, tapi konvensi ini membantu
        //  membedakan variabel private dari yang lain.
        //
        //  ── APA ITU Dictionary<string, bool>? ───────────────────
        //
        //  Dictionary = struktur data seperti KAMUS.
        //  Kamus punya: KATA (key) → ARTINYA (value).
        //  Dictionary punya: KEY → VALUE.
        //
        //  Dictionary<string, bool> berarti:
        //    KEY   bertipe string = teks,  contoh: "Q1", "Q2A"
        //    VALUE bertipe bool   = true atau false
        //
        //  ── KENAPA Dictionary, BUKAN Array/List biasa? ───────────
        //
        //  DENGAN array biasa (susah dan rawan error):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string[] soalId  = { "Q1", "Q2A", "Q2B" };            │
        //  │  bool[]   jawaban = { true, false, true  };             │
        //  │                                                         │
        //  │  // mau ambil jawaban Q2A? harus tahu index-nya dulu:  │
        //  │  int indexQ2A = Array.IndexOf(soalId, "Q2A"); // = 1   │
        //  │  bool jawabanQ2A = jawaban[indexQ2A]; // baru bisa     │
        //  │  // ← ribet! 2 langkah hanya untuk ambil 1 nilai       │
        //  │                                                         │
        //  │  // kalau urutan berubah, index berubah → bug!         │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN Dictionary (langsung dan aman):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  _jawaban["Q1"]  = true;                                │
        //  │  _jawaban["Q2A"] = false;                               │
        //  │                                                         │
        //  │  // mau ambil jawaban Q2A? langsung!                   │
        //  │  bool jawabanQ2A = _jawaban["Q2A"]; // selesai 1 baris │
        //  │  // ← tidak perlu tahu posisi/index, pakai nama saja   │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  ── APA ITU "new Dictionary<string, bool>()"? ───────────
        //
        //  "new" = perintah MEMBUAT objek baru dari cetakannya.
        //  Dictionary itu OBJEK, bukan tipe sederhana.
        //  Tipe sederhana (int, bool, double) langsung ada begitu dideklarasi.
        //  Objek seperti Dictionary HARUS dibuat dulu dengan "new".
        //
        //  TANPA new (error karena null):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  private Dictionary<string, bool> _jawaban;              │
        //  │  // _jawaban = null (belum dibuat!)                      │
        //  │  _jawaban["Q1"] = true; // ERROR: NullReferenceException │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN new (aman, dictionary sudah dibuat dan siap pakai):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  private Dictionary<string, bool> _jawaban              │
        //  │      = new Dictionary<string, bool>(); // buat kosong   │
        //  │  _jawaban["Q1"] = true; // OK! sudah ada               │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        private Dictionary<string, bool> _jawaban = new Dictionary<string, bool>();


        // ────────────────────────────────────────────────────────────
        //  VARIABEL 2: _cf (Certainty Factor)
        //
        //  ── APA ITU double? ──────────────────────────────────────
        //
        //  C# punya beberapa tipe angka:
        //
        //  TIPE     CONTOH NILAI   UKURAN    KEGUNAAN
        //  ───────  ─────────────  ────────  ──────────────────────
        //  byte     0 - 255        1 byte    angka kecil positif
        //  int      -2M s.d. 2M   4 byte    bilangan bulat umum
        //  long     angka besar    8 byte    bilangan bulat besar
        //  float    3.14f          4 byte    desimal (kurang presisi)
        //  double   3.14159265     8 byte    desimal (lebih presisi)
        //  decimal  1.000000000    16 byte   desimal sangat presisi
        //
        //  Kita pakai double untuk CF karena:
        //  - CF adalah angka desimal (0.95, 0.93, dll)
        //  - Presisi double cukup untuk perhitungan CF
        //  - double lebih umum dipakai di matematika C#
        //
        //  TANPA double (pakai int, error):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  int cf = 0.93; // ERROR saat compile!                  │
        //  │  // int hanya bisa simpan bilangan bulat: 0, 1, 2, ...  │
        //  │  // 0.93 bukan bilangan bulat → tidak bisa!             │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN double (benar):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  double cf = 0.93; // OK! double bisa simpan desimal    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  _cf menyimpan pasangan seperti:
        //    "SkillTinggi"   → 0.93  (93% yakin skill tinggi)
        //    "SurvivalBagus" → 0.95  (95% yakin survival bagus)
        // ────────────────────────────────────────────────────────────
        private Dictionary<string, double> _cf = new Dictionary<string, double>();


        // ────────────────────────────────────────────────────────────
        //  VARIABEL 3: _alasan [FITUR BARU — Perbaikan Bug]
        //
        //  Menyimpan penjelasan kenapa difficulty tertentu dipilih.
        //  Tipe: Dictionary<string, string>
        //  KEY = nama difficulty, VALUE = kalimat penjelasan
        //
        //  Contoh isi setelah program jalan:
        //  "Difficulty:Hard" → "Clear tanpa mati dengan skill tinggi..."
        //
        //  Ini fitur yang TIDAK ADA di versi awal. Ditambahkan
        //  untuk membuat output lebih informatif dan mudah dipahami.
        // ────────────────────────────────────────────────────────────
        private Dictionary<string, string> _alasan = new Dictionary<string, string>();


        // ────────────────────────────────────────────────────────────
        //  VARIABEL 4: Log
        //
        //  ── APA ITU List<string>? ────────────────────────────────
        //
        //  List = daftar berurutan yang bisa bertambah KAPAN SAJA.
        //
        //  ── PERBANDINGAN: Array vs List vs Dictionary ─────────────
        //
        //  ARRAY (ukuran TETAP, tidak bisa tambah):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string[] log = new string[10]; // hanya bisa 10 item   │
        //  │  log[0] = "Rule A aktif";                               │
        //  │  log[1] = "Rule B aktif";                               │
        //  │  log[10] = "Rule K aktif"; // ERROR! melebihi batas     │
        //  │                                                         │
        //  │  Cocok untuk: data yang jumlahnya SUDAH DIKETAHUI pasti │
        //  │  Contoh: 7 hari dalam seminggu, 12 bulan dalam setahun  │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  LIST (ukuran FLEKSIBEL, bisa tambah terus):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  List<string> log = new List<string>();                 │
        //  │  log.Add("Rule A aktif");  // tambah kapan saja        │
        //  │  log.Add("Rule B aktif");                               │
        //  │  log.Add("Rule C aktif");  // tidak ada batas           │
        //  │  // log.Count = 3 (otomatis terhitung)                 │
        //  │                                                         │
        //  │  Cocok untuk: data yang jumlahnya TIDAK DIKETAHUI,     │
        //  │  bisa bertambah saat runtime.                           │
        //  │  Di sini: kita tidak tahu ada berapa rule yang aktif   │
        //  │  sebelum program jalan → pakai List!                   │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DICTIONARY (pasangan KEY-VALUE, akses cepat lewat key):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  Dictionary<string, bool> d = new Dictionary<..>();     │
        //  │  d["Q1"] = true;                                        │
        //  │  d["Q2"] = false;                                       │
        //  │  // ambil: d["Q1"] → langsung true, tidak perlu loop   │
        //  │                                                         │
        //  │  Cocok untuk: data yang perlu dicari BERDASARKAN NAMA   │
        //  │  (bukan posisi). Di sini: cari jawaban soal "Q1"       │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  RINGKASAN KAPAN PAKAI APA:
        //  Jumlah tetap + akses by index → Array
        //  Jumlah dinamis + akses by index → List
        //  Akses by nama (key) → Dictionary
        //
        //  Log menggunakan List karena kita tidak tahu akan ada
        //  berapa banyak rule yang aktif sebelum program jalan.
        //
        //  ── KENAPA Log adalah "public"? ───────────────────────────
        //
        //  Karena class lain (InferenceEngine) perlu menambahkan
        //  catatan ke Log dari luar class WorkingMemory.
        //  Kalau "private", InferenceEngine tidak bisa akses.
        // ────────────────────────────────────────────────────────────
        public List<string> Log = new List<string>();


        // ────────────────────────────────────────────────────────────
        //  METHOD 1: SimpanJawaban
        //
        //  ── APA ITU Method? ──────────────────────────────────────
        //
        //  Method = fungsi / aksi yang bisa dilakukan oleh class.
        //  Ibaratnya: tombol di mesin. Tekan tombol → sesuatu terjadi.
        //
        //  Format:
        //  [akses] [tipe_return] NamaMethod(tipe param, tipe param)
        //
        //  ── APA ITU "void"? ──────────────────────────────────────
        //
        //  "void" = method ini tidak mengembalikan nilai apapun.
        //
        //  VOID (hanya lakukan sesuatu):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public void SimpanJawaban(string id, bool val)         │
        //  │  {   _jawaban[id] = val;  }                             │
        //  │                                                         │
        //  │  wm.SimpanJawaban("Q1", true); // OK                   │
        //  │  var x = wm.SimpanJawaban("Q1", true); // ERROR!       │
        //  │  // void tidak kembalikan nilai, tidak bisa disimpan    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  PUNYA RETURN (kembalikan nilai):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public bool Ya(string id)                              │
        //  │  {   return _jawaban[id];  }                            │
        //  │                                                         │
        //  │  bool hasil = wm.Ya("Q1"); // OK! nilai dikembalikan   │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        public void SimpanJawaban(string id, bool val)
        {
            _jawaban[id] = val;
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 2: Ya
        //
        //  ── APA ITU "&&" (AND)? ──────────────────────────────────
        //
        //  "&&" = semua kondisi harus BENAR agar hasilnya benar.
        //
        //  Tabel Kebenaran &&:
        //  true  && true  = true   (keduanya benar)
        //  true  && false = false  (salah satu salah)
        //  false && true  = false
        //  false && false = false
        //
        //  ── KENAPA perlu 2 kondisi, bukan langsung ambil saja? ───
        //
        //  TANPA double-check (BERBAHAYA — bisa crash):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public bool Ya(string id)                              │
        //  │  {                                                      │
        //  │      return _jawaban[id];                               │
        //  │  }                                                      │
        //  │  // MASALAH: kalau id = "Q99" yang belum pernah         │
        //  │  // dijawab, _jawaban["Q99"] melempar:                  │
        //  │  // KeyNotFoundException → program CRASH!               │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN double-check (AMAN — tidak crash):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public bool Ya(string id)                              │
        //  │  {                                                      │
        //  │      return _jawaban.ContainsKey(id) // cek ada dulu   │
        //  │          && _jawaban[id];    // baru ambil nilainya    │
        //  │  }                                                      │
        //  │  // kalau key tidak ada → ContainsKey = false           │
        //  │  // "&&" langsung return false TANPA cek kondisi kedua  │
        //  │  // Ini namanya SHORT-CIRCUIT EVALUATION                 │
        //  │  // Tidak pernah crash karena tidak pernah akses key    │
        //  │  // yang tidak ada                                       │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  .ContainsKey(key) = cek apakah key ada di dictionary.
        //  Return true/false.
        // ────────────────────────────────────────────────────────────
        public bool Ya(string id)
        {
            return _jawaban.ContainsKey(id) && _jawaban[id];
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 3: Tidak
        //
        //  ── APA ITU "!" (NOT)? ───────────────────────────────────
        //
        //  "!" = operator kebalikan / negasi.
        //  !true  = false
        //  !false = true
        //
        //  TANPA "!" (harus tulis kondisi panjang):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (_jawaban[id] == false) { ... }  // 5 kata          │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN "!" (lebih singkat):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (!_jawaban[id]) { ... }  // 1 karakter, sama artinya│
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Catatan: !_jawaban[id] SAMA PERSIS dengan _jawaban[id] == false
        // ────────────────────────────────────────────────────────────
        public bool Tidak(string id)
        {
            return _jawaban.ContainsKey(id) && !_jawaban[id];
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 4: SimpanCF
        //
        //  ── APA ITU CF (Certainty Factor)? ──────────────────────
        //
        //  CF = Tingkat keyakinan. Angka antara 0.0 dan 1.0.
        //  0.0  = tidak yakin sama sekali
        //  0.5  = 50% yakin
        //  1.0  = yakin 100%
        //
        //  Dibuat oleh Shortliffe & Buchanan (1975) untuk sistem
        //  pakar MYCIN (diagnosa penyakit infeksi bakteri).
        //
        //  ── KENAPA DIGABUNG, BUKAN LANGSUNG DITIMPA? ────────────
        //
        //  Bayangkan kamu punya 2 saksi yang melihat kejadian:
        //  Saksi 1: "Saya 80% yakin pelakunya adalah A"
        //  Saksi 2: "Saya 70% yakin pelakunya adalah A"
        //
        //  Apakah keyakinan kita tetap 80%? Tidak!
        //  Dua saksi = lebih yakin dari satu saksi.
        //
        //  TANPA penggabungan (bukti saksi 1 hilang!):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  _cf["A"] = 0.80;  // saksi 1                          │
        //  │  _cf["A"] = 0.70;  // saksi 2 MENIMPA saksi 1!         │
        //  │  // hasil: 0.70  ← bukti saksi 1 HILANG, SALAH!        │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN rumus MYCIN (kedua bukti digabung):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  _cf["A"] = 0.80;  // saksi 1 masuk                    │
        //  │  // saksi 2 masuk → gabung pakai MYCIN:                │
        //  │  // 0.80 + 0.70 × (1 - 0.80)                           │
        //  │  // = 0.80 + 0.70 × 0.20                               │
        //  │  // = 0.80 + 0.14 = 0.94                               │
        //  │  _cf["A"] = 0.94;  // naik! kedua bukti masuk          │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Sifat penting rumus MYCIN:
        //  Hasilnya SELALU lebih besar dari sebelumnya (keyakinan naik)
        //  Hasilnya TIDAK PERNAH mencapai 1.0 (tidak ada yang 100% pasti)
        //
        //  ── APA ITU Math.Max dan Math.Min? ───────────────────────
        //
        //  Math.Max(a, b) = pilih nilai TERBESAR antara a dan b
        //  Math.Min(a, b) = pilih nilai TERKECIL antara a dan b
        //
        //  Dipakai untuk "menjepit" cf agar selalu 0.0 - 1.0:
        //
        //  TANPA clamp (cf bisa keluar batas):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  _cf[key] = cf;  // kalau cf = 1.5? Tersimpan!          │
        //  │  // CF lebih dari 1.0 tidak masuk akal!                 │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN clamp (selalu terjaga 0.0 - 1.0):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  cf = Math.Max(0.0, Math.Min(1.0, cf));                 │
        //  │  //                               ^^ dulu pastikan ≤1   │
        //  │  //        ^^ lalu pastikan ≥0                          │
        //  │  // contoh: cf = 1.5                                    │
        //  │  // Math.Min(1.0, 1.5) = 1.0  → tidak lebih dari 1     │
        //  │  // Math.Max(0.0, 1.0) = 1.0  → aman                   │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        public void SimpanCF(string key, double cf)
        {
            cf = Math.Max(0.0, Math.Min(1.0, cf));
            if (_cf.ContainsKey(key))
            {
                double lama = _cf[key];
                _cf[key] = lama + cf * (1.0 - lama);
            }
            else
            {
                _cf[key] = cf;
            }
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 5: GetCF
        //
        //  ── APA ITU OPERATOR TERNARY "? :"? ──────────────────────
        //
        //  Ternary = cara singkat menulis if-else dalam SATU BARIS.
        //  Format: kondisi ? nilai_jika_true : nilai_jika_false
        //
        //  TANPA ternary (8 baris):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public double GetCF(string key)                        │
        //  │  {                                                      │
        //  │      if (_cf.ContainsKey(key))                          │
        //  │      {                                                  │
        //  │          return _cf[key];                               │
        //  │      }                                                  │
        //  │      else                                               │
        //  │      {                                                  │
        //  │          return 0.0;                                    │
        //  │      }                                                  │
        //  │  }                                                      │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN ternary (4 baris, HASIL IDENTIK):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public double GetCF(string key)                        │
        //  │  {                                                      │
        //  │      return _cf.ContainsKey(key) ? _cf[key] : 0.0;     │
        //  │  }  // kalau ada → return nilainya, kalau tidak → 0.0  │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Ternary cocok untuk kondisi sederhana yang hasilnya
        //  hanya satu dari dua pilihan. Tidak cocok untuk kondisi
        //  yang kompleks — gunakan if-else biasa kalau rumit.
        // ────────────────────────────────────────────────────────────
        public double GetCF(string key)
        {
            return _cf.ContainsKey(key) ? _cf[key] : 0.0;
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 6: Ada
        //
        //  Cek apakah fakta sudah ada DAN nilainya lebih dari 0.
        //
        //  ── KENAPA perlu cek > 0, tidak cukup ContainsKey saja? ─
        //
        //  TANPA cek > 0 (bisa memberikan hasil yang salah):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public bool Ada(string key)                            │
        //  │  {   return _cf.ContainsKey(key);  }                   │
        //  │                                                         │
        //  │  // Masalah: Bayangkan karena suatu bug,               │
        //  │  // _cf["SkillTinggi"] tersimpan sebagai 0.0           │
        //  │  // (tidak ada buktinya sama sekali).                   │
        //  │  // ContainsKey("SkillTinggi") = TRUE ← SALAH!         │
        //  │  // Sistem mengira SkillTinggi ada, padahal CF = 0!    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN cek > 0 (hanya true kalau benar ada buktiya):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public bool Ada(string key)                            │
        //  │  {   return _cf.ContainsKey(key) && _cf[key] > 0;  }   │
        //  │  // _cf["SkillTinggi"] = 0.0 → Ada() = FALSE ← benar! │
        //  │  // _cf["SkillTinggi"] = 0.93 → Ada() = TRUE ← benar! │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        public bool Ada(string key)
        {
            return _cf.ContainsKey(key) && _cf[key] > 0;
        }

        // ── Method 7: Ambil Semua Fakta CF ───────────────────────
        //
        //  Dipakai saat menampilkan semua indikator di akhir
        public Dictionary<string, double> SemuaCF()
        {
            return _cf;
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 8: SimpanAlasan [FITUR BARU]
        //
        //  ── KENAPA "if (!_alasan.ContainsKey(key))"? ─────────────
        //
        //  Kita hanya mau simpan alasan PERTAMA yang masuk.
        //  Kenapa pertama? Karena rule dengan CF lebih tinggi
        //  biasanya dijalankan lebih dahulu. Alasan pertama
        //  = dari rule yang paling kuat buktinya.
        //
        //  TANPA pengecekan (alasan bisa ditimpa):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public void SimpanAlasan(string key, string alasan)    │
        //  │  {   _alasan[key] = alasan;  }  // SELALU timpa         │
        //  │                                                         │
        //  │  // rule HARD pertama (CF 0.90): "Clear tanpa mati..."  │
        //  │  // rule HARD kedua  (CF 0.83): "Mati sedikit tapi..." │
        //  │  // ← alasan pertama yang lebih kuat HILANG!           │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN pengecekan (alasan pertama dipertahankan):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  public void SimpanAlasan(string key, string alasan)    │
        //  │  {                                                      │
        //  │      if (!_alasan.ContainsKey(key))  // belum ada?     │
        //  │          _alasan[key] = alasan;       // baru simpan   │
        //  │  }  // sudah ada? → tidak ditimpa, aman               │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  "!" di depan ContainsKey = "kalau TIDAK ada di dalam"
        // ────────────────────────────────────────────────────────────
        public void SimpanAlasan(string key, string alasan)
        {
            if (!_alasan.ContainsKey(key))
                _alasan[key] = alasan;
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD 9: GetAlasan [FITUR BARU]
        //
        //  Ambil alasan yang sudah disimpan.
        //  Kalau tidak ada → kembalikan "-" sebagai default.
        //  Memakai operator ternary (lihat penjelasan di GetCF).
        // ────────────────────────────────────────────────────────────
        public string GetAlasan(string key)
        {
            return _alasan.ContainsKey(key) ? _alasan[key] : "-";
        }
    }


    // ================================================================
    //  CLASS 2 — Rule
    //  ────────────────────────────────────────────────────────────────
    //  Fungsi: Menyimpan SATU aturan pakar. Bentuknya: JIKA → MAKA
    //
    //  ── APA ITU LAMBDA "wm => ..."? ──────────────────────────────
    //
    //  Lambda = fungsi mini tanpa nama yang ditulis langsung di kode.
    //  Format: parameter => ekspresi
    //
    //  KENAPA perlu lambda? Karena kita ingin menyimpan FUNGSINYA
    //  (bukan hasilnya), supaya bisa dipanggil nanti kapan saja.
    //
    //  TANPA lambda (harus buat method terpisah untuk tiap rule):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  // untuk satu rule, harus buat DUA method terpisah:        │
    //  │  bool CekTidakMati(WorkingMemory wm)                        │
    //  │  {   return wm.Ya("Q1");  }                                 │
    //  │                                                             │
    //  │  void SimpanSurvivalBagus(WorkingMemory wm)                 │
    //  │  {   wm.SimpanCF("SurvivalBagus", 0.95);  }                │
    //  │                                                             │
    //  │  // kemudian daftarkan ke Rule:                             │
    //  │  new Rule("nama", CekTidakMati, SimpanSurvivalBagus)        │
    //  │                                                             │
    //  │  // Bayangkan ada 30+ rule — butuh 60+ method terpisah!    │
    //  │  // ← sangat tidak efisien                                  │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN lambda (ringkas, langsung di tempat):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  new Rule(                                                  │
    //  │      "nama",                                                │
    //  │      wm => wm.Ya("Q1"),                      // kondisi    │
    //  │      wm => wm.SimpanCF("SurvivalBagus", 0.95) // aksi     │
    //  │  )                                                          │
    //  │  // ← langsung jelas kondisinya apa dan aksinya apa        │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  ── APA ITU Func<WorkingMemory, bool>? ───────────────────────
    //
    //  Ini adalah TIPE DATA untuk menyimpan sebuah fungsi/lambda.
    //  Func<X, Y> = fungsi yang terima X dan menghasilkan Y.
    //
    //  TANPA Func (hanya simpan nilai, tidak bisa dipanggil nanti):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  bool _kondisi = wm.Ya("Q1");   // ini NILAINYA saat itu   │
    //  │  // contoh: true atau false → sudah tetap                  │
    //  │  // tidak bisa dipanggil ulang nanti dengan wm berbeda!    │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN Func (simpan FUNGSINYA, panggil kapan saja):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  Func<WorkingMemory, bool> _kondisi = wm => wm.Ya("Q1");   │
    //  │  // ini menyimpan FUNGSI itu sendiri, bukan hasilnya       │
    //  │  bool hasil1 = _kondisi(wmA); // cek dengan wmA            │
    //  │  bool hasil2 = _kondisi(wmB); // cek dengan wmB berbeda    │
    //  │  // ← bisa dipanggil berkali-kali dengan WM yang berbeda   │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  ── APA ITU Action<WorkingMemory>? ───────────────────────────
    //
    //  Action<X> = fungsi yang terima X tapi tidak kembalikan nilai.
    //  Mirip Func<X, void> — dipakai untuk aksi yang tidak return.
    //
    //  TANPA Action (harus pakai Func yang return sesuatu):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  // kalau pakai Func, harus ada return value                │
    //  │  Func<WorkingMemory, bool> _aksi =                         │
    //  │      wm => { wm.SimpanCF("SurvivalBagus", 0.95);          │
    //  │              return true; }; // dipaksa return sesuatu!    │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN Action (tidak perlu return):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  Action<WorkingMemory> _aksi =                              │
    //  │      wm => wm.SimpanCF("SurvivalBagus", 0.95);             │
    //  │  // tidak perlu return apapun — lebih natural               │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  ── APA ITU "{ get; private set; }"? ────────────────────────
    //
    //  Property = cara akses variabel yang lebih terkontrol.
    //  "get"         = boleh DIBACA dari luar class
    //  "private set" = hanya boleh DIUBAH dari dalam class ini
    //
    //  TANPA property (variabel publik, bebas diubah siapa saja):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  public string Nama;   // bebas diubah dari mana saja      │
    //  │  r.Nama = "diubah!";   // bisa! berbahaya                  │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN property get/private set (dibaca boleh, diubah tidak):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  public string Nama { get; private set; }                  │
    //  │  Console.Write(r.Nama); // baca → OK                       │
    //  │  r.Nama = "diubah!";   // ubah dari luar → ERROR!          │
    //  │  // hanya constructor di dalam class Rule yang bisa ubah   │
    //  └──────────────────────────────────────────────────────────────┘
    // ================================================================
    class Rule
    {
        public string Nama { get; private set; }
        public bool SudahJalan { get; set; }

        private Func<WorkingMemory, bool> _kondisi;
        private Action<WorkingMemory> _aksi;

        // ────────────────────────────────────────────────────────────
        //  CONSTRUCTOR
        //
        //  Constructor = method khusus yang OTOMATIS dipanggil
        //  saat kita menulis "new Rule(...)".
        //
        //  CIRI KHAS constructor:
        //  - Namanya PERSIS SAMA dengan nama class (Rule)
        //  - Tidak punya tipe return (bukan void, bukan int, dll)
        //
        //  TANPA constructor (set variabel satu per satu, bisa lupa):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  var r = new Rule();            // buat objek kosong    │
        //  │  r.Nama       = "nama rule";   // set manual           │
        //  │  r.SudahJalan = false;         // set manual           │
        //  │  // r._kondisi = ...;  ERROR! private, tidak bisa akses │
        //  │  // r._aksi    = ...;  ERROR! private, tidak bisa akses │
        //  │  // ← tidak mungkin set _kondisi dan _aksi dari luar!   │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN constructor (semua wajib diisi, tidak bisa lupa):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  var r = new Rule(           // panggil constructor     │
        //  │      "nama rule",            // Nama                   │
        //  │      wm => wm.Ya("Q1"),      // _kondisi              │
        //  │      wm => wm.SimpanCF(...)  // _aksi                 │
        //  │  );  // kompiler paksa isi semua — tidak bisa lupa      │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        public Rule(string nama, Func<WorkingMemory, bool> kondisi, Action<WorkingMemory> aksi)
        {
            Nama = nama;
            SudahJalan = false;
            _kondisi = kondisi;
            _aksi = aksi;
        }

        public bool KondisiTerpenuhi(WorkingMemory wm) => _kondisi(wm);
        public void Jalankan(WorkingMemory wm) => _aksi(wm);
    }


    // ================================================================
    //  CLASS 3 — KnowledgeBase
    //  ────────────────────────────────────────────────────────────────
    //  Fungsi: Gudang semua pengetahuan pakar.
    //
    //  ── APA ITU "static class"? ──────────────────────────────────
    //
    //  Class biasa perlu di-new() dulu sebelum dipakai:
    //    var kb = new KnowledgeBase();  // baru bisa pakai
    //    kb.Pertanyaan["Q1"]
    //
    //  Static class langsung bisa dipakai tanpa new:
    //    KnowledgeBase.Pertanyaan["Q1"]  // langsung!
    //
    //  TANPA static (perlu new, bisa buat banyak copy yang boros):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  var kb1 = new KnowledgeBase(); // copy 1                   │
    //  │  var kb2 = new KnowledgeBase(); // copy 2 — boros memori!   │
    //  │  // padahal isinya identik semua                            │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN static (satu copy untuk seluruh program):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  KnowledgeBase.Pertanyaan["Q1"]; // dari class manapun bisa │
    //  │  // hanya satu copy di memori, tidak bisa di-new            │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  Static cocok untuk: data global yang tidak perlu instance,
    //  seperti tabel, konstanta, dan fungsi utilitas.
    // ================================================================
    static class KnowledgeBase
    {
        // ── Teks Pertanyaan ──────────────────────────────────────
        //
        //  "public static" = bisa diakses dari mana saja tanpa new.
        //  Langsung bisa: KnowledgeBase.Pertanyaan["Q1"]
        public static Dictionary<string, string> Pertanyaan =
            new Dictionary<string, string>()
        {
            { "Q1",  "Player clear dungeon tanpa mati sama sekali?"           },
            { "Q2A", "Dungeon selesai dalam waktu kurang dari 10 menit?"      },
            { "Q2B", "Player mati lebih dari 3 kali?"                         },
            { "Q3A", "HP yang tersisa lebih dari 70%?"                        },
            { "Q3B", "HP yang tersisa lebih dari 50%?"                        },
            { "Q3C", "Level karakter di bawah level 5?"                       },
            { "Q3D", "Player menggunakan lebih dari 3 potion?"                },
            { "Q4A", "Potion yang dipakai kurang dari 2?"                     },
            { "Q4B", "Level karakter level 8 ke atas?"                        },
            { "Q4C", "Player menggunakan lebih dari 3 potion selama dungeon?" },
            { "Q4D", "Level karakter di atas level 6?"                        },
            { "Q4E", "Ini dungeon pertama kali yang dimainkan player?"        },
            { "Q4F", "Player sering terkena serangan boss?"                   },
            { "Q4G", "HP yang tersisa kurang dari 30%?"                       },
            { "Q4H", "Waktu clear dungeon antara 15 sampai 20 menit?"         },
        };


        // ── Pohon Soal ───────────────────────────────────────────
        //
        //  Peta: "Setelah jawab soal X dengan Y/N, soal berikutnya apa?"
        //
        //  ── KENAPA Dictionary, bukan if-else bertingkat? ─────────
        //
        //  TANPA Dictionary (if-else bertingkat — sangat panjang):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (soal == "Q1") {                                    │
        //  │      if (jawab) soal = "Q2A";                          │
        //  │      else       soal = "Q2B";                          │
        //  │  } else if (soal == "Q2A") {                           │
        //  │      if (jawab) soal = "Q3A";                          │
        //  │      else       soal = "Q3B";                          │
        //  │  } else if ...  // terus sampai 14 kondisi!            │
        //  │  // ← 30+ baris hanya untuk navigasi soal!             │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN Dictionary (ringkas dan mudah diubah):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string key = soal + (jawab ? "|Y" : "|N");             │
        //  │  // contoh: "Q1" + "|Y" = "Q1|Y"                       │
        //  │  PohonSoal.TryGetValue(key, out soalBerikutnya);        │
        //  │  // ← cukup 2 baris untuk semua navigasi!              │
        //  │  // mau tambah soal baru? cukup tambah 2 baris di tabel│
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Soal level 4 (Q4A-Q4H) TIDAK ADA di sini karena setelah
        //  level 4 tidak ada soal lagi (ujung pohon).
        //  Kalau dicari: "Q4A|Y" → null → soal = null → loop berhenti.
        public static Dictionary<string, string> PohonSoal =
            new Dictionary<string, string>()
        {
            { "Q1|Y",  "Q2A" }, { "Q1|N",  "Q2B" },
            { "Q2A|Y", "Q3A" }, { "Q2A|N", "Q3B" },
            { "Q2B|Y", "Q3C" }, { "Q2B|N", "Q3D" },
            { "Q3A|Y", "Q4A" }, { "Q3A|N", "Q4B" },
            { "Q3B|Y", "Q4C" }, { "Q3B|N", "Q4D" },
            { "Q3C|Y", "Q4E" }, { "Q3C|N", "Q4F" },
            { "Q3D|Y", "Q4G" }, { "Q3D|N", "Q4H" },
        };


        // ── Rumus MYCIN ──────────────────────────────────────────
        //
        //  Rumus: CF(A, B) = A + B × (1 - A)
        //
        //  Ilustrasi kenapa rumus ini masuk akal:
        //  Kamu 80% yakin akan hujan.
        //  Lalu temanmu bilang dia 70% yakin akan hujan.
        //  Apakah keyakinanmu tetap 80%? Tidak! Lebih yakin lagi.
        //  CF(0.80, 0.70) = 0.80 + 0.70 × (1 - 0.80) = 0.94
        //
        //  Properti rumus:
        //  CF(A, B) selalu > A dan > B (keyakinan selalu naik)
        //  CF(A, B) selalu < 1.0 (tidak pernah 100% yakin)
        //  CF(A, 0) = A (kalau tidak ada bukti baru, tidak berubah)
        //
        //  TANPA pengecekan a<=0 dan b<=0:
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  return Math.Round(a + b * (1.0 - a), 4);               │
        //  │  // kalau a = 0, b = 0.9:                               │
        //  │  // 0 + 0.9 × (1 - 0) = 0.9 ← secara matematis benar  │
        //  │  // tapi dari sisi logika: kalau a tidak ada, harusnya  │
        //  │  // return b langsung — lebih mudah dibaca              │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN pengecekan (lebih eksplisit niatnya):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (a <= 0) return b;  // A tidak ada? pakai B saja   │
        //  │  if (b <= 0) return a;  // B tidak ada? pakai A saja   │
        //  │  return Math.Round(a + b * (1.0 - a), 4); // gabung    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Math.Round(x, 4) = bulatkan x sampai 4 angka desimal
        //  Contoh: 0.996511 → 0.9965
        public static double CF(double a, double b)
        {
            if (a <= 0) return b;
            if (b <= 0) return a;
            return Math.Round(a + b * (1.0 - a), 4);
        }


        // ── BuatSemuaRule ────────────────────────────────────────
        //
        //  Membuat dan mengembalikan List berisi SEMUA rule.
        //
        //  ── APA ITU "var"? ─────────────────────────────────────
        //
        //  "var" = C# otomatis menebak tipe data dari konteks.
        //  Ini disebut TYPE INFERENCE.
        //
        //  TANPA var (harus tulis tipe secara eksplisit):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  List<Rule> R = new List<Rule>();                       │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN var (C# tebak sendiri tipenya = List<Rule>):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  var R = new List<Rule>(); // lebih singkat, sama persis │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Catatan: var HANYA bisa di dalam method, tidak untuk
        //  variabel class. Dan tipe tetap STATIS (sekali terbentuk,
        //  tidak bisa berubah). var bukan seperti Python yang dinamis.
        //
        //  ── KENAPA BuatSemuaRule mengembalikan List<Rule>? ───────
        //
        //  TANPA List (butuh array dengan ukuran tetap):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  Rule[] rules = new Rule[42]; // harus tahu jumlah pasti│
        //  │  rules[0] = new Rule(...);                               │
        //  │  rules[1] = new Rule(...);                               │
        //  │  // mau tambah rule baru? harus ubah angka 42 juga!     │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN List (fleksibel, tinggal .Add()):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  var R = new List<Rule>();                               │
        //  │  R.Add(new Rule(...)); // tambah berapa pun bisa        │
        //  │  R.Add(new Rule(...));                                   │
        //  │  // mau tambah rule baru? tinggal R.Add() baris baru    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  ── CARA BACA SATU RULE ───────────────────────────────────
        //
        //  R.Add(new Rule(
        //    "nama rule",        ← untuk log dan identifikasi grup
        //    wm => [kondisi],   ← JIKA ini benar di WM ...
        //    wm => [aksi]        ← MAKA lakukan ini ke WM
        //  ));
        //
        //  "wm" = nama parameter lambda (boleh nama apa saja,
        //         konvensi pakai "wm" singkatan WorkingMemory)
        //
        //  Operator yang sering dipakai di kondisi:
        //  wm.Ya("Q1")     → soal Q1 dijawab Ya (true)
        //  wm.Tidak("Q1")  → soal Q1 dijawab Tidak (false)
        //  wm.Ada("X")     → fakta X ada di WM dan CF > 0
        //  wm.GetCF("X")   → ambil nilai CF fakta X dari WM
        //  &&              → DAN — semua kondisi harus benar
        //  ||              → ATAU — cukup satu kondisi yang benar
        public static List<Rule> BuatSemuaRule()
        {
            var R = new List<Rule>();

            // ────────────────────────────────────────────────────
            //  GRUP 1 — Jawaban User → Indikator Performa
            //
            //  Rule di Grup 1 mengubah jawaban Y/N menjadi
            //  fakta-fakta indikator di WorkingMemory.
            //
            //  Contoh alur satu rule:
            //  User jawab Q1=Ya, Q2A=Ya
            //  → Rule "Tidak mati + cepat → skill tinggi" aktif
            //  → fakta "SkillTinggi" CF=0.93 masuk ke WM
            // ────────────────────────────────────────────────────

            R.Add(new Rule(
                "Tidak mati → survival bagus",
                wm => wm.Ya("Q1"),
                wm => wm.SimpanCF("SurvivalBagus", 0.95)
            ));
            R.Add(new Rule(
                "Tidak mati + cepat → skill tinggi",
                wm => wm.Ya("Q1") && wm.Ya("Q2A"),
                wm => wm.SimpanCF("SkillTinggi", 0.93)
            ));
            R.Add(new Rule(
                "Tidak mati + lambat → skill sedang",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A"),
                wm => wm.SimpanCF("SkillSedang", 0.75)
            ));
            R.Add(new Rule(
                "Mati lebih dari 3x → survival buruk",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B"),
                wm => wm.SimpanCF("SurvivalBuruk", 0.92)
            ));
            R.Add(new Rule(
                "Mati 1-3x → survival cukup",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B"),
                wm => wm.SimpanCF("SurvivalCukup", 0.70)
            ));
            R.Add(new Rule(
                "HP lebih 70% + tidak mati + cepat → resource sempurna",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Ya("Q3A"),
                wm => wm.SimpanCF("ResourceSempurna", 0.92)
            ));
            R.Add(new Rule(
                "HP kurang 70% + tidak mati + cepat → resource baik",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Tidak("Q3A"),
                wm => wm.SimpanCF("ResourceBaik", 0.78)
            ));
            R.Add(new Rule(
                "HP lebih 50% + lambat → resource cukup",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Ya("Q3B"),
                wm => wm.SimpanCF("ResourceCukup", 0.72)
            ));
            R.Add(new Rule(
                "HP kurang 50% + lambat → resource buruk",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Tidak("Q3B"),
                wm => wm.SimpanCF("ResourceBuruk", 0.80)
            ));
            R.Add(new Rule(
                "Level kurang dari 5 + mati banyak → underleveled",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Ya("Q3C"),
                wm => wm.SimpanCF("Underleveled", 0.90)
            ));
            R.Add(new Rule(
                "Level 5 ke atas + mati banyak → skill kurang",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Tidak("Q3C"),
                wm => wm.SimpanCF("SkillKurang", 0.85)
            ));
            R.Add(new Rule(
                "Boros potion + mati sedikit → resource buruk",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Ya("Q3D"),
                wm => wm.SimpanCF("ResourceBuruk", 0.82)
            ));
            R.Add(new Rule(
                "Hemat potion + mati sedikit → resource baik",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Tidak("Q3D"),
                wm => wm.SimpanCF("ResourceBaik", 0.80)
            ));
            R.Add(new Rule(
                "Potion kurang dari 2 → efisiensi sempurna",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Ya("Q3A") && wm.Ya("Q4A"),
                wm => wm.SimpanCF("EfisiensiSempurna", 0.95)
            ));
            R.Add(new Rule(
                "Potion 2-3 → efisiensi baik",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Ya("Q3A") && wm.Tidak("Q4A"),
                wm => wm.SimpanCF("EfisiensiBaik", 0.82)
            ));
            R.Add(new Rule(
                "Level 8 ke atas → pengalaman tinggi",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Tidak("Q3A") && wm.Ya("Q4B"),
                wm => wm.SimpanCF("PengalamanTinggi", 0.88)
            ));
            R.Add(new Rule(
                "Level di bawah 8 → pengalaman sedang",
                wm => wm.Ya("Q1") && wm.Ya("Q2A") && wm.Tidak("Q3A") && wm.Tidak("Q4B"),
                wm => wm.SimpanCF("PengalamanSedang", 0.65)
            ));
            R.Add(new Rule(
                "Boros potion + HP cukup → tidak efisien",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Ya("Q3B") && wm.Ya("Q4C"),
                wm => wm.SimpanCF("TidakEfisien", 0.78)
            ));
            R.Add(new Rule(
                "Hemat potion + HP cukup → efisiensi baik",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Ya("Q3B") && wm.Tidak("Q4C"),
                wm => wm.SimpanCF("EfisiensiBaik", 0.80)
            ));
            R.Add(new Rule(
                "Level di atas 6 + lambat → pengalaman cukup",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Tidak("Q3B") && wm.Ya("Q4D"),
                wm => wm.SimpanCF("PengalamanCukup", 0.75)
            ));
            R.Add(new Rule(
                "Level 6 ke bawah + lambat → pengalaman kurang",
                wm => wm.Ya("Q1") && wm.Tidak("Q2A") && wm.Tidak("Q3B") && wm.Tidak("Q4D"),
                wm => wm.SimpanCF("PengalamanKurang", 0.80)
            ));
            R.Add(new Rule(
                "Dungeon pertama + underleveled → newbie",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Ya("Q3C") && wm.Ya("Q4E"),
                wm => wm.SimpanCF("Newbie", 0.95)
            ));
            R.Add(new Rule(
                "Bukan pertama + underleveled → perlu naik level",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Ya("Q3C") && wm.Tidak("Q4E"),
                wm => wm.SimpanCF("PerluNaikLevel", 0.85)
            ));
            R.Add(new Rule(
                "Sering kena hit + mati banyak → skill sangat kurang",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Tidak("Q3C") && wm.Ya("Q4F"),
                wm => wm.SimpanCF("SkillSangatKurang", 0.88)
            ));
            R.Add(new Rule(
                "Jarang kena hit + mati banyak → sedikit kurang",
                wm => wm.Tidak("Q1") && wm.Ya("Q2B") && wm.Tidak("Q3C") && wm.Tidak("Q4F"),
                wm => wm.SimpanCF("SedikitKurang", 0.65)
            ));
            R.Add(new Rule(
                "HP kurang 30% + boros potion → hampir kalah",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Ya("Q3D") && wm.Ya("Q4G"),
                wm => wm.SimpanCF("HampirKalah", 0.85)
            ));
            R.Add(new Rule(
                "HP 30% ke atas + boros potion → cukup bertahan",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Ya("Q3D") && wm.Tidak("Q4G"),
                wm => wm.SimpanCF("CukupBertahan", 0.70)
            ));
            R.Add(new Rule(
                "Clear 15-20 menit → performa sedang",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Tidak("Q3D") && wm.Ya("Q4H"),
                wm => wm.SimpanCF("PerformaSedang", 0.72)
            ));
            R.Add(new Rule(
                "Clear cepat + hemat potion → performa baik",
                wm => wm.Tidak("Q1") && wm.Tidak("Q2B") && wm.Tidak("Q3D") && wm.Tidak("Q4H"),
                wm => wm.SimpanCF("PerformaBaik", 0.82)
            ));

            // ────────────────────────────────────────────────────
            //  GRUP 2 — Indikator → Difficulty (Rule Chaining)
            //
            //  ── APA ITU RULE CHAINING? ───────────────────────
            //
            //  Rule chaining = output rule A jadi input rule B.
            //  Grup 1 menghasilkan indikator (SkillTinggi, dll)
            //  Grup 2 membaca indikator tersebut → hasilkan difficulty
            //
            //  TANPA chaining (cek langsung dari jawaban mentah):
            //  ┌──────────────────────────────────────────────────┐
            //  │  // untuk LEGENDARY harus cek 4 jawaban sekaligus│
            //  │  wm => wm.Ya("Q1") && wm.Ya("Q2A")             │
            //  │      && wm.Ya("Q3A") && wm.Ya("Q4A"),           │
            //  │  // masalah: sangat kaku — hanya satu kombinasi  │
            //  │  // tidak bisa menangani variasi atau data parsial│
            //  └──────────────────────────────────────────────────┘
            //
            //  DENGAN chaining (cek indikator yang sudah diolah):
            //  ┌──────────────────────────────────────────────────┐
            //  │  wm => wm.Ada("SurvivalBagus")                  │
            //  │      && wm.Ada("SkillTinggi")                    │
            //  │      && wm.Ada("ResourceSempurna")               │
            //  │      && wm.Ada("EfisiensiSempurna"),             │
            //  │  // lebih mudah dibaca — nama indikator jelas    │
            //  │  // Grup 1 sudah handle semua logika detailnya   │
            //  └──────────────────────────────────────────────────┘
            //
            //  ── CARA HITUNG CF DIFFICULTY ─────────────────────
            //
            //  1. Mulai gabungkan CF dua indikator pertama
            //  2. Tambahkan indikator lain satu per satu
            //  3. Kalikan bobot kepercayaan pakar (misal 0.97)
            //  4. Simpan sebagai "Difficulty:XXX"
            //  5. Simpan juga alasannya [BARU]
            //
            //  Contoh perhitungan LEGENDARY:
            //  cf = CF(SurvivalBagus=0.95, SkillTinggi=0.93)
            //     = 0.95 + 0.93 × (1-0.95) = 0.9965
            //  cf = CF(0.9965, ResourceSempurna=0.92)
            //     = 0.9965 + 0.92 × (1-0.9965) = 0.9997
            //  cf = CF(0.9997, EfisiensiSempurna=0.95)
            //     = 0.9999
            //  × bobot 0.97 → Difficulty:Legendary ≈ 0.97
            //
            //  ── KENAPA ADA "if (wm.Ada(...))"? ───────────────
            //
            //  Karena user mungkin tidak menjawab semua 4 soal.
            //  Kalau data parsial, beberapa indikator mungkin tidak ada.
            //
            //  TANPA if (paksa ambil walau tidak ada → CF = 0):
            //  ┌──────────────────────────────────────────────────┐
            //  │  cf = CF(cf, wm.GetCF("EfisiensiBaik"));        │
            //  │  // EfisiensiBaik tidak ada → GetCF return 0.0  │
            //  │  // CF(0.95, 0.0) = 0.95 — hasilnya tetap sama  │
            //  │  // tapi tidak jelas apakah itu disengaja atau  │
            //  │  // karena EfisiensiBaik memang tidak ada       │
            //  └──────────────────────────────────────────────────┘
            //
            //  DENGAN if (eksplisit — hanya tambah kalau memang ada):
            //  ┌──────────────────────────────────────────────────┐
            //  │  if (wm.Ada("EfisiensiBaik"))                   │
            //  │      cf = CF(cf, wm.GetCF("EfisiensiBaik"));    │
            //  │  // jelas: kalau tidak ada → tidak ditambahkan  │
            //  │  // lebih mudah di-debug dan dipahami           │
            //  └──────────────────────────────────────────────────┘
            //
            //  ── KENAPA ADA "||" DI KONDISI RULE HARD? ────────
            //
            //  "||" = ATAU. Cukup satu kondisi yang benar.
            //
            //  Tabel Kebenaran ||:
            //  true  || true  = true
            //  true  || false = true  ← cukup satu yang benar
            //  false || true  = true
            //  false || false = false
            //
            //  TANPA "||" (butuh satu rule per jalur — boros):
            //  ┌──────────────────────────────────────────────────┐
            //  │  new Rule("HARD jalur EfisiensiBaik",           │
            //  │      wm => wm.Ada("SurvivalBagus")              │
            //  │          && wm.Ada("SkillTinggi")               │
            //  │          && wm.Ada("EfisiensiBaik"), ...)        │
            //  │  new Rule("HARD jalur PengalamanTinggi",         │
            //  │      wm => wm.Ada("SurvivalBagus")              │
            //  │          && wm.Ada("SkillTinggi")               │
            //  │          && wm.Ada("PengalamanTinggi"), ...)     │
            //  │  // ← dua rule hampir identik, kode duplikat!   │
            //  └──────────────────────────────────────────────────┘
            //
            //  DENGAN "||" (satu rule untuk semua jalur):
            //  ┌──────────────────────────────────────────────────┐
            //  │  wm => wm.Ada("SurvivalBagus")                  │
            //  │      && wm.Ada("SkillTinggi")                    │
            //  │      && (wm.Ada("EfisiensiBaik")                │
            //  │         || wm.Ada("PengalamanTinggi")            │
            //  │         || wm.Ada("PengalamanSedang")),          │
            //  │  // cukup salah satu dari 3 — lebih ringkas!    │
            //  └──────────────────────────────────────────────────┘
            // ────────────────────────────────────────────────────

            R.Add(new Rule(
                "LEGENDARY: semua aspek performa sempurna",
                wm => wm.Ada("SurvivalBagus") && wm.Ada("SkillTinggi")
                   && wm.Ada("ResourceSempurna") && wm.Ada("EfisiensiSempurna"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillTinggi"));
                    cf = CF(cf, wm.GetCF("ResourceSempurna"));
                    cf = CF(cf, wm.GetCF("EfisiensiSempurna"));
                    wm.SimpanCF("Difficulty:Legendary", Math.Round(cf * 0.97, 2));
                    wm.SimpanAlasan("Difficulty:Legendary",
                        "Clear tanpa mati, sangat cepat, HP tinggi, dan hemat potion — sempurna di semua aspek");
                }
            ));
            R.Add(new Rule(
                "HARD: skill tinggi + survival bagus",
                wm => wm.Ada("SurvivalBagus") && wm.Ada("SkillTinggi")
                   && (wm.Ada("EfisiensiBaik") || wm.Ada("PengalamanTinggi") || wm.Ada("PengalamanSedang")),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillTinggi"));
                    if (wm.Ada("ResourceSempurna")) cf = CF(cf, wm.GetCF("ResourceSempurna"));
                    if (wm.Ada("ResourceBaik")) cf = CF(cf, wm.GetCF("ResourceBaik"));
                    if (wm.Ada("EfisiensiBaik")) cf = CF(cf, wm.GetCF("EfisiensiBaik"));
                    if (wm.Ada("PengalamanTinggi")) cf = CF(cf, wm.GetCF("PengalamanTinggi"));
                    if (wm.Ada("PengalamanSedang")) cf = CF(cf, wm.GetCF("PengalamanSedang"));
                    wm.SimpanCF("Difficulty:Hard", Math.Round(cf * 0.90, 2));
                    wm.SimpanAlasan("Difficulty:Hard",
                        "Clear tanpa mati dengan skill dan kecepatan tinggi");
                }
            ));
            R.Add(new Rule(
                "HARD: hemat potion + skill sedang",
                wm => wm.Ada("SurvivalBagus") && wm.Ada("SkillSedang") && wm.Ada("EfisiensiBaik"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillSedang"));
                    cf = CF(cf, wm.GetCF("EfisiensiBaik"));
                    if (wm.Ada("ResourceCukup")) cf = CF(cf, wm.GetCF("ResourceCukup"));
                    wm.SimpanCF("Difficulty:Hard", Math.Round(cf * 0.85, 2));
                    wm.SimpanAlasan("Difficulty:Hard",
                        "Clear tanpa mati, lambat tapi efisien dalam penggunaan potion");
                }
            ));
            R.Add(new Rule(
                "HARD: mati sedikit + performa baik",
                wm => wm.Ada("SurvivalCukup") && wm.Ada("ResourceBaik") && wm.Ada("PerformaBaik"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalCukup"), wm.GetCF("ResourceBaik"));
                    cf = CF(cf, wm.GetCF("PerformaBaik"));
                    wm.SimpanCF("Difficulty:Hard", Math.Round(cf * 0.83, 2));
                    wm.SimpanAlasan("Difficulty:Hard",
                        "Mati 1-3 kali namun resource baik dan clear cepat");
                }
            ));
            R.Add(new Rule(
                "NORMAL: skill sedang + boros potion",
                wm => wm.Ada("SurvivalBagus") && wm.Ada("SkillSedang") && wm.Ada("TidakEfisien"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillSedang"));
                    cf = CF(cf, wm.GetCF("TidakEfisien"));
                    if (wm.Ada("ResourceCukup")) cf = CF(cf, wm.GetCF("ResourceCukup"));
                    wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.75, 2));
                    wm.SimpanAlasan("Difficulty:Normal",
                        "Clear tanpa mati tapi lambat dan boros potion");
                }
            ));
            R.Add(new Rule(
                "NORMAL: pengalaman cukup + resource buruk",
                wm => wm.Ada("SurvivalBagus") && wm.Ada("SkillSedang") && wm.Ada("PengalamanCukup"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillSedang"));
                    cf = CF(cf, wm.GetCF("PengalamanCukup"));
                    if (wm.Ada("ResourceBuruk")) cf = CF(cf, wm.GetCF("ResourceBuruk"));
                    wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.72, 2));
                    wm.SimpanAlasan("Difficulty:Normal",
                        "Clear tanpa mati, lambat, pengalaman dan resource terbatas");
                }
            ));
            R.Add(new Rule(
                "NORMAL: mati sedikit + boros potion",
                wm => wm.Ada("SurvivalCukup") && wm.Ada("CukupBertahan"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalCukup"), wm.GetCF("CukupBertahan"));
                    if (wm.Ada("ResourceBuruk")) cf = CF(cf, wm.GetCF("ResourceBuruk"));
                    wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.70, 2));
                    wm.SimpanAlasan("Difficulty:Normal",
                        "Mati 1-3 kali dan boros potion dalam dungeon");
                }
            ));
            R.Add(new Rule(
                "NORMAL: mati sedikit + clear lambat",
                wm => wm.Ada("SurvivalCukup") && wm.Ada("PerformaSedang"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalCukup"), wm.GetCF("PerformaSedang"));
                    if (wm.Ada("ResourceBaik")) cf = CF(cf, wm.GetCF("ResourceBaik"));
                    wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.68, 2));
                    wm.SimpanAlasan("Difficulty:Normal",
                        "Mati 1-3 kali dan waktu clear lambat");
                }
            ));
            R.Add(new Rule(
                "NORMAL: mati banyak tapi jarang kena hit",
                wm => wm.Ada("SurvivalBuruk") && wm.Ada("SedikitKurang"),
                wm =>
                {
                    double cf = CF(wm.GetCF("SurvivalBuruk"), wm.GetCF("SedikitKurang"));
                    if (wm.Ada("SkillKurang")) cf = CF(cf, wm.GetCF("SkillKurang"));
                    wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.65, 2));
                    wm.SimpanAlasan("Difficulty:Normal",
                        "Mati banyak namun jarang terkena serangan — skill masih berkembang");
                }
            ));
            R.Add(new Rule(
                "EASY: newbie total, dungeon pertama",
                wm => wm.Ada("Newbie"),
                wm =>
                {
                    double cf = wm.GetCF("Newbie");
                    if (wm.Ada("SurvivalBuruk")) cf = CF(cf, wm.GetCF("SurvivalBuruk"));
                    if (wm.Ada("Underleveled")) cf = CF(cf, wm.GetCF("Underleveled"));
                    wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.95, 2));
                    wm.SimpanAlasan("Difficulty:Easy",
                        "Dungeon pertama dan underleveled — player baru mulai bermain");
                }
            ));
            R.Add(new Rule(
                "EASY: underleveled, perlu naik level dulu",
                wm => wm.Ada("PerluNaikLevel"),
                wm =>
                {
                    double cf = wm.GetCF("PerluNaikLevel");
                    if (wm.Ada("SurvivalBuruk")) cf = CF(cf, wm.GetCF("SurvivalBuruk"));
                    if (wm.Ada("Underleveled")) cf = CF(cf, wm.GetCF("Underleveled"));
                    wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.90, 2));
                    wm.SimpanAlasan("Difficulty:Easy",
                        "Underleveled dan bukan dungeon pertama — perlu grinding level");
                }
            ));
            R.Add(new Rule(
                "EASY: skill sangat kurang",
                wm => wm.Ada("SkillSangatKurang"),
                wm =>
                {
                    double cf = wm.GetCF("SkillSangatKurang");
                    if (wm.Ada("SurvivalBuruk")) cf = CF(cf, wm.GetCF("SurvivalBuruk"));
                    if (wm.Ada("SkillKurang")) cf = CF(cf, wm.GetCF("SkillKurang"));
                    wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.88, 2));
                    wm.SimpanAlasan("Difficulty:Easy",
                        "Sering terkena serangan boss — skill dodge dan defense kurang");
                }
            ));
            R.Add(new Rule(
                "EASY: hampir kalah, HP kritis",
                wm => wm.Ada("HampirKalah"),
                wm =>
                {
                    double cf = wm.GetCF("HampirKalah");
                    if (wm.Ada("SurvivalCukup")) cf = CF(cf, wm.GetCF("SurvivalCukup"));
                    if (wm.Ada("ResourceBuruk")) cf = CF(cf, wm.GetCF("ResourceBuruk"));
                    wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.85, 2));
                    wm.SimpanAlasan("Difficulty:Easy",
                        "HP hampir habis dan boros potion — survival sangat terancam");
                }
            ));
            R.Add(new Rule(
                "EASY: pengalaman kurang meski tidak mati",
                wm => wm.Ada("PengalamanKurang") && wm.Ada("ResourceBuruk"),
                wm =>
                {
                    double cf = CF(wm.GetCF("PengalamanKurang"), wm.GetCF("ResourceBuruk"));
                    if (wm.Ada("SurvivalBagus")) cf = CF(cf, wm.GetCF("SurvivalBagus"));
                    if (wm.Ada("SkillSedang")) cf = CF(cf, wm.GetCF("SkillSedang"));
                    wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.82, 2));
                    wm.SimpanAlasan("Difficulty:Easy",
                        "Pengalaman dan resource buruk meski berhasil menyelesaikan dungeon");
                }
            ));

            return R;
        }
    }


    // ================================================================
    //  CLASS 4 — InferenceEngine
    //  ────────────────────────────────────────────────────────────────
    //  Fungsi: Otak sistem. Menjalankan seluruh proses konsultasi.
    //
    //  ── APA ITU FORWARD CHAINING? ────────────────────────────────
    //
    //  Forward Chaining = mulai dari FAKTA yang diketahui →
    //  jalankan rule yang kondisinya terpenuhi →
    //  hasilnya jadi fakta baru → jalankan rule lagi → dst.
    //  sampai tidak ada rule baru yang bisa jalan.
    //
    //  PERBANDINGAN Forward vs Backward Chaining:
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  FORWARD CHAINING (yang dipakai di sini):                  │
    //  │  Fakta: Q1=Ya → SurvivalBagus                             │
    //  │  Fakta: Q2A=Ya → SkillTinggi                              │
    //  │  ... → kesimpulan: HARD                                   │
    //  │                                                            │
    //  │  Analogi: detektif mengumpulkan BARANG BUKTI dulu,        │
    //  │  baru menarik kesimpulan tersangka siapa.                  │
    //  │                                                            │
    //  │  BACKWARD CHAINING (tidak dipakai di sini):               │
    //  │  Tujuan: "Apakah HARD?" → butuh SurvivalBagus?           │
    //  │  → butuh Q1=Ya? → tanya Q1                               │
    //  │                                                            │
    //  │  Analogi: detektif sudah punya TERSANGKA, lalu mencari   │
    //  │  bukti yang mendukung hipotesis tersangka itu.            │
    //  │                                                            │
    //  │  Kapan pakai mana?                                        │
    //  │  Forward: kalau data banyak, tujuan belum jelas           │
    //  │  Backward: kalau tujuan sudah jelas, cari buktinya        │
    //  └──────────────────────────────────────────────────────────────┘
    // ================================================================
    class InferenceEngine
    {
        private List<Rule> _rules;

        public InferenceEngine(List<Rule> rules)
        {
            _rules = rules;
        }

        public void Jalankan(WorkingMemory wm)
        {
            string soal = "Q1";
            int nomor = 1;

            // ── FASE 1: Tanya user ─────────────────────────────
            //
            //  ── APA ITU "while (kondisi)"? ───────────────────
            //
            //  while = ulangi blok kode SELAMA kondisi benar.
            //  Cek kondisi SEBELUM tiap iterasi.
            //
            //  TANPA while (harus hardcode tiap soal):
            //  ┌──────────────────────────────────────────────────┐
            //  │  // soal 1:                                     │
            //  │  var j1 = TanyaUser(1, Pertanyaan["Q1"]);       │
            //  │  SimpanJawaban("Q1", j1);                       │
            //  │  string soal2 = j1 ? "Q2A" : "Q2B";            │
            //  │  // soal 2:                                     │
            //  │  var j2 = TanyaUser(2, Pertanyaan[soal2]);      │
            //  │  // ... harus tulis manual untuk setiap soal!   │
            //  │  // kalau pohon soal berubah, kode harus diubah │
            //  └──────────────────────────────────────────────────┘
            //
            //  DENGAN while (otomatis ikut pohon soal):
            //  ┌──────────────────────────────────────────────────┐
            //  │  while (soal != null)  // selama masih ada soal │
            //  │  {                                               │
            //  │      TanyaUser(nomor, Pertanyaan[soal]);        │
            //  │      soal = pohon[soal + "|Y/N"]; // navigasi   │
            //  │  }  // berhenti sendiri kalau soal = null       │
            //  └──────────────────────────────────────────────────┘
            while (soal != null)
            {
                // ── APA ITU "bool?" (Nullable Bool)? ─────────
                //
                //  bool  = 2 nilai: true atau false
                //  bool? = 3 nilai: true, false, atau null
                //  Tanda "?" setelah tipe = tipe itu BISA null.
                //
                //  Hampir semua tipe bisa dibuat nullable dengan "?":
                //  int?    = int yang bisa null
                //  double? = double yang bisa null
                //  bool?   = bool yang bisa null
                //
                //  TANPA bool? (tidak bisa menyimpan "tidak tahu"):
                //  ┌──────────────────────────────────────────────┐
                //  │  bool jawab = TanyaUser(nomor, pertanyaan);  │
                //  │  // kalau user tekan Enter → return apa?    │
                //  │  // return true? false? keduanya salah arti!│
                //  │  // true = jawab Ya, tapi user tidak tahu!  │
                //  └──────────────────────────────────────────────┘
                //
                //  DENGAN bool? (tiga kemungkinan):
                //  ┌──────────────────────────────────────────────┐
                //  │  bool? jawab = TanyaUser(nomor, pertanyaan); │
                //  │  // true  = user jawab "y"  → Ya            │
                //  │  // false = user jawab "n"  → Tidak         │
                //  │  // null  = user tekan Enter → Tidak Tahu   │
                //  └──────────────────────────────────────────────┘
                bool? jawab = TanyaUser(nomor, KnowledgeBase.Pertanyaan[soal]);

                if (jawab == null)
                {
                    wm.Log.Add("[" + nomor + "/4] " + soal + " = Tidak Tahu → lanjut ke hasil");
                    // ── APA ITU "break"? ──────────────────────
                    //
                    //  "break" = keluar dari loop SEKARANG JUGA.
                    //  Berbeda dengan "return" yang keluar dari method.
                    //
                    //  TANPA break (loop terus jalan dengan kondisi rumit):
                    //  ┌──────────────────────────────────────────┐
                    //  │  bool tidakTahu = false;                 │
                    //  │  while (soal != null && !tidakTahu)     │
                    //  │  {                                       │
                    //  │      if (jawab == null)                  │
                    //  │          tidakTahu = true;               │
                    //  │      else {                              │
                    //  │          // proses soal...              │
                    //  │      }                                   │
                    //  │  }                                       │
                    //  └──────────────────────────────────────────┘
                    //
                    //  DENGAN break (langsung keluar, bersih):
                    //  ┌──────────────────────────────────────────┐
                    //  │  if (jawab == null) break; // selesai   │
                    //  │  // kode setelah loop langsung jalan    │
                    //  └──────────────────────────────────────────┘
                    break;
                }

                // ── APA ITU ".Value" pada bool?? ─────────────
                //
                //  bool? tidak bisa langsung digunakan sebagai bool.
                //  Harus ambil nilai aslinya dulu dengan ".Value".
                //
                //  TANPA .Value (error saat compile):
                //  ┌──────────────────────────────────────────────┐
                //  │  wm.SimpanJawaban(soal, jawab);  // ERROR!  │
                //  │  // "Cannot convert bool? to bool"           │
                //  └──────────────────────────────────────────────┘
                //
                //  DENGAN .Value (ambil nilai boolnya):
                //  ┌──────────────────────────────────────────────┐
                //  │  wm.SimpanJawaban(soal, jawab.Value);  // OK│
                //  │  // jawab.Value = true jika Ya, false jika N│
                //  │  // aman karena kita sudah cek jawab != null │
                //  └──────────────────────────────────────────────┘
                wm.SimpanJawaban(soal, jawab.Value);
                wm.Log.Add("[" + nomor + "/4] " + soal +
                           " = " + (jawab.Value ? "Ya" : "Tidak"));

                JalankanGrup(wm, isGrup1: true);

                // ── APA ITU TryGetValue? ──────────────────────
                //
                //  TANPA TryGetValue (bisa melempar exception):
                //  ┌──────────────────────────────────────────────┐
                //  │  soal = KnowledgeBase.PohonSoal[keyPohon];  │
                //  │  // kalau keyPohon tidak ada (soal level 4) │
                //  │  // → KeyNotFoundException → program CRASH! │
                //  └──────────────────────────────────────────────┘
                //
                //  DENGAN TryGetValue (aman, tidak crash):
                //  ┌──────────────────────────────────────────────┐
                //  │  KnowledgeBase.PohonSoal.TryGetValue(       │
                //  │      keyPohon, out soalBerikutnya);          │
                //  │  // kalau ada → soalBerikutnya = ID soal     │
                //  │  // kalau tidak ada → soalBerikutnya = null  │
                //  │  // → loop berhenti dengan aman              │
                //  └──────────────────────────────────────────────┘
                //
                //  "out" = parameter OUTPUT. Nilai ditulis ke
                //  variabel "soalBerikutnya" dari dalam method.
                string keyPohon = soal + (jawab.Value ? "|Y" : "|N");
                string soalBerikutnya;
                KnowledgeBase.PohonSoal.TryGetValue(keyPohon, out soalBerikutnya);
                soal = soalBerikutnya;
                nomor++;
            }

            // ── FASE 2: Tentukan difficulty ─────────────────────
            wm.Log.Add("--- Menentukan difficulty ---");
            JalankanGrup(wm, isGrup1: false);

            // [BARU] Tangani kasus data tidak lengkap
            InferFallback(wm);
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD — InferFallback [PERBAIKAN BUG UTAMA]
        //
        //  ── KENAPA METHOD INI PERLU DIBUAT? ──────────────────────
        //
        //  Skenario bug sebelum diperbaiki:
        //  User jawab Q1 = Tidak (n)
        //  User tekan Enter di Q2B (tidak tahu)
        //
        //  Yang terjadi di dalam sistem:
        //  Rule "SurvivalBuruk" kondisi: Tidak(Q1) DAN Ya(Q2B)
        //    → Q2B tidak dijawab → TIDAK AKTIF
        //  Rule "SurvivalCukup" kondisi: Tidak(Q1) DAN Tidak(Q2B)
        //    → Q2B tidak dijawab → TIDAK AKTIF
        //  → WorkingMemory: tidak ada indikator survival sama sekali
        //  → Grup 2: tidak ada yang bisa jalan
        //  → diff = null → Output: "Belum cukup informasi" ← SALAH!
        //    padahal user sudah menjawab Q1!
        //
        //  Perbaikan: cek langsung jawaban Q1 mentah jika semua
        //  cara normal gagal menghasilkan difficulty.
        //
        //  ── APA ITU .Any()? ──────────────────────────────────────
        //
        //  .Any(kondisi) = cek apakah ADA SETIDAKNYA SATU item
        //  dalam koleksi yang memenuhi kondisi tersebut.
        //  Return true segera setelah menemukan SATU item yang cocok.
        //  Lebih efisien dari loop biasa karena tidak scan semua item.
        //
        //  TANPA .Any() (harus loop manual — lebih panjang):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  bool adaDifficulty = false;                            │
        //  │  foreach (var key in wm.SemuaCF().Keys)                 │
        //  │  {                                                      │
        //  │      if (key.StartsWith("Difficulty:"))                 │
        //  │      {                                                  │
        //  │          adaDifficulty = true;                          │
        //  │          break; // stop begitu ketemu                   │
        //  │      }                                                  │
        //  │  }                                                      │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN .Any() (satu baris, logika identik):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  bool adaDifficulty = wm.SemuaCF().Keys                 │
        //  │      .Any(k => k.StartsWith("Difficulty:"));            │
        //  │  // .Any otomatis berhenti begitu ketemu yang cocok     │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  .StartsWith("teks") = cek apakah string dimulai dengan teks
        //  "Difficulty:Hard".StartsWith("Difficulty:") → true
        //  "SkillTinggi".StartsWith("Difficulty:") → false
        //
        //  ── APA ITU "return" di method void? ─────────────────────
        //
        //  Di method yang punya return value, "return x" mengembalikan x.
        //  Di method void, "return" (tanpa nilai) = keluar dari method.
        //
        //  TANPA early return (semua logika dalam satu if besar):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (!adaDifficulty)                                    │
        //  │  {                                                      │
        //  │      // semua logika fallback di sini                  │
        //  │      // indentasi makin dalam, susah dibaca            │
        //  │  }                                                      │
        //  │  // tidak ada kode lain setelah if                     │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN early return (lebih flat dan mudah dibaca):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (adaDifficulty) return;   // sudah ada → selesai   │
        //  │                                                         │
        //  │  // logika fallback langsung di sini, tidak bersarang  │
        //  │  // lebih mudah dibaca dan di-debug                    │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        private void InferFallback(WorkingMemory wm)
        {
            bool adaDifficulty = wm.SemuaCF().Keys.Any(k => k.StartsWith("Difficulty:"));
            if (adaDifficulty) return;

            wm.Log.Add("  [Fallback] Data parsial — estimasi dari indikator awal...");

            // Cek dari yang paling kuat (banyak indikator) ke yang paling lemah
            if (wm.Ada("SurvivalBagus") && wm.Ada("SkillTinggi"))
            {
                double cf = KnowledgeBase.CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillTinggi"));
                wm.SimpanCF("Difficulty:Hard", Math.Round(cf * 0.78, 2));
                wm.SimpanAlasan("Difficulty:Hard",
                    "Clear tanpa mati dan cepat (estimasi dari data yang belum lengkap)");
                wm.Log.Add("  Fallback: HARD — SurvivalBagus + SkillTinggi");
            }
            else if (wm.Ada("SurvivalBagus") && wm.Ada("SkillSedang"))
            {
                double cf = KnowledgeBase.CF(wm.GetCF("SurvivalBagus"), wm.GetCF("SkillSedang"));
                wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.65, 2));
                wm.SimpanAlasan("Difficulty:Normal",
                    "Clear tanpa mati namun lambat (estimasi dari data yang belum lengkap)");
                wm.Log.Add("  Fallback: NORMAL — SurvivalBagus + SkillSedang");
            }
            else if (wm.Ada("SurvivalBuruk"))
            {
                double cf = wm.GetCF("SurvivalBuruk");
                wm.SimpanCF("Difficulty:Easy", Math.Round(cf * 0.80, 2));
                wm.SimpanAlasan("Difficulty:Easy",
                    "Player mati lebih dari 3 kali (estimasi dari data yang belum lengkap)");
                wm.Log.Add("  Fallback: EASY — SurvivalBuruk");
            }
            else if (wm.Ada("SurvivalCukup"))
            {
                double cf = wm.GetCF("SurvivalCukup");
                wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.60, 2));
                wm.SimpanAlasan("Difficulty:Normal",
                    "Player mati 1-3 kali (estimasi dari data yang belum lengkap)");
                wm.Log.Add("  Fallback: NORMAL — SurvivalCukup");
            }
            else if (wm.Ada("SurvivalBagus"))
            {
                double cf = wm.GetCF("SurvivalBagus");
                wm.SimpanCF("Difficulty:Normal", Math.Round(cf * 0.55, 2));
                wm.SimpanAlasan("Difficulty:Normal",
                    "Hanya diketahui player clear tanpa mati (data sangat terbatas)");
                wm.Log.Add("  Fallback: NORMAL — hanya SurvivalBagus");
            }
            else if (wm.Tidak("Q1"))
            {
                // ── INI PERBAIKAN BUG UTAMA ────────────────────
                //
                //  Kenapa wm.Tidak("Q1") dan BUKAN !wm.Ya("Q1")?
                //
                //  Perbedaan sangat penting:
                //
                //  wm.Tidak("Q1"):
                //  = _jawaban.ContainsKey("Q1") && !_jawaban["Q1"]
                //  = true HANYA kalau Q1 ADA dan dijawab Tidak
                //  = false kalau Q1 TIDAK DIJAWAB sama sekali
                //
                //  !wm.Ya("Q1"):
                //  = !(ContainsKey("Q1") && _jawaban["Q1"])
                //  = true kalau Q1 tidak dijawab Ya
                //  = true juga kalau Q1 TIDAK DIJAWAB sama sekali!
                //  → terlalu luas, bisa salah tangkap kasus
                //
                //  Kita pakai wm.Tidak("Q1") karena kita hanya
                //  mau handle kasus Q1 benar-benar dijawab Tidak.
                wm.SimpanCF("Difficulty:Easy", 0.55);
                wm.SimpanAlasan("Difficulty:Easy",
                    "Player mati setidaknya sekali — data belum lengkap, perkiraan awal Easy");
                wm.Log.Add("  Fallback: EASY — Q1=Tidak, Q2B tidak terjawab");
            }
            // Kalau Q1 juga tidak dijawab → diff = null
            // → TampilkanHasil tampilkan "Belum cukup informasi"
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD — JalankanGrup
        //
        //  Jalankan semua rule dalam satu grup sampai tidak ada
        //  rule baru yang bisa jalan (siklus Match-Select-Execute).
        //
        //  ── APA ITU "do { } while (kondisi)"? ───────────────────
        //
        //  PERBEDAAN while biasa vs do-while:
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  while (kondisi) {       // cek SEBELUM                 │
        //  │      ...                 // kalau kondisi langsung false │
        //  │  }                       // → 0 kali jalan              │
        //  │                                                         │
        //  │  do {                    // jalan DULU                  │
        //  │      ...                 // minimal 1 kali jalan        │
        //  │  } while (kondisi);      // baru cek kondisi            │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Di sini do-while cocok karena kita selalu mau cek
        //  semua rule minimal sekali per giliran, baru putuskan
        //  apakah perlu giliran lagi.
        //
        //  ── APA ITU "foreach (Rule r in _rules)"? ────────────────
        //
        //  foreach = ambil tiap item dari koleksi, satu per satu.
        //
        //  TANPA foreach (pakai for biasa dengan index):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  for (int i = 0; i < _rules.Count; i++)                 │
        //  │  {                                                      │
        //  │      Rule r = _rules[i];  // ambil manual              │
        //  │      // proses r...                                    │
        //  │  }                                                      │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN foreach (otomatis ambil tiap item):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  foreach (Rule r in _rules)  // untuk setiap rule r    │
        //  │  {                                                      │
        //  │      // proses r...                                    │
        //  │  }                                                      │
        //  │  // lebih bersih, tidak perlu urus index               │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  ── APA ITU "continue"? ──────────────────────────────────
        //
        //  "continue" = skip iterasi saat ini, lompat ke item berikutnya.
        //  Berbeda dengan "break" yang keluar dari loop seluruhnya.
        //
        //  TANPA continue (pakai if-else bertingkat):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  foreach (Rule r in _rules)                             │
        //  │  {                                                      │
        //  │      if (!r.SudahJalan)             // 1 level indent  │
        //  │      {                                                  │
        //  │          if (grupCocok)             // 2 level indent  │
        //  │          {                                              │
        //  │              if (r.KondisiTerpenuhi(wm))  // 3 level  │
        //  │              {                                          │
        //  │                  r.Jalankan(wm);   // 4 level! susah  │
        //  │              }                                          │
        //  │          }                                              │
        //  │      }                                                  │
        //  │  }                                                      │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN continue (flat, mudah dibaca):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  foreach (Rule r in _rules)                             │
        //  │  {                                                      │
        //  │      if (r.SudahJalan) continue;   // skip, 1 indent   │
        //  │      if (grupSalah) continue;      // skip, 1 indent   │
        //  │      if (r.KondisiTerpenuhi(wm))  // baru proses       │
        //  │          r.Jalankan(wm);           // 2 indent saja    │
        //  │  }                                                      │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        private void JalankanGrup(WorkingMemory wm, bool isGrup1)
        {
            bool adaYangJalan;
            do
            {
                adaYangJalan = false;

                foreach (Rule r in _rules)
                {
                    if (r.SudahJalan) continue;

                    bool iniGrup2 = r.Nama.Contains("LEGENDARY")
                                 || r.Nama.Contains("HARD")
                                 || r.Nama.Contains("NORMAL")
                                 || r.Nama.Contains("EASY");

                    if (isGrup1 && iniGrup2) continue;
                    if (!isGrup1 && !iniGrup2) continue;

                    if (r.KondisiTerpenuhi(wm))
                    {
                        r.Jalankan(wm);
                        r.SudahJalan = true;
                        adaYangJalan = true;
                        wm.Log.Add("  Rule aktif: " + r.Nama);
                    }
                }
            }
            while (adaYangJalan);
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD — TanyaUser
        //
        //  ── APA ITU "??" (Null-Coalescing Operator)? ─────────────
        //
        //  Format: nilai1 ?? nilai2
        //  Artinya: kalau nilai1 adalah null, gunakan nilai2.
        //  Kalau nilai1 bukan null, gunakan nilai1.
        //
        //  TANPA ?? (harus tulis kondisi if terpisah):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string raw = Console.ReadLine();                       │
        //  │  if (raw == null) raw = "";    // kalau null → kosong  │
        //  │  string input = raw.Trim().ToLower();                   │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN ?? (lebih ringkas, satu baris):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string input = (Console.ReadLine() ?? "")              │
        //  │      .Trim().ToLower();                                 │
        //  │  // kalau ReadLine null → pakai "" → .Trim() aman      │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  .Trim()    = hapus spasi kosong di awal dan akhir string
        //               "  ya  " → "ya"
        //  .ToLower() = ubah semua huruf jadi huruf kecil
        //               "YA" → "ya"   "Ya" → "ya"
        //               Sehingga "Y", "y", "Ya", "YA" semua dikenali
        // ────────────────────────────────────────────────────────────
        private bool? TanyaUser(int nomor, string pertanyaan)
        {
            Console.WriteLine();
            Console.WriteLine("  [" + nomor + "/4] " + pertanyaan);
            Console.Write("        [y = Ya  /  n = Tidak  /  Enter = tidak tahu]: ");

            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "y" || input == "ya") return true;
            if (input == "n" || input == "tidak") return false;
            return null;
        }
    }


    // ================================================================
    //  CLASS 5 — Program
    //  ────────────────────────────────────────────────────────────────
    //  Fungsi: Titik awal program. Seperti "pintu masuk" sebuah bangunan.
    //
    //  ── APA ITU "static void Main()"? ───────────────────────────
    //
    //  Main() = method pertama yang OTOMATIS dijalankan saat
    //  program dibuka. Semua program C# WAJIB punya ini.
    //
    //  "static" → bisa dipanggil tanpa membuat objek Program.
    //  Kenapa perlu? Karena saat program pertama kali jalan,
    //  belum ada objek apapun yang dibuat. Sistem operasi langsung
    //  memanggil Main() — tidak bisa membuat objek Program dulu.
    //
    //  TANPA static (tidak bisa jadi entry point):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  void Main() { ... }   // tidak dikenali sebagai Main!      │
    //  │  // sistem operasi butuh static Main — tidak ketemu → error │
    //  └──────────────────────────────────────────────────────────────┘
    //
    //  DENGAN static (dikenali sistem operasi):
    //  ┌──────────────────────────────────────────────────────────────┐
    //  │  static void Main() { ... }  // ← ini yang dicari OS       │
    //  └──────────────────────────────────────────────────────────────┘
    // ================================================================
    class Program
    {
        static void Main()
        {
            // Agar konsol bisa tampilkan karakter UTF-8 (%, huruf khusus, dll)
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("================================================");
            Console.WriteLine("  SISTEM PAKAR DDA");
            Console.WriteLine("  Dynamic Difficulty Adjustment — Game Boss");
            Console.WriteLine("================================================");
            Console.WriteLine("  y = Ya  |  n = Tidak  |  Enter = tidak tahu");
            Console.WriteLine("------------------------------------------------");

            var wm = new WorkingMemory();
            var engine = new InferenceEngine(KnowledgeBase.BuatSemuaRule());

            engine.Jalankan(wm);
            TampilkanHasil(wm);
        }


        // ────────────────────────────────────────────────────────────
        //  METHOD — TampilkanHasil
        //
        //  ── APA ITU "foreach (var f in wm.SemuaCF())"? ───────────
        //
        //  SemuaCF() mengembalikan Dictionary<string, double>.
        //  Setiap item dictionary adalah pasangan KEY-VALUE.
        //  "var f" = tipe otomatis = KeyValuePair<string, double>
        //  f.Key   = nama fakta, contoh: "SkillTinggi"
        //  f.Value = nilai CF, contoh: 0.93
        //
        //  TANPA var (harus tulis tipe panjang):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  foreach (KeyValuePair<string, double> f in wm.SemuaCF())│
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN var (lebih singkat, tipe sama):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  foreach (var f in wm.SemuaCF())                        │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  ── APA ITU .ToString("F0")? ─────────────────────────────
        //
        //  "F" = Fixed-point (angka desimal)
        //  "0" = 0 angka di belakang koma (dibulatkan)
        //
        //  Contoh:
        //  (0.9321 * 100).ToString("F0") = "93"   (93%, dibulatkan)
        //  (0.9321 * 100).ToString("F1") = "93.2" (1 desimal)
        //  (0.9321 * 100).ToString("F2") = "93.21" (2 desimal)
        //
        //  ── APA ITU .PadRight(n)? ────────────────────────────────
        //
        //  Tambah spasi di KANAN string sampai panjangnya = n karakter.
        //  Gunanya agar kolom angka terlihat rapi dan sejajar.
        //
        //  TANPA PadRight (tidak rata — susah dibaca):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  SkillTinggi 93%                                        │
        //  │  SurvivalBagus 95%         ← angka tidak sejajar       │
        //  │  ResourceSempurna 92%                                   │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN .PadRight(22) (rapi dan mudah dibaca):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  SkillTinggi          93%  ← semua angka sejajar       │
        //  │  SurvivalBagus        95%                               │
        //  │  ResourceSempurna     92%                               │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  ── APA ITU .Replace("cari", "ganti")? ───────────────────
        //
        //  Mengganti bagian dari string dengan string lain.
        //  "Difficulty:Hard".Replace("Difficulty:", "") = "Hard"
        //  Dipakai untuk mengambil nama difficulty saja dari key.
        //
        //  ── APA ITU ternary bertingkat? ──────────────────────────
        //
        //  TANPA ternary (if-else if-else biasa):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string yakin;                                          │
        //  │  if      (cfMax >= 0.85) yakin = "Sangat Yakin";       │
        //  │  else if (cfMax >= 0.65) yakin = "Cukup Yakin";        │
        //  │  else                    yakin = "Perkiraan";           │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN ternary bertingkat (ringkas, satu ekspresi):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  string yakin = cfMax >= 0.85 ? "Sangat Yakin"         │
        //  │               : cfMax >= 0.65 ? "Cukup Yakin"          │
        //  │               : "Perkiraan";                            │
        //  │  // dibaca: "kalau >= 0.85 → Sangat Yakin,             │
        //  │  //          kalau >= 0.65 → Cukup Yakin,              │
        //  │  //          selain itu    → Perkiraan"                 │
        //  └──────────────────────────────────────────────────────────┘
        // ────────────────────────────────────────────────────────────
        static void TampilkanHasil(WorkingMemory wm)
        {
            string diff = null;
            double cfMax = 0.0;

            foreach (var f in wm.SemuaCF())
            {
                if (!f.Key.StartsWith("Difficulty:")) continue;
                if (f.Value > cfMax)
                {
                    cfMax = f.Value;
                    diff = f.Key.Replace("Difficulty:", "");
                }
            }

            Console.WriteLine();
            Console.WriteLine("================================================");
            Console.WriteLine("  HASIL DIAGNOSIS DIFFICULTY");
            Console.WriteLine("================================================");

            if (diff == null)
            {
                Console.WriteLine();
                Console.WriteLine("  Belum cukup informasi untuk menentukan difficulty.");
                Console.WriteLine("  Coba jawab minimal 1 pertanyaan.");
            }
            else
            {
                string yakin = cfMax >= 0.85 ? "Sangat Yakin"
                             : cfMax >= 0.65 ? "Cukup Yakin"
                             : "Perkiraan";

                Console.WriteLine();
                Console.WriteLine("  Difficulty : " + diff.ToUpper());
                Console.WriteLine("  Boss       : " + NamaBoss(diff));
                Console.WriteLine("  Alasan Boss: " + AlasanBoss(diff));
                Console.WriteLine("  Keyakinan  : " + yakin +
                                  " (" + (cfMax * 100).ToString("F0") + "%)");
                Console.WriteLine("  Keterangan : " + Keterangan(diff));
                Console.WriteLine("  Alasan     : " + wm.GetAlasan("Difficulty:" + diff));
            }

            Console.WriteLine();
            Console.WriteLine("  Indikator yang Terdeteksi:");
            foreach (var f in wm.SemuaCF())
            {
                if (f.Key.StartsWith("Difficulty:")) continue;
                Console.WriteLine("    " + f.Key.PadRight(22) +
                                  (f.Value * 100).ToString("F0") + "%");
            }

            Console.WriteLine();
            Console.WriteLine("================================================");
            Console.WriteLine("  JEJAK PENALARAN (Rule yang Aktif)");
            Console.WriteLine("================================================");
            foreach (string baris in wm.Log)
                Console.WriteLine("  " + baris);

            Console.WriteLine();
            Console.WriteLine("  Tekan Enter untuk keluar...");
            Console.ReadLine();
        }


        // ── NamaBoss, AlasanBoss, Keterangan ─────────────────────
        //
        //  Tiga method ini memakai serangkaian "if" untuk memetakan
        //  nama difficulty ke teks yang sesuai.
        //
        //  ── KENAPA if-if, BUKAN if-else if? ─────────────────────
        //
        //  DENGAN if-else if (lebih efisien, tapi sama hasilnya):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if      (d == "Legendary") return "Naga Kuno ...";     │
        //  │  else if (d == "Hard")      return "Naga";              │
        //  │  ...                                                    │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  DENGAN if-if dan return (sama, lebih singkat):
        //  ┌──────────────────────────────────────────────────────────┐
        //  │  if (d == "Legendary") return "Naga Kuno ..."; // ←     │
        //  │  if (d == "Hard")      return "Naga";          // ←     │
        //  │  // karena ada "return", kalau if pertama cocok        │
        //  │  // method langsung selesai — if berikutnya tidak dicek │
        //  └──────────────────────────────────────────────────────────┘
        //
        //  Keduanya identik secara logika. Pilihan gaya penulisan.
        static string NamaBoss(string d)
        {
            if (d == "Legendary") return "Naga Kuno (Boss Tertinggi)";
            if (d == "Hard") return "Naga";
            if (d == "Normal") return "Golem";
            if (d == "Easy") return "Goblin";
            return d;
        }

        static string AlasanBoss(string d)
        {
            if (d == "Legendary") return "Boss tertinggi karena performa sempurna di semua kategori";
            if (d == "Hard") return "Boss kuat karena player sudah berpengalaman dan efisien";
            if (d == "Normal") return "Boss standar karena performa seimbang, masih ada ruang berkembang";
            if (d == "Easy") return "Boss ringan agar player bisa belajar tanpa frustrasi";
            return "-";
        }

        static string Keterangan(string d)
        {
            if (d == "Legendary") return "Player sangat mahir! Tantangan tertinggi menanti.";
            if (d == "Hard") return "Player berpengalaman. Boss kuat untuk tantangan optimal.";
            if (d == "Normal") return "Performa seimbang. Boss standar yang sesuai.";
            if (d == "Easy") return "Player masih berkembang. Boss ringan untuk membangun skill.";
            return "-";
        }
    }
}