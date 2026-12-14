# Mutu - Evaluasi Dosen Oleh Mahasiswa (EDOM)

**Mutu** is a Windows desktop application built with **.NET 8 Windows Forms (VB.NET)**, **PostgreSQL**, and a **Python 3 Mamdani Fuzzy Inference Engine** for managing university lecturer evaluations (*Evaluasi Dosen Oleh Mahasiswa / EDOM*) and department administrator.

Instead of relying on flat arithmetic averages that can mask critical teaching weaknesses, Mutu evaluates 27 Likert-scale indicators grouped into 4 competency pillars (**Pedagogik**, **Profesional**, **Kepribadian**, **Sosial**) using a **75-rule Hierarchical Mamdani Fuzzy Inference System (25 + 25 + 25, 4 inputs → 1 single output)** while enforcing **100% student anonymity by database design**.

---

## Key Features

### 1. Portal Mahasiswa
- **Evaluation Dashboard**: View active academic period, submission deadline, overall completion progress, and filterable course list (`Semua`, `Belum Diisi`, `Selesai`).
- **27-Item Evaluation Form**: Clean Indigo-header Likert (`1–5`) questionnaire grouped across 4 competency pillars with keyboard support (`1–5`, arrow keys), numbered scale chips, local draft saving, and completeness validation.
- **Strict Anonymity by Design**: Student completion status (`mahasiswa_evaluasi_status`) and anonymous survey answers (`jawaban_evaluasi`) are stored in decoupled tables inside a single atomic PostgreSQL transaction; no student identity (NIM/ID) is ever linked to submitted answers.

### 2. Portal Dosen
- **Teaching Performance Dashboard**: Final Mamdani EDOM score (`20–100`), student participation rate, highest-performing pillar, 4-pillar competency cards (Likert + final Fuzzy category score), searchable course summary table, and CSV/XLS export.
- **27-Indicator Breakdown**: Drill down in-window to inspect response distributions (`1–5`), item Likert averages (`1.00–5.00`), and grouped pillar banners with final category scores, plus **Print / PDF preview** and a read-only **Grafik Fuzzy** comparison window.

### 3. Portal Admin
- **Beranda Administrator**: Jurusan KPIs, 4-pillar competency aggregation, active period monitor, and real-time class monitoring table.
- **Master Data Management**: Full CRUD management for **Dosen**, **Mahasiswa**, **Mata Kuliah**, and **Kelas Perkuliahan** with live search, filtering, 10-row pagination (shown automatically when records exceed 10), and XLS/CSV export.
- **Rekapitulasi EDOM & Fuzzy Simulator**: Cross-semester 75-rule Hierarchical Mamdani evaluation recap showing raw Likert pillar indices and single final Fuzzy `Kinerja_EDOM` score, 27-indicator class drill-down, and an interactive **Visualisasi Fuzzy Mamdani** window where admins can adjust the 4 pillar inputs live to inspect fuzzification curves, fired rules across Stage 1A/1B/2, and single Centroid defuzzification.

---

## Tech Stack

| Layer | Technology |
| :--- | :--- |
| Desktop UI | .NET 8 Windows Forms (`VB.NET`, `net8.0-windows`) |
| Relational Database | Self-hosted PostgreSQL 14+ (`Npgsql 8.x`) |
| Fuzzy Inference Engine | Python 3 (standard library only; zero external `pip` packages) |
| Password Security | `PBKDF2-HMAC-SHA256` (100,000 iterations) |

---

## Project Structure

```text
Mutu-edom/
├── Mutu.sln                              # .NET solution file
├── README.md                             # Project overview & run guide
├── fuzzy_mamdani_architecture.md         # Detailed Mamdani fuzzification & Python bridge guide
├── fuzzy_edom_rules.md                   # 75-rule Hierarchical Mamdani specification (3 x 5x5 matrices)
├── design_input_output_pbl_fuzzy_edom.md # Input/output fuzzy design specification
├── database/
│   ├── migrations/
│   │   ├── 001_initial_schema.sql        # Core tables, views, constraints, and indexes
│   │   └── 002_add_kelas_induk.sql       # Home-class (kelas_induk) schema update
│   ├── seeders/
│   │   ├── 001_seed_instrumen_edom.sql   # Prodi, active semester, 27 EDOM questions, initial admin
│   │   └── 002..008_*.sql                # Sample courses, classes, lecturers, students, users
│   └── truncate_all.sql                  # Utility script to reset seeded data
└── Mutu/
    ├── Mutu.vbproj                       # .NET 8 WinForms project (auto-copies Python engine & rules)
    ├── appsettings.example.json          # Sample PostgreSQL connection configuration
    ├── Controls/                         # Reusable custom WinForms controls
    ├── Data/                             # DbConnectionHelper (Npgsql connection config & tester)
    ├── Forms/                            # Login, Mahasiswa, Dosen, Admin, and Fuzzy Visualization UI
    ├── Models/                           # Domain & DTO models
    ├── Python/
    │   └── fuzzy_mamdani_edom.py         # Dependency-free Python 3 Mamdani inference engine
    ├── Security/                         # PasswordHasher & SessionContext
    └── Services/                         # Portal/Admin services & FuzzyMamdaniService (.NET ↔ Python bridge)
```

---

## Prerequisites

Make sure the following are installed on your machine:

1. **Windows 10 or Windows 11** (required for `net8.0-windows` WinForms).
2. **.NET 8 SDK** - verify with `dotnet --version`.
3. **Python 3.9+** available in `PATH` (`python` or `py -3`) - verify with `python --version`. No third-party Python packages are required.
4. **PostgreSQL 14+** (local or remote Linux VPS) and `psql` CLI for running SQL migrations/seeders.

---

## How to Run the Project

### Step 1: Clone the Repository

```bash
git clone <repository-url>
cd Mutu-edom
```

### Step 2: Configure the PostgreSQL Connection

Choose **one** of the following credential options (never commit real passwords to Git):

**Option A - Local `appsettings.json` (recommended for local development):**
1. Copy `Mutu/appsettings.example.json` to `Mutu/appsettings.json` (already listed in `.gitignore`):
   ```powershell
   Copy-Item Mutu\appsettings.example.json Mutu\appsettings.json
   ```
2. Edit `Mutu/appsettings.json` and fill in your PostgreSQL host, database name, username, and password:
   ```json
   {
     "ConnectionStrings": {
       "MutuDb": "Host=localhost;Port=5432;Database=mutu_edom;Username=postgres;Password=YOUR_PASSWORD;SSL Mode=Prefer;Trust Server Certificate=true;Pooling=true;MinPoolSize=2;MaxPoolSize=30;ConnectionLifetime=300;Timeout=15;CommandTimeout=30;"
     }
   }
   ```

**Option B - Environment Variable (takes precedence over `appsettings.json`):**
```powershell
$env:MUTU_DB_CONN = "Host=localhost;Port=5432;Database=mutu_edom;Username=postgres;Password=YOUR_PASSWORD;SSL Mode=Prefer;Trust Server Certificate=true;Pooling=true;"
```

> **Optional (`MUTU_PYTHON_EXE`)**: If Python 3 is installed outside your system `PATH`, point Mutu to it via:
> ```powershell
> $env:MUTU_PYTHON_EXE = "C:\Path\To\python.exe"
> ```

### Step 3: Create the Database & Run Migrations / Seeders

1. Create an empty PostgreSQL database (for example, `mutu_edom`):
   ```bash
   createdb -h localhost -U postgres mutu_edom
   ```
2. Run the schema migrations in order:
   ```bash
   psql -h localhost -U postgres -d mutu_edom -f database/migrations/001_initial_schema.sql
   psql -h localhost -U postgres -d mutu_edom -f database/migrations/002_add_kelas_induk.sql
   ```
3. Run the required base seeder (sets up program studi, active semester, the 27 EDOM questions, and the initial admin account):
   ```bash
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/001_seed_instrumen_edom.sql
   ```
4. *(Optional)* Load sample academic data (courses, classes, lecturers, students, login accounts, and class rosters) in order:
   ```bash
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/002_seed_mata_kuliah.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/003_seed_kelas_induk.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/004_seed_kelas_kuliah.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/005_seed_dosen.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/006_seed_mahasiswa.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/007_seed_users.sql
   psql -h localhost -U postgres -d mutu_edom -f database/seeders/008_seed_peserta_kelas.sql
   ```

### Step 4: Verify the Python Fuzzy Engine

Run the built-in self-test to confirm Python 3 can verify all 75 Hierarchical Mamdani rules (`25 + 25 + 25`), monotonicity, sensitivity sweep, and single Centroid scores:

```bash
python Mutu/Python/fuzzy_mamdani_edom.py --self-test
```

### Step 5: Build and Run the Application

```bash
dotnet restore Mutu.sln
dotnet build Mutu.sln
dotnet run --project Mutu/Mutu.vbproj
```

*(Alternatively, open `Mutu.sln` in Visual Studio 2022 and press **F5**.)*

---

## Seeded Accounts (Development)

If you ran the seeders in Step 3:

| Role | Username | Default Seeded Password | Source |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin@jabodetabek.ac.id` | *(see `001_seed_instrumen_edom.sql` / reset via DB if customized)* | `001_seed_instrumen_edom.sql` |
| **Dosen** | Any seeded lecturer `NIP` | `Dosen#123` | `007_seed_users.sql` |
| **Mahasiswa** | Any seeded student `NIM` | `Mahasiswa#123` | `007_seed_users.sql` |

---

## Further Documentation

- **[Mamdani Fuzzification & Python Bridge Architecture](fuzzy_mamdani_architecture.md)** - Detailed explanation of why Mamdani fuzzy inference is used instead of flat scoring, mathematical equations, worked trace example, and exact file mapping (`fuzzy_mamdani_edom.py` ↔ `FuzzyMamdaniService.vb`).
- **[Fuzzy EDOM Rules (75-Rule Hierarchical Mamdani)](fuzzy_edom_rules.md)** - Complete 3-matrix (`25 + 25 + 25`) Hierarchical Mamdani rule base (`#1–#75`), non-linear verification scenarios, and sensitivity analysis.
- **[Fuzzy Input/Output Design Spec](design_input_output_pbl_fuzzy_edom.md)** - Membership function and domain design reference.

---

## Troubleshooting

- **`Connection string tidak ditemukan`**: Ensure `Mutu/appsettings.json` exists (copied from `appsettings.example.json`) or `MUTU_DB_CONN` is set in your terminal session.
- **`Interpreter Python 3 tidak ditemukan`**: Ensure `python --version` works in your shell, or set the `MUTU_PYTHON_EXE` environment variable to your `python.exe` path.
- **`MSB3021 / MSB3027` file locked during `dotnet build`**: Close any currently running `Mutu.exe` window before rebuilding.
