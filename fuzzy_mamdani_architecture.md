# Hierarchical Mamdani Fuzzy Inference System in Mutu (EDOM)

This document explains **why** Mutu (Evaluasi Dosen Oleh Mahasiswa) evaluates lecturer performance with a **75-Rule Hierarchical Mamdani Fuzzy Inference System (4 Inputs → 1 Output)** instead of linear `likert * 20` scaling or 1-to-1 per-category mappings, **how** the two-stage fuzzy-to-fuzzy pipeline works, and **which files** handle the Python fuzzy engine, .NET 8 ↔ Python bridge, data services, and interactive visualization UI.

---

## 1. Why Hierarchical MISO Mamdani (75 Rules) Instead of Linear or 1-to-1 Mapping?

1. **True Multi-Input Single-Output (MISO) Reasoning**
   - A conventional 1-to-1 per-category setup (`IF Pedagogik IS Baik THEN Output_Pedagogik IS Baik`) followed by an external arithmetic average acts merely as a scale converter.
   - Instead, Mutu combines all **4 Likert inputs** (`Pedagogik`, `Profesional`, `Kepribadian`, `Sosial`) inside the fuzzy inference engine into **1 single holistic output**: **`Kinerja_EDOM`** (*Perlu Pembinaan Khusus* to *Sangat Berprestasi*, `26.67–93.33`).
2. **Solving Combinatorial Explosion Without Dead Zones**
   - With 4 inputs × 5 fuzzy sets each, a flat Cartesian rule base requires $5^4 = 625$ rules, whereas picking only ~20–30 manual rules leaves ~600 dead zones where no rule fires.
   - A **2-stage Hierarchical Fuzzy System (HFS)** groups the 4 competencies into 2 domain-aligned intermediate dimensions (**Kompetensi Akademik** = `Pedagogik × Profesional`, **Kompetensi Karakter** = `Kepribadian × Sosial`), then fuses them in Stage 2 into **`Kinerja_EDOM`**. Total rules = **`25 + 25 + 25 = 75` rules** — **100% complete (zero dead zones)** and easily auditable in 3 `5×5` matrices.
3. **Non-Linear Domain Priority & Per-Cell Upper Bounds**
   - Academic competence (`Pedagogik`, `Profesional`) carries a `+1` level tie-break advantage (`(4,4,3,3) → 80.00 (B)` vs `(3,3,4,4) → 60.00 (C)`).
   - Severe imbalance is bounded directly via per-cell consequents in the Stage 2 matrix (not a separate post-processing layer): `Akademik = SK` is capped at `Perlu Evaluasi (D)` (`(1,1,5,5) → 40.00 (D)`), and `Karakter = SK` is capped at `Memenuhi Standar (C)` (`(5,5,1,1) → 60.00 (C)`).
   - *Known limitation:* 5×5 discretization still exhibits partial mid-range plateaus (e.g. lowering `Kepribadian` or `Sosial` from `4 → 3` at `(4,4,4,4)` remains `80.00` due to Stage 2 rule `#68 (B, C) → B`). See the sensitivity report in `fuzzy_edom_rules.md`.

---

## 2. End-to-End Architecture & File Map

```mermaid
flowchart LR
    PG["PostgreSQL\n(jawaban_evaluasi)\n4 Likert Means (1..5)"] --> SVC["Domain Services\nDosenPortalService.vb\nAdminDashboardService.vb\nAdminMasterService.vb"]
    SVC --> BRIDGE[".NET ↔ Python Bridge\nFuzzyMamdaniService.vb\n(Cache + JSON --batch)"]
    UI["Interactive Graph UI\nFuzzyVisualizationDialog.vb\n(--trace mode)"] --> BRIDGE
    BRIDGE --> PY["Python Hierarchical Mamdani Engine\nMutu/Python/fuzzy_mamdani_edom.py\n(75 Rules: 1A 25 + 1B 25 + Stage2 25 -> 1 Output)"]
    PY --> BRIDGE
    BRIDGE --> SVC
    BRIDGE --> UI
```

### Key Files

| Layer | File Path | Responsibility |
| :--- | :--- | :--- |
| **Hierarchical Mamdani Engine (Python)** | `Mutu/Python/fuzzy_mamdani_edom.py` | Pure Python 3 stdlib engine. Implements Likert `[1..5]` triangular fuzzification, 75 Mamdani rules (`#1–#25` Akademik, `#26–#50` Karakter, `#51–#75` Kinerja EDOM), direct fuzzy-to-fuzzy `MIN`/`MAX` chaining, single Centroid defuzzification (`[20, 100]`, `step = 0.05`), and CLI modes (`--batch`, `--trace`, `--self-test`). |
| **Rule Specification** | `fuzzy_edom_rules.md` | Full specification of all 3 `5×5` rule matrices (`#1–#75`) and non-linear verification scenarios. |
| **.NET ↔ Python Bridge** | `Mutu/Services/FuzzyMamdaniService.vb` | Runs `fuzzy_mamdani_edom.py` via `System.Diagnostics.Process` with `ConcurrentDictionary` caching, batch JSON stdin/stdout, and `--trace` parsing. |
| **Interactive Graph Inspector** | `Mutu/Forms/Common/FuzzyVisualizationDialog.vb` | Plots the 4 input fuzzification curves, the **true Stage 2 aggregated output curve** for `Kinerja_EDOM` with its single Centroid line, and the active rules table from the 75 rules. |
| **Predicate / Export Alignment** | `Mutu/Services/AdminExportHelper.vb` & `ExportReportService.vb` | Maps calibrated half-open thresholds (`>= 82.38` A, `>= 70.00` B, `>= 50.00` C, `>= 37.62` D, `< 37.62` E) to UI badges and reports. |

---

## 3. Mathematical Pipeline (`fuzzy_mamdani_edom.py`)

### Stage 0: 4 Likert Inputs (`[1.0, 5.0]`)
Each category mean (`Pedagogik`, `Profesional`, `Kepribadian`, `Sosial`) is fuzzified against 5 overlapping triangular membership functions:
- `Sangat_Kurang`: `(1.0, 1.0, 2.0)`
- `Kurang`: `(1.0, 2.0, 3.0)`
- `Cukup`: `(2.0, 3.0, 4.0)`
- `Baik`: `(3.0, 4.0, 5.0)`
- `Sangat_Baik`: `(4.0, 5.0, 5.0)`

### Stage 1A & 1B: Intermediate Mamdani Inference (50 Rules)
- **Stage 1A (`#1–#25`)**: $\alpha = \min(\mu_{\text{Ped}}(p), \mu_{\text{Pro}}(r))$, aggregated via $\max$ into $\mu_{\text{Akademik}}(t)$.
- **Stage 1B (`#26–#50`)**: $\alpha = \min(\mu_{\text{Kep}}(k), \mu_{\text{Sos}}(s))$, aggregated via $\max$ into $\mu_{\text{Karakter}}(t)$.

### Stage 2: Final Single-Output Inference (`#51–#75`) & Centroid Defuzzification
- **Direct Fuzzy-to-Fuzzy Chaining**: $\alpha = \min(\mu_{\text{Akademik}}(a), \mu_{\text{Karakter}}(c))$, aggregated via $\max$ into $\mu_{\text{Kinerja\_EDOM}}(t)$.
- **Single Centroid Defuzzification** on `Kinerja_EDOM` domain `[20.0, 100.0]` (`step = 0.05`, 1,601 grid points):

$$z^*_{\text{EDOM}} = \frac{\int_{20}^{100} z \cdot \mu_{\text{agg,final}}(z)\,dz}{\int_{20}^{100} \mu_{\text{agg,final}}(z)\,dz} \in [26.67,\ 93.33]$$

| Output Term (`Kinerja_EDOM`) | Output Triangle `(a, b, c)` | Grade | Crisp Score Range | Decision Label (`rekomendasi_mutu`) |
| :--- | :---: | :---: | :---: | :--- |
| `Sangat_Kurang` | `(20, 20, 40)` | `E` | `< 37.62` *(min `26.67`)* | Perlu Pembinaan Khusus |
| `Kurang` | `(20, 40, 60)` | `D` | `37.62 – 49.99` | Perlu Evaluasi |
| `Cukup` | `(40, 60, 80)` | `C` | `50.00 – 69.99` | Memenuhi Standar |
| `Baik` | `(60, 80, 100)` | `B` | `70.00 – 82.37` | Berkinerja Baik |
| `Sangat_Baik` | `(80, 100, 100)` | `A` | `>= 82.38` *(maks `93.33`)* | Sangat Berprestasi |

---

## 4. Direct CLI Verification

```bash
# Run full self-test (validates 75 rules, monotonicity, zero dead-zone sweep, & non-linear MISO checks)
python Mutu/Python/fuzzy_mamdani_edom.py --self-test

# Inspect full JSON trace for a class
python Mutu/Python/fuzzy_mamdani_edom.py --ped 3.7220 --pro 3.9375 --kep 4.0835 --sos 3.7500 --scale 5 --trace
```
