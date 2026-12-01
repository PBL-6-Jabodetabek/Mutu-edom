# Mamdani Fuzzy Inference System in Mutu (EDOM)

This document explains **why** Mutu (Evaluasi Dosen Oleh Mahasiswa) evaluates lecturer performance with a **Mamdani Fuzzy Inference System** instead of conventional flat averaging, **how** the mathematical fuzzification-to-defuzzification pipeline works, and **which files** handle the Python fuzzy engine, the .NET 8 ↔ Python bridge, data services, and interactive visualization UI.

---

## 1. Why Mamdani Fuzzy Inference Instead of Conventional Averaging?

In a conventional EDOM scoring system, a lecturer's final score is typically calculated as a flat arithmetic mean:

$$\text{Conventional Score} = \frac{\text{Pedagogik} + \text{Profesional} + \text{Kepribadian} + \text{Sosial}}{4} \times 20$$

While simple, flat averaging has three practical shortcomings for academic quality assurance (UPM):

1. **Likert ratings are inherently subjective ("fuzzy")**
   - Student survey responses on a 1–5 Likert scale (`Sangat Kurang` to `Sangat Baik`) do not have sharp real-world boundaries. A pillar average of `3.72` is neither purely *Cukup* nor purely *Baik*; it belongs partially to both. Fuzzification models this smooth transition instead of forcing brittle cutoffs.
2. **Flat averages allow high scores to mask critical weaknesses (compensation bias)**
   - Under a simple average, a lecturer scoring `5.0` in *Sosial* and *Kepribadian* but `1.5` in *Pedagogik* can still average into a "Baik" score even though core teaching quality is poor.
   - Under Mutu's 625-rule Mamdani rule base (`fuzzy_edom_rules.md`), severe deficiencies in core teaching pillars prevent the overall output from being inflated by secondary pillars (for example, Rule `#25`: `Pedagogik = Sangat_Kurang`, `Profesional = Sangat_Kurang`, `Kepribadian = Sangat_Baik`, `Sosial = Sangat_Baik` outputs **`Cukup`**, not *Baik*).
3. **Transparent, auditable QA rules**
   - Every final score is traceable to explicit linguistic `IF ... AND ... THEN ...` rules and can be inspected visually through the app's **Grafik Fuzzy** window.

---

## 2. End-to-End Architecture & File Map

```mermaid
flowchart LR
    PG["PostgreSQL Views\n(vw_rekap_kompetensi_kelas)\n4 Pillar NUMERIC(4,2) Scores"] --> SVC["Domain Services\nDosenPortalService.vb\nAdminDashboardService.vb\nAdminMasterService.vb"]
    SVC --> BRIDGE[".NET ↔ Python Bridge\nFuzzyMamdaniService.vb\n(Cache + JSON stdin/stdout)"]
    UI["Interactive Graph UI\nFuzzyVisualizationDialog.vb\n(--trace mode)"] --> BRIDGE
    BRIDGE --> PY["Python Fuzzy Engine\nMutu/Python/fuzzy_mamdani_edom.py\n(Fuzzification, MIN/MAX, Centroid)"]
    RULES["625-Rule Base\nfuzzy_edom_rules.md"] --> PY
    PY --> BRIDGE
    BRIDGE --> SVC
    BRIDGE --> UI
```

### Complete File Responsibilities

| Layer | File Path | Responsibility |
| :--- | :--- | :--- |
| **Fuzzification & Inference Engine (Python)** | `Mutu/Python/fuzzy_mamdani_edom.py` | Pure Python 3 standard-library engine (zero external dependencies). Implements Likert normalization, triangular fuzzification (`trimf`), 625-rule loading, Mamdani `MIN` implication, `MAX` aggregation, Centroid trapezoidal defuzzification, and CLI modes (`--batch`, `--trace`, `--self-test`). |
| **Fuzzy Rule Base** | `fuzzy_edom_rules.md` | Complete **625-rule** ($5^4$) Mamdani decision table mapping every combination of `(Pedagogik, Profesional, Kepribadian, Sosial)` to an `EDOM` output category. |
| **Specification Reference** | `design_input_output_pbl_fuzzy_edom.md` | Original PBL design specification defining the 4 Likert `[1..5]` input variables and `[20..100]` output variable. |
| **.NET ↔ Python Bridge** | `Mutu/Services/FuzzyMamdaniService.vb` | Connects the VB.NET WinForms application to `fuzzy_mamdani_edom.py` via `System.Diagnostics.Process`. Handles Python executable resolution, script/rules path lookup, in-memory `ConcurrentDictionary` caching, batch JSON I/O (`--batch`), trace JSON parsing (`--trace`), and process timeouts (`15,000 ms`). |
| **Build Packaging** | `Mutu/Mutu.vbproj` | Automatically copies `Mutu/Python/fuzzy_mamdani_edom.py` and `fuzzy_edom_rules.md` into `bin/.../Python/` on build (`CopyToOutputDirectory = PreserveNewest`) so runtime discovery works seamlessly. |
| **DTO Models** | `Mutu/Models/RekapEdomModels.vb` | Defines `FuzzyPillarInput`, `FuzzyEdomEvaluationResult`, `FuzzyMamdaniTraceResult`, `FuzzyFiredRule`, and `FuzzyCurvePoint`. |
| **Portal Dosen Service Caller** | `Mutu/Services/DosenPortalService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` (dashboard classes + aggregate lecturer index) and `EvaluateSingleAsync` (27-indicator class detail view). |
| **Portal Admin Dashboard & Rekap Caller** | `Mutu/Services/AdminDashboardService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` for Beranda monitoring rows, Jurusan average EDOM index, Rekapitulasi KPIs, and paged Rekapitulasi rows. |
| **Portal Admin Master Dosen Caller** | `Mutu/Services/AdminMasterService.vb` | Calls `FuzzyMamdaniService.EvaluateBatchAsync` in `GetDosenPagedAsync` so each lecturer's EDOM score in Manajemen Data Dosen matches the Mamdani score. |
| **Predicate / Export Alignment** | `Mutu/Services/AdminExportHelper.vb` | Aligns predicate thresholds (`>= 90` *Sangat Baik*, `>= 70` *Baik*, `>= 50` *Cukup*, `>= 30` *Kurang*, `< 30` *Sangat Kurang*) with the Mamdani output crossover boundaries. |
| **Interactive Graph Inspector** | `Mutu/Forms/Common/FuzzyVisualizationDialog.vb` | Calls `FuzzyMamdaniService.EvaluateWithTraceAsync` to plot the 4 input fuzzification curves, active membership dots, aggregated output area, Centroid vertical line, and fired rules table (read-only for Dosen; live what-if simulation for Admin). |

---

## 3. How the .NET App Connects to Python (`FuzzyMamdaniService.vb`)

`Mutu/Services/FuzzyMamdaniService.vb` acts as the single gateway between the .NET 8 Windows Forms app and the Python engine:

1. **Interpreter Discovery (`ResolvePythonExecutable`)**
   - Checks candidates in order and caches the first working Python 3 interpreter:
     1. Environment variable `MUTU_PYTHON_EXE` (optional override)
     2. `python`
     3. `py -3` (Windows Python Launcher)
     4. `python3`
2. **Script & Rule File Resolution (`FindRequiredFilePath`)**
   - Locates `fuzzy_mamdani_edom.py` and `fuzzy_edom_rules.md` by probing `AppContext.BaseDirectory/Python/`, the current working directory, and parent workspace folders.
3. **Two Execution Modes**
   - **Batch Mode (`EvaluateBatchAsync` → `--batch`)**:
     - Deduplicates identical `(scale, ped, pro, kep, sos)` combinations and checks an in-memory `ConcurrentDictionary` (`ResultCache`) first.
     - Sends only cache misses as a JSON array over UTF-8 `StandardInput` in a **single** Python process invocation, avoiding per-row process startup overhead.
     - Parses the JSON array returned on `StandardOutput`, caches every result, and maps scores back to each class/lecturer ID.
   - **Trace Mode (`EvaluateWithTraceAsync` → `--trace`)**:
     - Invoked by `FuzzyVisualizationDialog.vb` when the user clicks **Grafik Fuzzy**.
     - Passes `--ped`, `--pro`, `--kep`, `--sos`, `--scale`, and `--trace` as CLI arguments and parses the full JSON trace (input membership degrees, all fired rules with $\alpha$, aggregated output strengths, centroid numerator/denominator, and plotted curve points).
4. **Safety & Error Handling**
   - Runs headless (`CreateNoWindow = True`, `UseShellExecute = False`), enforces a `15,000 ms` timeout (terminating the process tree if exceeded), and throws a descriptive exception if Python returns a non-zero exit code.

---

## 4. How the Mamdani Fuzzification Pipeline Works (`fuzzy_mamdani_edom.py`)

### Stage 0: Input Normalization
PostgreSQL computes exact `NUMERIC(4,2)` averages per competency pillar on either the `0–100` index scale or `1–5` Likert scale. In `normalize_input_to_likert`:
- If `scale == 100`, the value is divided by `20.0`.
- The result is clamped to `[1.0, 5.0]`.

### Stage 1: Fuzzification (`fuzzify_input` & `trimf`)
Each normalized pillar score $x \in [1, 5]$ is evaluated against **5 overlapping triangular membership functions** (`INPUT_MF_PARAMS`):

| Term | Parameters `(a, b, c)` | Shape | Peak ($\mu = 1.0$) |
| :--- | :---: | :--- | :---: |
| `Sangat_Kurang` | `(1.0, 1.0, 2.0)` | Right-sloped shoulder | `1.0` |
| `Kurang` | `(1.0, 2.0, 3.0)` | Triangle | `2.0` |
| `Cukup` | `(2.0, 3.0, 4.0)` | Triangle | `3.0` |
| `Baik` | `(3.0, 4.0, 5.0)` | Triangle | `4.0` |
| `Sangat_Baik` | `(4.0, 5.0, 5.0)` | Left-sloped shoulder | `5.0` |

For an interior triangle `(a, b, c)`:

$$\mu(x) = \begin{cases} 0 & x \le a \text{ or } x \ge c \\ \dfrac{x - a}{b - a} & a < x \le b \quad (\text{rising slope}) \\ \dfrac{c - x}{c - b} & b < x < c \quad (\text{falling slope}) \end{cases}$$

Because adjacent triangles overlap by 1 Likert unit, any non-integer input activates **at most 2 linguistic terms**, and their membership degrees sum to `1.0`.

### Stage 2: Rule Firing (`MIN`) & Aggregation (`MAX`)
- `load_rules()` parses and validates all **625 rules** from `fuzzy_edom_rules.md` (verifying zero duplicates and exact count $5^4 = 625$).
- Only combinations of active terms ($\mu > 0$) are evaluated—at most $2^4 = 16$ rules per evaluation.
- **Implication (AND = `min`)**: For each fired rule $k$,
  $$\alpha_k = \min\left(\mu_{\text{Ped}}, \mu_{\text{Pro}}, \mu_{\text{Kep}}, \mu_{\text{Sos}}\right)$$
- **Aggregation (OR = `max`)**: For each output category $t \in \{\text{Sangat\_Kurang}, \dots, \text{Sangat\_Baik}\}$,
  $$\alpha_t = \max_{\text{rule } k \to t} \alpha_k$$

### Stage 3: Defuzzification (Centroid / Center of Area)
The output domain is the EDOM scale $z \in [20.0, 100.0]$ with **5 triangular output membership functions** (`OUTPUT_MF_PARAMS`):

| Output Term | Parameters `(a, b, c)` | Grade | Dominant Score Range (Crossovers) |
| :--- | :---: | :---: | :--- |
| `Sangat_Kurang` | `(20, 20, 40)` | `E` | `< 30.00` |
| `Kurang` | `(20, 40, 60)` | `D` | `30.00 – 49.99` |
| `Cukup` | `(40, 60, 80)` | `C` | `50.00 – 69.99` |
| `Baik` | `(60, 80, 100)` | `B` | `70.00 – 89.99` |
| `Sangat_Baik` | `(80, 100, 100)` | `A` | `>= 90.00` |

For every grid point $z \in [20.0, 100.0]$ at integration step $\Delta z = 0.05$ (`1,601` points), the engine forms the clipped aggregate envelope:

$$\mu_{\text{agg}}(z) = \max_{t} \min\left(\alpha_t,\ \mu_t(z)\right)$$

Then it computes the **Centroid** (center of mass) using trapezoidal numerical integration and rounds half-up to 2 decimal places:

$$z^* = \frac{\int_{20}^{100} z \cdot \mu_{\text{agg}}(z)\,dz}{\int_{20}^{100} \mu_{\text{agg}}(z)\,dz}$$

---

## 5. Worked Example (Verified Trace Output)

Given real class pillar scores (0–100 index):
- **Pedagogik**: `74.44` → Likert `3.7220`
- **Profesional**: `78.75` → Likert `3.9375`
- **Kepribadian**: `81.67` → Likert `4.0835`
- **Sosial**: `75.00` → Likert `3.7500`

### 1. Fuzzification Results
| Pillar | Likert $x$ | Active Terms & Membership $\mu(x)$ |
| :--- | :---: | :--- |
| Pedagogik | `3.7220` | `Cukup = 0.2780`, `Baik = 0.7220` |
| Profesional | `3.9375` | `Cukup = 0.0625`, `Baik = 0.9375` |
| Kepribadian | `4.0835` | `Baik = 0.9165`, `Sangat_Baik = 0.0835` |
| Sosial | `3.7500` | `Cukup = 0.2500`, `Baik = 0.7500` |

### 2. Active Rules & Aggregation
All $2^4 = 16$ active rules fire. The strongest rules determining the aggregate envelope are:
- **Rule `#469`**: `Ped=Baik (0.722) ∧ Pro=Baik (0.9375) ∧ Kep=Baik (0.9165) ∧ Sos=Baik (0.75)` → **`Baik`** with $\alpha = 0.7220$.
- **Rule `#318`**: `Ped=Cukup (0.278) ∧ Pro=Cukup (0.0625) ∧ Kep=Baik (0.9165) ∧ Sos=Cukup (0.25)` → **`Cukup`** with $\alpha = 0.0625$.
- *(The other 14 fired rules all map to `Baik` with $\alpha \le 0.2780$.)*

Aggregated output strengths (`MAX`):
- `Cukup` = **`0.0625`**
- `Baik` = **`0.7220`**
- `Sangat_Kurang`, `Kurang`, `Sangat_Baik` = `0.0`

### 3. Centroid Defuzzification
- Numerator $\int z \cdot \mu_{\text{agg}}(z)\,dz = 1539.6252$
- Denominator $\int \mu_{\text{agg}}(z)\,dz = 19.7043$
- Final crisp score:

$$z^* = \frac{1539.6252}{19.7043} = \mathbf{78.14} \quad (\text{Predikat: } \mathbf{Baik},\ \text{Huruf Mutu: } \mathbf{B})$$

Because the `Baik` trapezoid alone is symmetric around `80.00`, the small `Cukup` lobe (`0.0625` over `[40, 61]`) pulls the center of mass slightly left to **`78.14`**.

---

## 6. Direct CLI Verification & Debugging

You can run or test the Python engine directly from the repository root:

```bash
# Built-in self-test (validates 625 rules + boundary cases)
python Mutu/Python/fuzzy_mamdani_edom.py --self-test

# Single evaluation with full JSON trace (0-100 index scale)
python Mutu/Python/fuzzy_mamdani_edom.py --ped 74.44 --pro 78.75 --kep 81.67 --sos 75.00 --scale 100 --trace

# Single evaluation on Likert 1-5 scale
python Mutu/Python/fuzzy_mamdani_edom.py --ped 3.72 --pro 3.94 --kep 4.08 --sos 3.75 --scale 5
```
