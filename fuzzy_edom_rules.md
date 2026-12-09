# Fuzzy Inference Rules — EDOM (Per Kategori: 20 Aturan Aktif + 5 Aturan Kombinasi Diarsipkan)

Status Aturan: **20 Aturan Aktif (`#1–#20`)** (**Layer 1:** 20 aturan Mamdani per kategori), dan **5 Aturan Kombinasi (`#21–#25`) Diarsipkan sementara** (`enabled = False` pada `Mutu/Python/fuzzy_mamdani_edom.py`).

1. **Layer 1 (`#1–#20`, Aktif)**: 4 modul Mamdani independen (masing-masing 5 aturan). Setiap kategori menerima rata-rata Likert mentah (`1–5`) dan menghasilkan skor crisp kategori $z^{\ast}_k \in [26.67, 93.33]$ via Mamdani (`min`/`max`) + Centroid (`[20, 100]`), lalu menghasilkan skor akhir EDOM $\bar{z}$.
2. **Layer 2 (`#21–#25`, Diarsipkan / Nonaktif)**: 5 aturan eksplisit berbasis mayoritas ($\ge 3$ dari 4 kategori) atas term linguistik crisp hasil Layer 1. Saat ini dinonaktifkan (`enabled = False`), sehingga skor akhir EDOM langsung menggunakan $\bar{z}$ tanpa penyesuaian *floor*/*cap*.

$$
\bar{z} = \frac{z^{\ast}_{\text{Pedagogik}} + z^{\ast}_{\text{Profesional}} + z^{\ast}_{\text{Kepribadian}} + z^{\ast}_{\text{Sosial}}}{4}
$$

---

## Layer 1 — Daftar 20 Aturan Inferensi Mamdani Per Kategori (`#1–#20`)

| Rule | Kategori | Kondisi Input (IF) | Konsekuen Output (THEN) |
| :---: | :--- | :--- | :--- |
| #1 | Pedagogik | Input_Pedagogik IS `Sangat_Kurang` | Output_Pedagogik IS `Sangat_Kurang` |
| #2 | Pedagogik | Input_Pedagogik IS `Kurang` | Output_Pedagogik IS `Kurang` |
| #3 | Pedagogik | Input_Pedagogik IS `Cukup` | Output_Pedagogik IS `Cukup` |
| #4 | Pedagogik | Input_Pedagogik IS `Baik` | Output_Pedagogik IS `Baik` |
| #5 | Pedagogik | Input_Pedagogik IS `Sangat_Baik` | Output_Pedagogik IS `Sangat_Baik` |
| #6 | Profesional | Input_Profesional IS `Sangat_Kurang` | Output_Profesional IS `Sangat_Kurang` |
| #7 | Profesional | Input_Profesional IS `Kurang` | Output_Profesional IS `Kurang` |
| #8 | Profesional | Input_Profesional IS `Cukup` | Output_Profesional IS `Cukup` |
| #9 | Profesional | Input_Profesional IS `Baik` | Output_Profesional IS `Baik` |
| #10 | Profesional | Input_Profesional IS `Sangat_Baik` | Output_Profesional IS `Sangat_Baik` |
| #11 | Kepribadian | Input_Kepribadian IS `Sangat_Kurang` | Output_Kepribadian IS `Sangat_Kurang` |
| #12 | Kepribadian | Input_Kepribadian IS `Kurang` | Output_Kepribadian IS `Kurang` |
| #13 | Kepribadian | Input_Kepribadian IS `Cukup` | Output_Kepribadian IS `Cukup` |
| #14 | Kepribadian | Input_Kepribadian IS `Baik` | Output_Kepribadian IS `Baik` |
| #15 | Kepribadian | Input_Kepribadian IS `Sangat_Baik` | Output_Kepribadian IS `Sangat_Baik` |
| #16 | Sosial | Input_Sosial IS `Sangat_Kurang` | Output_Sosial IS `Sangat_Kurang` |
| #17 | Sosial | Input_Sosial IS `Kurang` | Output_Sosial IS `Kurang` |
| #18 | Sosial | Input_Sosial IS `Cukup` | Output_Sosial IS `Cukup` |
| #19 | Sosial | Input_Sosial IS `Baik` | Output_Sosial IS `Baik` |
| #20 | Sosial | Input_Sosial IS `Sangat_Baik` | Output_Sosial IS `Sangat_Baik` |

---

## Arsip: Layer 2 — 5 Aturan Kombinasi Mayoritas (`#21–#25`) [Diarsipkan / Nonaktif]

> **Status Arsip:** Seluruh 5 aturan kombinasi (`#21–#25`) saat ini **diarsipkan (`enabled = False`)** di `Mutu/Python/fuzzy_mamdani_edom.py`. Selama diarsipkan, penilaian aktif hanya menjalankan 20 aturan Layer 1 (`#1–#20`) dan langsung menggunakan skor rata-rata 4 kategori ($\bar{z}$) sebagai skor akhir EDOM. Untuk mengaktifkan kembali di masa mendatang, ubah `enabled` menjadi `True` pada `COMBINATION_RULES`.

Masukan Layer 2 adalah keempat **term kategori crisp** hasil pemetaan $z^{\ast}_k$ pada tabel batas terkalibrasi (`Sangat_Baik >= 82.38`, `Baik >= 70.00`, `Cukup >= 50.00`, `Kurang >= 37.62`, `Sangat_Kurang < 37.62`). Definisikan jumlah kategori per tingkat:

- `n(Sangat_Baik)`: jumlah kategori berpredikat `Sangat_Baik`
- `n(>= Baik)`, `n(>= Cukup)`: jumlah kategori minimal pada tingkat tersebut
- `n(<= Kurang)`, `n(<= Sangat_Kurang)`: jumlah kategori maksimal pada tingkat tersebut

| Rule | Kondisi (IF) | Konsekuen (THEN) | Batas Skor | Status |
| :---: | :--- | :--- | :---: | :--- |
| #21 | `n(Sangat_Baik) >= 3` (minimal 3 kategori `Sangat_Baik`) | EDOM minimal `Sangat_Baik` (*floor*) | `>= 82.38` | **Wajib (arahan dosen)** |
| #22 | `n(>= Baik) >= 3` (minimal 3 kategori `Baik` atau lebih) | EDOM minimal `Baik` (*floor*) | `>= 70.00` | Usulan (konfirmasi dosen) |
| #23 | `n(>= Cukup) >= 3` (minimal 3 kategori `Cukup` atau lebih) | EDOM minimal `Cukup` (*floor*) | `>= 50.00` | Usulan (konfirmasi dosen) |
| #24 | `n(<= Kurang) >= 3` (minimal 3 kategori `Kurang` atau lebih rendah) | EDOM maksimal `Kurang` (*cap*) | `<= 49.99` | Usulan (konfirmasi dosen) |
| #25 | `n(<= Sangat_Kurang) >= 3` (minimal 3 kategori `Sangat_Kurang`) | EDOM maksimal `Sangat_Kurang` (*cap*) | `<= 37.61` | Usulan (konfirmasi dosen) |

### Mekanisme & Alasan Bentuk Floor / Cap
- **Mengapa *floor* dan *cap* (bukan *exact-match*)**: Aturan `#21` menerapkan arahan *"jika 3 kategori Sangat Baik, hasil akhir Sangat Baik apapun kategori ke-4"*, dan `#22–#25` memperluas logika mayoritas yang sama pada tingkat lain. Penggunaan *floor*/*cap* menjamin aturan tidak pernah menurunkan dosen yang skor dasarnya sudah lebih tinggi dan tidak pernah menaikkan dosen yang skor dasarnya sudah lebih rendah.
- **Evaluasi**:
  1. Hitung skor dasar $\bar{z}$ dan keempat term kategori dari $z^{\ast}_k$.
  2. Kumpulkan seluruh *floor* dan *cap* yang terpicu; ambil *floor* tertinggi atau *cap* terendah (keduanya tidak pernah terpicu bersamaan karena masing-masing butuh 3 dari 4 kategori).
  3. Sesuaikan skor ke dalam rentang aturan yang terpicu:
     - *Floor* ($F$): $z_{\text{final}} = \max(\bar{z},\ \text{batas bawah}(F))$ dengan batas bawah `Sangat_Baik = 82.38`, `Baik = 70.00`, `Cukup = 50.00`.
     - *Cap* ($C$): $z_{\text{final}} = \min(\bar{z},\ \text{batas atas}(C))$ dengan batas atas `Kurang = 49.99`, `Sangat_Kurang = 37.61` ($\text{batas bawah term berikutnya} - 0.01$).
  4. Jika tidak ada aturan kombinasi yang terpicu, $z_{\text{final}} = \bar{z}$.
  5. Turunkan Predikat & Huruf Mutu akhir dari $z_{\text{final}}$ agar skor dan huruf mutu selalu konsisten.
- **Deskripsi Teknis Jujur**: Layer 1 adalah inferensi fuzzy Mamdani; Layer 2 adalah basis aturan hierarkis berbasis kondisi jumlah (*count-based*) atas term linguistik crisp hasil Layer 1 (bukan atas derajat keanggotaan fuzzy).
- **Catatan Dampak**: Pada data realistis (rata-rata kategori sekitar `3.4–5.0`), aturan kombinasi hanya mengubah huruf mutu pada sekitar `~1%` kasus (umumnya naik). Aturan `#24` dan `#25` dapat **menurunkan** huruf mutu (misalnya `(2, 2, 2, 5)` turun dari `C / 53.33` menjadi `D / 49.99`), sehingga implementasi menyimpan flag `enabled` per aturan agar `#22–#25` dapat diaktifkan/dinonaktifkan sesuai konfirmasi dosen.

---

## Arsip: Tabel Skenario Referensi & Verifikasi Layer 2 (16 Kasus Uji)

> **Catatan:** Kolom `Final EDOM (Layer 2 Arsip)` adalah referensi saat aturan `#21–#25` diaktifkan. Pada konfigurasi aktif saat ini (20 aturan), skor yang dipakai adalah kolom **Base $\bar{z}$**.

Masukan `(Pedagogik, Profesional, Kepribadian, Sosial)` pada skala Likert `1–5`:

| Input `(Ped, Pro, Kep, Sos)` | Base $\bar{z}$ (Grade) | Aturan Layer 2 Terpicu | Final EDOM ($z_{\text{final}}$) | Final Grade |
| :--- | :---: | :--- | :---: | :---: |
| `5, 5, 5, 1` | `76.67` (B) | `#21, #22, #23` | **`82.38`** | **`A`** |
| `5, 5, 5, 2` | `80.00` (B) | `#21, #22, #23` | **`82.38`** | **`A`** |
| `4.6, 4.6, 4.6, 1` | `69.30` (C) | `#21, #22, #23` | **`82.38`** | **`A`** |
| `4.5, 4.5, 4.5, 1` | `68.45` (C) | `#21, #22, #23` | **`82.38`** | **`A`** |
| `4.4, 4.4, 4.4, 5` | `84.46` (A) | `#22, #23` | **`84.46`** | **`A`** |
| `4.0, 4.0, 4.0, 1` | `66.67` (C) | `#22, #23` | **`70.00`** | **`B`** |
| `3.0, 3.0, 3.0, 5` | `68.33` (C) | `#23` | **`68.33`** | **`C`** |
| `2.5, 2.5, 2.5, 1` | `44.17` (D) | `#23` | **`50.00`** | **`C`** |
| `5, 5, 2, 2` | `66.67` (C) | *(tidak ada)* | **`66.67`** | **`C`** |
| `2, 2, 2, 5` | `53.33` (C) | `#24` | **`49.99`** | **`D`** |
| `1.2, 1.2, 1.2, 5` | `48.16` (D) | `#24, #25` | **`37.61`** | **`E`** |
| `4.66, 4.63, 4.67, 4.67` | `84.31` (A) | `#21, #22, #23` | **`84.31`** | **`A`** |
| `3.5, 4.0, 3.8, 3.2` | `72.50` (B) | `#22, #23` | **`72.50`** | **`B`** |
| `1.8, 2.4, 2.0, 2.5` | `44.50` (D) | `#24` | **`44.50`** | **`D`** |
| `5, 5, 5, 5` | `93.33` (A) | `#21, #22, #23` | **`93.33`** | **`A`** |
| `1, 1, 1, 1` | `26.67` (E) | `#24, #25` | **`26.67`** | **`E`** |
