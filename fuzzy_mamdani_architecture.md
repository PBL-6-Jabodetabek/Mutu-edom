# Mamdani Fuzzy Inference System in Mutu (EDOM)

This document explains **why** Mutu (Evaluasi Dosen Oleh Mahasiswa) evaluates lecturer performance with a **per-category Mamdani Fuzzy Inference System** instead of linear `likert * 20` scaling, **how** the mathematical fuzzification-to-defuzzification pipeline works, and **which files** handle the Python fuzzy engine, the .NET 8 ↔ Python bridge, data services, and interactive visualization UI.

---

## 1. Why Per-Category Mamdani Fuzzy Inference Instead of Linear Scaling?

In a conventional EDOM scoring system, a lecturer's score is typically calculated as a linear arithmetic scaling:

$$\text{Linear Score} = \frac{\text{Pedagogik} + \text{Profesional} + \text{Kepribadian} + \text{Sosial}}{4} \times 20$$

While simple, linear scaling has three shortcomings for academic quality assurance:

1. **Likert ratings are inherently subjective ("fuzzy")**
   - Student survey responses on a 1–5 Likert scale (`Sangat Kurang` to `Sangat Baik`) do not have sharp real-world boundaries. A category mean of `3.72` belongs partially to *Cukup* (`0.2780`) and partially to *Baik* (`0.7220`). Fuzzification models this smooth transition instead of forcing brittle cutoffs.
2. **Per-category Mamdani Centroid outputs (`26.67–93.33`) replace raw linear indices**
   - Each competency category (**Pedagogik**, **Profesional**, **Kepribadian**, **Sosial**) is fuzzified and defuzzified independently into its own final Fuzzy category score $z^*_k \in [26.67, 93.33]$ (`category_scores`). Both Admin recap pages and the Dosen portal display raw Likert averages (`1.00–5.00`) alongside these final Fuzzy category scores instead of linear `0–100` indices.
3. **Transparent, auditable 20-rule base (with 5 archived Layer 2 rules)**
   - Active evaluation uses **20 Mamdani rules** (`#1–#20`, 5 rules per category) embedded in `Mutu/Python/fuzzy_mamdani_edom.py`, while 5 majority combination rules (`#21–#25`) remain archived (`enabled = False`) for optional future activation. Every class evaluation can be inspected step-by-step in the **Grafik Fuzzy** window.

---

## 2. End-to-End Architecture & File Map

```mermaid
flowchart LR
    PG["PostgreSQL Tables\n(jawaban_evaluasi)\nUnrounded 4-Pillar Likert Means (1..5)"] --> SVC["Domain Services\nDosenPortalService.vb\nAdminDashboardService.vb\nAdminMasterService.vb"]
    SVC --> BRIDGE[".NET ↔ Python Bridge\nFuzzyMamdaniService.vb\n(Cache + JSON stdin/stdout, --scale 5)"]
    UI["Interactive Graph UI\nFuzzyVisualizationDialog.vb\n(--trace mode)"] --> BRIDGE
    BRIDGE --> PY["Python Fuzzy Engine\nMutu/Python/fuzzy_mamdani_edom.py\n(20 Active Rules + 5 Archived Layer 2 Rules)"]
    PY --> BRIDGE
    BRIDGE --> SVC
    BRIDGE --> UI
```

### Complete File Responsibilities

| Layer | File Path | Responsibility |
| :--- | :--- | :--- |
| **Fuzzification & Inference Engine (Python)** | `Mutu/Python/fuzzy_mamdani_edom.py` | Pure Python 3 standard-library engine (zero external dependencies). Implements Likert normalization, triangular fuzzification (`trimf`), 20 embedded active per-category Mamdani rules (`#1–#20`), 5 archived Layer 2 combination rules (`#21–#25`, `enabled = False`), `min`/`max` inference, Centroid trapezoidal integration (`step = 0.05`), `category_scores` + `crisp_score` JSON output, and CLI modes (`--batch`, `--trace`, `--self-test`). |
| **Fuzzy Rule Specification** | `fuzzy_edom_rules.md` | Specification of the **20 active per-category Mamdani rules** (`#1–#20`) and the **5 archived Layer 2 majority rules** (`#21–#25`). |
| **Input/Output Design Spec** | `design_input_output_pbl_fuzzy_edom.md` | Specification of the 27-item instrument (`9/8/6/4` items), `[1..5]` input triangles, `[20..100]` output triangles, and calibrated grade cut-offs. |
| **.NET ↔ Python Bridge** | `Mutu/Services/FuzzyMamdaniService.vb` | Connects the VB.NET WinForms application to `fuzzy_mamdani_edom.py` via `System.Diagnostics.Process`. Handles Python executable resolution, script path lookup, in-memory `ConcurrentDictionary` caching, batch JSON I/O (`--batch` parsing `category_scores` and `crisp_score`), trace JSON parsing (`--trace`), and process timeouts (`15,000 ms`). |
| **Build Packaging** | `Mutu/Mutu.vbproj` | Automatically copies `Mutu/Python/fuzzy_mamdani_edom.py` into `bin/.../Python/` on build (`CopyToOutputDirectory = PreserveNewest`) so runtime discovery works seamlessly. |
| **DTO Models** | `Mutu/Models/RekapEdomModels.vb` | Defines `FuzzyPillarInput`, `FuzzyEdomEvaluationResult` (including `CategoryScores`, `BaseScore`, `CategoryTerms`, `CombinationRulesFired`), `FuzzyMamdaniTraceResult`, `FuzzyFiredRule`, and `FuzzyCurvePoint`. |
| **Portal Dosen Service Caller** | `Mutu/Services/DosenPortalService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` / `EvaluateSingleAsync` with raw unrounded Likert means (`--scale 5`), mapping Fuzzy `CategoryScores` and raw `RataRataLikert` to dashboard cards, class tables, and detail views. |
| **Portal Admin Dashboard & Rekap Caller** | `Mutu/Services/AdminDashboardService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` / `EvaluateSingleAsync` with raw unrounded Likert means (`--scale 5`) for Beranda monitoring, 4-pillar summary cards (with `RataRataLikert` + Fuzzy score), Jurusan average EDOM score, and paged Rekapitulasi rows. |
| **Portal Admin Master Dosen Caller** | `Mutu/Services/AdminMasterService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` in `GetDosenPagedAsync` so each lecturer's EDOM score in Manajemen Data Dosen matches the Mamdani score. |
| **Predicate / Export Alignment** | `Mutu/Services/AdminExportHelper.vb` & `ExportReportService.vb` | Aligns calibrated half-open predicate thresholds (`>= 82.38` *Sangat Baik*, `>= 70.00` *Baik*, `>= 50.00` *Cukup*, `>= 37.62` *Kurang*, `< 37.62` *Sangat Kurang*) and exports raw Likert averages + final Fuzzy category/EDOM scores (no linear `Indeks`). |
| **Interactive Graph Inspector** | `Mutu/Forms/Common/FuzzyVisualizationDialog.vb` | Calls `FuzzyMamdaniService.EvaluateWithTraceAsync` to plot the 4 input fuzzification curves, active membership dots, combined illustrative output curve with Centroid line, and the active rules table from the 20 per-category rules. |

---

## 3. How the .NET App Connects to Python (`FuzzyMamdaniService.vb`)

`Mutu/Services/FuzzyMamdaniService.vb` acts as the single gateway between the .NET 8 Windows Forms app and the Python engine:

1. **Interpreter Discovery (`ResolvePythonExecutable`)**
   - Checks candidates in order and caches the first working Python 3 interpreter:
     1. Environment variable `MUTU_PYTHON_EXE` (optional override)
     2. `python`
     3. `py -3` (Windows Python Launcher)
     4. `python3`
2. **Script Resolution (`FindRequiredFilePath`)**
   - Locates `fuzzy_mamdani_edom.py` by probing `AppContext.BaseDirectory/Python/`, the current working directory, and parent workspace folders.
3. **Two Execution Modes**
   - **Batch Mode (`EvaluateBatchAsync` → `--batch`)**:
     - Deduplicates identical `(scale, ped, pro, kep, sos)` combinations and checks an in-memory `ConcurrentDictionary` (`ResultCache`) first.
     - Sends only cache misses as a JSON array over UTF-8 `StandardInput` in a **single** Python process invocation, avoiding per-row process startup overhead.
     - Parses `crisp_score`, `base_score`, `category_scores`, `predikat`, `huruf_mutu`, and `active_rules_count` for each item, caches every result, and maps scores back to each class/lecturer ID.
   - **Trace Mode (`EvaluateWithTraceAsync` → `--trace`)**:
     - Invoked by `FuzzyVisualizationDialog.vb` when the user clicks **Grafik Fuzzy**.
     - Passes `--ped`, `--pro`, `--kep`, `--sos`, `--scale`, and `--trace` as CLI arguments and parses the full JSON trace (input membership degrees, all fired rules with $\alpha$, per-category Centroid traces, aggregated output strengths, and plotted curve points).
4. **Safety & Error Handling**
   - Runs headless (`CreateNoWindow = True`, `UseShellExecute = False`), enforces a `15,000 ms` timeout (terminating the process tree if exceeded), and throws a descriptive exception if Python returns a non-zero exit code.

---

## 4. How the Per-Category Mamdani Pipeline Works (`fuzzy_mamdani_edom.py`)

### Stage 0: Raw Likert Means per Category
PostgreSQL computes exact unrounded `NUMERIC` averages (`ROUND(..., 8)`) per competency category from `jawaban_evaluasi` on the `1–5` Likert scale (`Pedagogik` 9 items, `Profesional` 8 items, `Kepribadian` 6 items, `Sosial` 4 items). Individual items are never fuzzified; only the 4 category means enter the engine (`--scale 5`). If a fallback `0–100` score is passed (`--scale 100`), `normalize_input_to_likert` divides by `20.0` and clamps to `[1.0, 5.0]`.

### Stage 1: Fuzzification (`fuzzify_input` & `trimf`)
Each category Likert mean $x_k \in [1, 5]$ is evaluated against **5 overlapping triangular membership functions** (`INPUT_MF_PARAMS`):

| Term | Parameters `(a, b, c)` | Shape | Peak ($\mu = 1.0$) |
| :--- | :---: | :--- | :---: |
| `Sangat_Kurang` | `(1.0, 1.0, 2.0)` | Right-sloped half-triangle | `1.0` |
| `Kurang` | `(1.0, 2.0, 3.0)` | Triangle | `2.0` |
| `Cukup` | `(2.0, 3.0, 4.0)` | Triangle | `3.0` |
| `Baik` | `(3.0, 4.0, 5.0)` | Triangle | `4.0` |
| `Sangat_Baik` | `(4.0, 5.0, 5.0)` | Left-sloped half-triangle | `5.0` |

For an interior triangle `(a, b, c)`:

$$\mu(x) = \begin{cases} 0 & x \le a \text{ or } x \ge c \\ \dfrac{x - a}{b - a} & a < x \le b \quad (\text{rising slope}) \\ \dfrac{c - x}{c - b} & b < x < c \quad (\text{falling slope}) \end{cases}$$

Because adjacent triangles overlap by 1 Likert unit, any non-integer input activates **at most 2 linguistic terms** per category, and their membership degrees sum to `1.0`.

### Stage 2: Per-Category Rule Firing (`MIN`) & Aggregation (`MAX`)
- The engine evaluates **20 active Mamdani rules** (`RULES`, 5 rules per category: `#1–#5` Pedagogik, `#6–#10` Profesional, `#11–#15` Kepribadian, `#16–#20` Sosial):
  `IF Input_Category IS Term THEN Output_Category IS Term`.
- Each category fires at most 2 rules (up to 8 rules total across all 4 categories).
- **Implication (clipping)**: For each fired rule in category $k$, its matching output membership curve is clipped at $\alpha = \mu_{\text{in}}(x_k)$.
- **Aggregation (`max`)**: Within each category $k$, the clipped output curves are combined via pointwise maximum to form $\mu_{\text{agg},k}(z)$ over $z \in [20.0, 100.0]$.

### Stage 3: Per-Category Centroid Defuzzification (`[20, 100]` → `z*_k`)
Each category uses **5 triangular output membership functions** (`OUTPUT_MF_PARAMS`) on $z \in [20.0, 100.0]$:

| Output Term | Parameters `(a, b, c)` | Grade | Calibrated Crisp Score Range (`GRADE_CUTOFFS`) |
| :--- | :---: | :---: | :--- |
| `Sangat_Kurang` | `(20, 20, 40)` | `E` | `< 37.62` |
| `Kurang` | `(20, 40, 60)` | `D` | `37.62 – 49.99` |
| `Cukup` | `(40, 60, 80)` | `C` | `50.00 – 69.99` |
| `Baik` | `(60, 80, 100)` | `B` | `70.00 – 82.37` |
| `Sangat_Baik` | `(80, 100, 100)` | `A` | `>= 82.38` |

For every grid point $z \in [20.0, 100.0]$ at integration step $\Delta z = 0.05$ (`1,601` points), the engine computes each category's **Centroid** (Center of Area) via trapezoidal numerical integration and rounds half-up to 2 decimal places:

$$z^*_k = \frac{\int_{20}^{100} z \cdot \mu_{\text{agg},k}(z)\,dz}{\int_{20}^{100} \mu_{\text{agg},k}(z)\,dz}$$

- **Why category scores span `26.67–93.33`:** At `Likert = 5.00`, only the half-triangle `Sangat_Baik [80, 100, 100]` fires ($\alpha = 1.0$), whose centroid is $(80 + 100 + 100)/3 = 93.33$. Symmetrically, at `Likert = 1.00`, `Sangat_Kurang [20, 20, 40]` gives $(20 + 20 + 40)/3 = 26.67$.
- **Why grade cut-offs sit at `37.62 / 50.00 / 70.00 / 82.38`:** Those are the exact Centroid scores produced when a category's Likert mean sits at the input crossover points (`1.5, 2.5, 3.5, 4.5`) where neighboring input sets meet at $\mu = 0.5$.

### Stage 4: Final EDOM Score (`z_EDOM`)
There is **no second fuzzification step**. The final EDOM score is the equal-weight average of the 4 unrounded category centroids, rounded half-up to 2 decimal places:

$$z_{\text{EDOM}} = \frac{z^*_{\text{Pedagogik}} + z^*_{\text{Profesional}} + z^*_{\text{Kepribadian}} + z^*_{\text{Sosial}}}{4}$$

*(Note: 5 additional Layer 2 majority rules `#21–#25` exist in `COMBINATION_RULES` as post-processing floor/cap bounds, but are currently archived with `enabled = False`, so `crisp_score == base_score`.)*

---

## 5. Worked Example (Verified Trace Output)

Given raw class category Likert means (`1–5` scale):
- **Pedagogik**: `3.7220`
- **Profesional**: `3.9375`
- **Kepribadian**: `4.0835`
- **Sosial**: `3.7500`

### 1. Fuzzification & Active Rules (8 of 20 Rules Fired)
| Category | Likert $x_k$ | Active Terms & $\mu(x_k)$ | Fired Rules |
| :--- | :---: | :--- | :--- |
| Pedagogik | `3.7220` | `Cukup = 0.2780`, `Baik = 0.7220` | `#3` (`Cukup`), `#4` (`Baik`) |
| Profesional | `3.9375` | `Cukup = 0.0625`, `Baik = 0.9375` | `#8` (`Cukup`), `#9` (`Baik`) |
| Kepribadian | `4.0835` | `Baik = 0.9165`, `Sangat_Baik = 0.0835` | `#14` (`Baik`), `#15` (`Sangat_Baik`) |
| Sosial | `3.7500` | `Cukup = 0.2500`, `Baik = 0.7500` | `#18` (`Cukup`), `#19` (`Baik`) |

### 2. Per-Category Centroid Defuzzification (`category_scores`)
| Category | Numerator $\int z \cdot \mu\,dz$ | Denominator $\int \mu\,dz$ | Category Centroid $z^*_k$ | Predicate (Grade) |
| :--- | :---: | :---: | :---: | :--- |
| Pedagogik | `1769.8010` | `24.0143` | **`73.70`** | `Baik` (`B`) |
| Profesional | `1657.0313` | `21.1719` | **`78.27`** | `Baik` (`B`) |
| Kepribadian | `1595.7769` | `19.9303` | **`80.07`** | `Baik` (`B`) |
| Sosial | `1762.5000` | `23.7500` | **`74.21`** | `Baik` (`B`) |

### 3. Final EDOM Score
$$z_{\text{EDOM}} = \frac{73.70 + 78.27 + 80.07 + 74.21}{4} \approx \mathbf{76.56} \quad (\text{Predikat: } \mathbf{Baik},\ \text{Huruf Mutu: } \mathbf{B})$$

*(Computed from unrounded category centroids before final half-up rounding to 2 decimals; `combination_rules_fired = []`.)*

---

## 6. Direct CLI Verification & Debugging

You can run or test the Python engine directly from the repository root:

```bash
# Built-in self-test (validates 20 active Layer 1 rules, 5 archived Layer 2 regression tests, & boundary cases)
python Mutu/Python/fuzzy_mamdani_edom.py --self-test

# Single evaluation with full JSON trace (Likert 1-5 scale)
python Mutu/Python/fuzzy_mamdani_edom.py --ped 3.7220 --pro 3.9375 --kep 4.0835 --sos 3.7500 --scale 5 --trace

# Single evaluation with 0-100 scale normalization
python Mutu/Python/fuzzy_mamdani_edom.py --ped 74.44 --pro 78.75 --kep 81.67 --sos 75.00 --scale 100
```
