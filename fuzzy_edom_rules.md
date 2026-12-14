# Fuzzy Inference Rules — EDOM (Hierarchical Mamdani FIS: 75 Aturan, 4 Input → 1 Output)

Arsitektur aktif: **Hierarchical Mamdani Fuzzy Inference System (HFS)** dengan **4 variabel input** (`Pedagogik`, `Profesional`, `Kepribadian`, `Sosial`), **2 variabel antara** (`Kompetensi_Akademik`, `Kompetensi_Karakter`), dan **1 variabel output tunggal** (`Kinerja_EDOM`), diimplementasikan di `Mutu/Python/fuzzy_mamdani_edom.py`.

```mermaid
flowchart LR
    P["Pedagogik (1..5)"] --> S1A["FIS Tahap 1A\n25 Aturan (#1-#25)"]
    R["Profesional (1..5)"] --> S1A
    K["Kepribadian (1..5)"] --> S1B["FIS Tahap 1B\n25 Aturan (#26-#50)"]
    S["Sosial (1..5)"] --> S1B
    S1A -->|"mu_Akademik"| S2["FIS Tahap 2\n25 Aturan (#51-#75)"]
    S1B -->|"mu_Karakter"| S2
    S2 --> OUT["1 Output Tunggal: Kinerja_EDOM\nCentroid [20..100] -> 26.67..93.33"]
```

---

## Ringkasan Basis Aturan (Total 75 Aturan Lengkap, Zero Dead-Zone)

- **Tahap 1A (`#1–#25`, 25 aturan):** `IF Pedagogik IS ... AND Profesional IS ... THEN Kompetensi_Akademik IS ...`
- **Tahap 1B (`#26–#50`, 25 aturan):** `IF Kepribadian IS ... AND Sosial IS ... THEN Kompetensi_Karakter IS ...`
- **Tahap 2 (`#51–#75`, 25 aturan):** `IF Kompetensi_Akademik IS ... AND Kompetensi_Karakter IS ... THEN Kinerja_EDOM IS ...`

> **Catatan Propagasi Fuzzy-ke-Fuzzy:** Tahap 1A dan 1B meneruskan derajat keanggotaan fuzzy ($\mu_{\text{Akademik}}$ dan $\mu_{\text{Karakter}}$) **langsung** ke Tahap 2 via operator `MIN` (AND) dan `MAX` (agregasi), tanpa defuzzifikasi perantara. Hanya ada **1 kali Defuzzifikasi Centroid** pada output tunggal `Kinerja_EDOM` (`[20, 100]`), sehingga tidak terjadi penyusutan rentang ganda dan titik kalibrasi (`26.67 – 93.33`) tetap terjaga penuh.

Singkatan term input/antara: `SK` = Sangat Kurang, `K` = Kurang, `C` = Cukup, `B` = Baik, `SB` = Sangat Baik.

---

## Tahap 1A — Matriks Kompetensi Akademik (`#1–#25`)
**Input:** `Pedagogik` (baris) × `Profesional` (kolom) → **Output Antara:** `Kompetensi_Akademik`

Prinsip domain:
- **Pedagogik** memiliki *tie-break* `+1` level pada sel asimetris (mis. `(C, K) → C` vs `(K, C) → K`); bersama prioritas Tahap 2 menghasilkan efek terukur `(4,4,3,3) → 80.00 (B)` vs `(3,3,4,4) → 60.00 (C)`.
- **Penalti ketimpangan (batas atas per-sel):** jika salah satu bernilai `SK`, hasil tidak pernah bisa `Baik` apalagi `Sangat_Baik` (maksimal `Cukup` saat lawannya `SB`).
- **Revisi Opsi A pada baris `B`:** `#18 (B, C): B → C` dan `#20 (B, SB): B → SB` untuk menyempitkan plateau di sekitar `(4, 4, 4, 4)`.

| Pedagogik \ Profesional | `SK` | `K` | `C` | `B` | `SB` |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **`SK`** | `#1: SK` | `#2: SK` | `#3: K` | `#4: K` | `#5: C` |
| **`K`** | `#6: SK` | `#7: K` | `#8: K` | `#9: C` | `#10: C` |
| **`C`** | `#11: K` | `#12: C` | `#13: C` | `#14: C` | `#15: B` |
| **`B`** | `#16: K` | `#17: C` | `#18: C` | `#19: B` | `#20: SB` |
| **`SB`** | `#21: C` | `#22: C` | `#23: B` | `#24: SB` | `#25: SB` |

---

## Tahap 1B — Matriks Kompetensi Karakter (`#26–#50`)
**Input:** `Kepribadian` (baris) × `Sosial` (kolom) → **Output Antara:** `Kompetensi_Karakter`

Prinsip domain:
- **Kepribadian** (etika, integritas, keteladanan) memiliki *tie-break* `+1` level dibanding Sosial pada sel asimetris (mis. `(C, K) → C` vs `(K, C) → K`).
- **Batas atas per-sel etika:** jika `Kepribadian = SK`, meskipun `Sosial = SB`, `Kompetensi_Karakter` tetap tertahan di `Kurang` (`#30`).
- **Revisi Opsi A pada baris `B` (konsisten dengan Tahap 1A):** `#43 (B, C): B → C` dan `#45 (B, SB): B → SB`.

| Kepribadian \ Sosial | `SK` | `K` | `C` | `B` | `SB` |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **`SK`** | `#26: SK` | `#27: SK` | `#28: K` | `#29: K` | `#30: K` |
| **`K`** | `#31: SK` | `#32: K` | `#33: K` | `#34: C` | `#35: C` |
| **`C`** | `#36: K` | `#37: C` | `#38: C` | `#39: C` | `#40: B` |
| **`B`** | `#41: K` | `#42: C` | `#43: C` | `#44: B` | `#45: SB` |
| **`SB`** | `#46: C` | `#47: C` | `#48: B` | `#49: SB` | `#50: SB` |

---

## Tahap 2 — Matriks Output Tunggal `Kinerja_EDOM` (`#51–#75`)
**Input:** `Kompetensi_Akademik` (baris) × `Kompetensi_Karakter` (kolom) → **Output Tunggal:** `Kinerja_EDOM`

Label Keputusan Output Tunggal (`Kinerja_EDOM` pada domain `[20, 100]`):
- **`E`** (`< 37.62`, min `26.67`): **Perlu Pembinaan Khusus** *(predikat UI: Sangat Kurang)*
- **`D`** (`37.62 – 49.99`): **Perlu Evaluasi** *(predikat UI: Kurang)*
- **`C`** (`50.00 – 69.99`): **Memenuhi Standar** *(predikat UI: Cukup)*
- **`B`** (`70.00 – 82.37`): **Berkinerja Baik** *(predikat UI: Baik)*
- **`A`** (`>= 82.38`, maks `93.33`): **Sangat Berprestasi** *(predikat UI: Sangat Baik)*

Prinsip domain:
- **Prioritas Akademik (`+1` level *tie-break*):** `(B, C) → B` (`#68`) sedangkan `(C, B) → C` (`#64`), sehingga `(4,4,3,3) → 80.00 (B)` vs `(3,3,4,4) → 60.00 (C)`.
- **Batas atas per-sel di matriks Tahap 2 (bukan mekanisme *post-processing* terpisah):**
  - Kolom `Karakter = SK` dibatasi maksimal `Memenuhi Standar (C)` (`#71`) meskipun `Akademik = SB`.
  - Baris `Akademik = SK` dibatasi maksimal `Perlu Evaluasi (D)` (`#55`) meskipun `Karakter = SB`.
- **Revisi sel `#70 (B, SB): B → A (SB)`:** agar peningkatan `Kompetensi_Karakter` ke `SB` saat `Kompetensi_Akademik = B` tercermin pada output akhir (`(4,4,5,4)` dan `(4,4,4,5)` naik dari `80.00` ke `93.33`).

| Akademik \ Karakter | `SK` | `K` | `C` | `B` | `SB` |
| :--- | :---: | :---: | :---: | :---: | :---: |
| **`SK`** | `#51: E` | `#52: E` | `#53: E` | `#54: D` | `#55: D` |
| **`K`** | `#56: E` | `#57: D` | `#58: D` | `#59: C` | `#60: C` |
| **`C`** | `#61: D` | `#62: C` | `#63: C` | `#64: C` | `#65: B` |
| **`B`** | `#66: D` | `#67: C` | `#68: B` | `#69: B` | `#70: A` |
| **`SB`** | `#71: C` | `#72: C` | `#73: B` | `#74: A` | `#75: A` |

---

## Skenario Uji Verifikasi (Non-Linearitas & Perbedaan dari Rata-rata)

| Kasus Uji `(Ped, Pro, Kep, Sos)` | Rata-rata Linear (`×20`) | Tahap 1 (`Akad`, `Kar`) | Output Tunggal `Kinerja_EDOM` | Huruf & Keputusan Mutu |
| :--- | :---: | :---: | :---: | :--- |
| `5.0, 5.0, 5.0, 5.0` | `100.00` | `93.33`, `93.33` | **`93.33`** | **`A`** — Sangat Berprestasi |
| `4.0, 4.0, 4.0, 4.0` | `80.00` | `80.00`, `80.00` | **`80.00`** | **`B`** — Berkinerja Baik |
| `3.0, 3.0, 3.0, 3.0` | `60.00` | `60.00`, `60.00` | **`60.00`** | **`C`** — Memenuhi Standar |
| `1.0, 1.0, 1.0, 1.0` | `20.00` | `26.67`, `26.67` | **`26.67`** | **`E`** — Perlu Pembinaan Khusus |
| `5.0, 5.0, 1.0, 1.0` *(Veto Karakter)* | `60.00` | `93.33`, `26.67` | **`60.00`** | **`C`** — Memenuhi Standar |
| `1.0, 1.0, 5.0, 5.0` *(Veto Akademik)* | `60.00` | `26.67`, `93.33` | **`40.00`** | **`D`** — Perlu Evaluasi |
| `4.0, 4.0, 3.0, 3.0` *(Prioritas Akademik)* | `70.00` | `80.00`, `60.00` | **`80.00`** | **`B`** — Berkinerja Baik |
| `3.0, 3.0, 4.0, 4.0` *(Prioritas Karakter)* | `70.00` | `60.00`, `80.00` | **`60.00`** | **`C`** — Memenuhi Standar |
| `5.0, 5.0, 1.0, 5.0` *(Etika SK, Sosial SB)* | `80.00` | `93.33`, `40.00` | **`60.00`** | **`C`** — Memenuhi Standar |
| `3.7220, 3.9375, 4.0835, 3.7500` *(Sample)* | `77.47` | `73.70`, `74.28` | **`73.77`** | **`B`** — Berkinerja Baik |

---

## Known Limitation: Plateau di Mid-Range

Karena basis aturan menggunakan **diskretisasi 5×5** (5 term per variabel), beberapa sel bertetangga pada satu baris atau kolom tetap harus memetakan ke term output yang sama agar sifat **monotonisitas** dan **prioritas *tie-break*** terjaga. Akibatnya, terdapat area datar (*plateau*) parsial pada *mid-range*, misalnya dari `(4,4,4,4)` → `80.00`, menurunkan `Kepribadian` atau `Sosial` dari `4 → 3` masih menghasilkan `80.00` karena sel Tahap 2 `(B, C) → B` (`#68`) dipertahankan untuk menjaga *tie-break* Akademik `(4,4,3,3) → 80.00` vs `(3,3,4,4) → 60.00`.

### Hasil Sensitivity Test (1.296 Titik Grid, `Δ = ±0.5`, Ambang `≥ 0.5` Poin)

Perbandingan sebelum vs sesudah revisi minimal 5 sel (`#18`, `#20`, `#43`, `#45`, `#70`):

| Input | Sebelum (Naik) | Sesudah (Naik) | Sebelum (Turun) | Sesudah (Turun) |
| :--- | :---: | :---: | :---: | :---: |
| **Pedagogik** | `44.52%` | **`45.76%`** | `47.92%` | **`51.85%`** |
| **Profesional** | `44.37%` | **`47.53%`** | `39.81%` | **`44.98%`** |
| **Kepribadian** | `34.95%` | **`35.49%`** | `38.58%` | **`40.12%`** |
| **Sosial** | `30.32%` | **`33.41%`** | `29.55%` | **`35.80%`** |

Dampak pada titik `(4,4,4,4)` (`80.00`):
- `Profesional`: `3 → 4 → 5` kini menghasilkan **`60.00 → 80.00 → 93.33`** *(sebelumnya `80 → 80 → 80`)*.
- `Kepribadian` & `Sosial`: `3 → 4 → 5` kini menghasilkan **`80.00 → 80.00 → 93.33`** *(sebelumnya `80 → 80 → 80`)*.

*Future work:* validasi kalibrasi matriks terhadap 30–50 kasus uji pakar/dosen (di luar ruang lingkup revisi saat ini).
