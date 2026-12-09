# Desain Input & Output Fuzzy Mamdani — EDOM (Per Kategori: 20 Aturan Aktif + Arsip Layer 2)

Sistem penilaian **Mutu (EDOM)** mengubah jawaban kuesioner mahasiswa (27 butir, skala Likert `1–5`) menjadi satu **Skor EDOM Total** dan **Huruf Mutu (`A–E`)** dengan **20 aturan aktif** (sementara **5 aturan kombinasi Layer 2 `#21–#25` diarsipkan**):

1. **Layer 1 — Inferensi Mamdani Per Kategori (`#1–#20`, Aktif)**: 4 modul inferensi independen (masing-masing 5 aturan = 20 aturan). Setiap kategori menerima rata-rata mentah jawaban Likert (`1–5`, presisi penuh tanpa pembulatan awal) dan menghasilkan skor crisp kategori $z^{\ast}_k$ melalui inferensi Mamdani (`min`/`max`) dan defuzzifikasi Centroid pada semesta `[20, 100]`.
2. **Skor EDOM Total ($\bar{z}$, Aktif)**: Rata-rata sederhana dari keempat skor kategori Layer 1 yang belum dibulatkan, lalu dibulatkan *half-up* ke 2 angka desimal untuk menghasilkan **Skor EDOM Total** dan **Huruf Mutu (`A–E`)**.
3. **Layer 2 — Aturan Kombinasi Mayoritas (`#21–#25`, Diarsipkan / Nonaktif Sementara)**: 5 aturan eksplisit berbasis jumlah kategori ($\ge 3$ dari 4 kategori) tetap tersimpan sebagai arsip pada `COMBINATION_RULES` dengan flag `enabled = False` untuk keperluan aktivasi kembali di masa mendatang.

$$
\bar{z} = \frac{z^{\ast}_{\text{Pedagogik}} + z^{\ast}_{\text{Profesional}} + z^{\ast}_{\text{Kepribadian}} + z^{\ast}_{\text{Sosial}}}{4}
$$

> **Catatan Bobot Kategori:** Keempat kategori diberi bobot setara (`25%` per kategori) pada perhitungan $\bar{z}$. Karena jumlah butir tiap kategori berbeda (Pedagogik 9 butir, Profesional 8 butir, Kepribadian 6 butir, Sosial 4 butir), satu butir Sosial memiliki pengaruh sekitar `2.25×` dibanding satu butir Pedagogik.

---

## Ringkasan Instrumen & Alur Pipeline

| Kategori | Nomor Butir | Jumlah Butir |
| :--- | :---: | :---: |
| Pedagogik | `#1–#9` | 9 |
| Profesional | `#10–#17` | 8 |
| Kepribadian | `#18–#23` | 6 |
| Sosial | `#24–#27` | 4 |
| **Total** | **`#1–#27`** | **27** |

### Alur Perhitungan (Per Dosen / Kelas)
1. **Kumpulkan** seluruh jawaban Likert (`1–5`) per kategori dari semua responden (abaikan jawaban kosong).
2. **Agregasikan** menjadi satu nilai crisp per kategori berupa rata-rata biasa (*plain mean*) dengan presisi penuh — **tidak dibulatkan** sebelum fuzzifikasi, dan **tidak ada penilaian/fuzzifikasi per butir pertanyaan**.
3. **Fuzzifikasi** rata-rata tiap kategori terhadap 5 himpunan input `[1, 5]`.
4. **Inferensi Layer 1**: Jalankan 5 aturan Mamdani kategori tersebut (`min` untuk implikasi, `max` untuk agregasi).
5. **Defuzzifikasi Centroid**: Hitung $z^{\ast}_k$ pada semesta output `[20, 100]` menggunakan integrasi trapesium (grid `0.05`).
6. **Skor Dasar ($\bar{z}$)**: Hitung rata-rata keempat $z^{\ast}_k$ (sebelum pembulatan), lalu bulatkan *half-up* 2 desimal.
7. **Evaluasi Layer 2 (`#21–#25`, Saat Ini Diarsipkan)**: Secara bawaan `enabled = False`, sehingga $z_{\text{final}} = \bar{z}$. Jika diaktifkan kembali, turunkan term crisp tiap kategori dari $z^{\ast}_k$ dan terapkan *floor*/*cap*.
8. **Predikat & Huruf Mutu**: Petakan $z_{\text{final}}$ pada tabel batas terkalibrasi (`A–E`).

---

## Layer 1 — Variabel Input (Skor Kuesioner EDOM per Kategori, Skala Likert `[1, 5]`)

Keempat kategori menggunakan fungsi keanggotaan input yang identik dengan himpunan tepi berbentuk **segitiga bahu (*half triangle*)**.

### 1. Input EDOM — Pedagogik (9 Butir: `#1–#9`)

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 1–2 | `[1, 1, 2]` | Segitiga Kanan (*half triangle*) |
| Kurang | 1–3 | `[1, 2, 3]` | Segitiga |
| Cukup | 2–4 | `[2, 3, 4]` | Segitiga |
| Baik | 3–5 | `[3, 4, 5]` | Segitiga |
| Sangat Baik | 4–5 | `[4, 5, 5]` | Segitiga Kiri (*half triangle*) |

### 2. Input EDOM — Profesional (8 Butir: `#10–#17`)

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 1–2 | `[1, 1, 2]` | Segitiga Kanan (*half triangle*) |
| Kurang | 1–3 | `[1, 2, 3]` | Segitiga |
| Cukup | 2–4 | `[2, 3, 4]` | Segitiga |
| Baik | 3–5 | `[3, 4, 5]` | Segitiga |
| Sangat Baik | 4–5 | `[4, 5, 5]` | Segitiga Kiri (*half triangle*) |

### 3. Input EDOM — Kepribadian (6 Butir: `#18–#23`)

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 1–2 | `[1, 1, 2]` | Segitiga Kanan (*half triangle*) |
| Kurang | 1–3 | `[1, 2, 3]` | Segitiga |
| Cukup | 2–4 | `[2, 3, 4]` | Segitiga |
| Baik | 3–5 | `[3, 4, 5]` | Segitiga |
| Sangat Baik | 4–5 | `[4, 5, 5]` | Segitiga Kiri (*half triangle*) |

### 4. Input EDOM — Sosial (4 Butir: `#24–#27`)

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 1–2 | `[1, 1, 2]` | Segitiga Kanan (*half triangle*) |
| Kurang | 1–3 | `[1, 2, 3]` | Segitiga |
| Cukup | 2–4 | `[2, 3, 4]` | Segitiga |
| Baik | 3–5 | `[3, 4, 5]` | Segitiga |
| Sangat Baik | 4–5 | `[4, 5, 5]` | Segitiga Kiri (*half triangle*) |

---

## Layer 1 — Variabel Output (Nilai Fuzzy per Kategori, Skala `[20, 100]`)

Masing-masing kategori kompetensi menjadi variabel output fuzzy tersendiri dengan semesta pembicaraan `[20, 100]`, himpunan tepi segitiga bahu (*half triangle*), dan defuzzifikasi **Centroid (Center of Area)**:

$$
z^{\ast}_k = \frac{\int_{20}^{100} z \cdot \mu_{\text{agg}}(z)\,dz}{\int_{20}^{100} \mu_{\text{agg}}(z)\,dz}
$$

### 1. Output Kompetensi Pedagogik

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 20–40 | `[20, 20, 40]` | Segitiga Kanan (*half triangle*) |
| Kurang | 20–60 | `[20, 40, 60]` | Segitiga |
| Cukup | 40–80 | `[40, 60, 80]` | Segitiga |
| Baik | 60–100 | `[60, 80, 100]` | Segitiga |
| Sangat Baik | 80–100 | `[80, 100, 100]` | Segitiga Kiri (*half triangle*) |

### 2. Output Kompetensi Profesional

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 20–40 | `[20, 20, 40]` | Segitiga Kanan (*half triangle*) |
| Kurang | 20–60 | `[20, 40, 60]` | Segitiga |
| Cukup | 40–80 | `[40, 60, 80]` | Segitiga |
| Baik | 60–100 | `[60, 80, 100]` | Segitiga |
| Sangat Baik | 80–100 | `[80, 100, 100]` | Segitiga Kiri (*half triangle*) |

### 3. Output Kompetensi Kepribadian

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 20–40 | `[20, 20, 40]` | Segitiga Kanan (*half triangle*) |
| Kurang | 20–60 | `[20, 40, 60]` | Segitiga |
| Cukup | 40–80 | `[40, 60, 80]` | Segitiga |
| Baik | 60–100 | `[60, 80, 100]` | Segitiga |
| Sangat Baik | 80–100 | `[80, 100, 100]` | Segitiga Kiri (*half triangle*) |

### 4. Output Kompetensi Sosial

| Himpunan Fuzzy | Range | Parameter `[a, b, c]` | Bentuk Kurva |
| :--- | :---: | :---: | :--- |
| Sangat Kurang | 20–40 | `[20, 20, 40]` | Segitiga Kanan (*half triangle*) |
| Kurang | 20–60 | `[20, 40, 60]` | Segitiga |
| Cukup | 40–80 | `[40, 60, 80]` | Segitiga |
| Baik | 60–100 | `[60, 80, 100]` | Segitiga |
| Sangat Baik | 80–100 | `[80, 100, 100]` | Segitiga Kiri (*half triangle*) |

### Karakteristik Defuzzifikasi & Nilai Referensi Kategori Tunggal

Karena himpunan tepi output berbentuk segitiga bahu (*half triangle*), centroid pada input maksimum `5.0` adalah $(80 + 100 + 100)/3 = \mathbf{93.33}$ (bukan `100.00`), dan pada input minimum `1.0` adalah $(20 + 20 + 40)/3 = \mathbf{26.67}$ (bukan `20.00`). Rentang skor centroid yang dapat dicapai adalah **`26.67 – 93.33`**.

| Rata-rata Likert | `1.0` | `1.5` | `2.0` | `2.5` | `3.0` | `3.5` | `4.0` | `4.5` | `5.0` |
| :--- | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: | :---: |
| **Skor Centroid $z^{\ast}_k$** | `26.67` | **`37.62`** | `40.00` | **`50.00`** | `60.00` | **`70.00`** | `80.00` | **`82.38`** | `93.33` |

> Jika tampilan skala penuh `20–100` dibutuhkan secara terpisah, gunakan nilai tampilan opsional `display_score` berikut tanpa mengubah nilai `crisp_score` mentah:

$$
z_{\text{display}} = 20 + 80 \cdot \frac{z - 26.67}{66.67}
$$

---

## Layer 2 — Agregasi Akhir, Arsip Aturan Kombinasi (`#21–#25`) [Diarsipkan / Nonaktif Sementara], & Tabel Predikat

> **Status Arsip:** Aturan kombinasi `#21–#25` dinonaktifkan sementara (`enabled = False` di `Mutu/Python/fuzzy_mamdani_edom.py`). Spesifikasi berikut dipertahankan sebagai dokumentasi arsip apabila aturan kombinasi diaktifkan kembali.

### Variabel Input & Output Layer 2
- **Input Layer 2**:
  1. Skor dasar $\bar{z}$ (rata-rata keempat $z^{\ast}_k$, dibulatkan *half-up* 2 desimal).
  2. Keempat **term kategori crisp** (`Sangat_Kurang`, `Kurang`, `Cukup`, `Baik`, `Sangat_Baik`) yang diturunkan dari masing-masing $z^{\ast}_k$ menggunakan tabel predikat terkalibrasi di bawah.
- **Evaluasi Layer 2 (`#21–#25`, lihat `fuzzy_edom_rules.md`)**:
  - Jika satu atau lebih aturan *floor* (`#21–#23`) terpicu, ambil batas bawah tertinggi: $z_{\text{final}} = \max(\bar{z},\ \text{batas bawah}(F))$ dengan `Sangat_Baik = 82.38`, `Baik = 70.00`, `Cukup = 50.00`.
  - Jika satu atau lebih aturan *cap* (`#24–#25`) terpicu, ambil batas atas terendah: $z_{\text{final}} = \min(\bar{z},\ \text{batas atas}(C))$ dengan `Kurang = 49.99`, `Sangat_Kurang = 37.61` ($\text{batas bawah term berikutnya} - 0.01$).
  - Aturan *floor* dan *cap* tidak pernah terpicu bersamaan (masing-masing membutuhkan minimal 3 dari 4 kategori).
  - Jika tidak ada aturan Layer 2 yang terpicu, maka $z_{\text{final}} = \bar{z}$.
- **Output Akhir**: Skor EDOM Total ($z_{\text{final}}$), Predikat, dan Huruf Mutu (`A–E`).

> **Deskripsi Teknis Layer 2:** Layer 1 adalah inferensi fuzzy Mamdani. Layer 2 adalah basis aturan hierarkis berbasis kondisi jumlah (*count-based*) atas term linguistik crisp hasil Layer 1 (bukan atas derajat keanggotaan fuzzy).

### Tabel Pemetaan Predikat & Huruf Mutu (Kalibrasi Titik Potong Input Crossover)

Batas predikat dikalibrasi pada skor centroid yang dihasilkan mesin saat rata-rata input Likert tepat berada di titik potong keanggotaan `0.5` (`1.5`, `2.5`, `3.5`, `4.5`) menggunakan interval setengah terbuka (*half-open*). Tabel yang sama digunakan untuk menentukan **term tiap kategori** ($z^{\ast}_k$) maupun **huruf mutu akhir** ($z_{\text{final}}$):

| Rentang Skor (`z*` / `z_final`) | Predikat | Huruf Mutu | Setara Rata-rata Likert |
| :---: | :--- | :---: | :---: |
| `>= 82.38` | Sangat Baik | `A` | `>= 4.5` |
| `70.00 <= z < 82.38` | Baik | `B` | `3.5 – 4.5` |
| `50.00 <= z < 70.00` | Cukup | `C` | `2.5 – 3.5` |
| `37.62 <= z < 50.00` | Kurang | `D` | `1.5 – 2.5` |
| `< 37.62` | Sangat Kurang | `E` | `< 1.5` |
