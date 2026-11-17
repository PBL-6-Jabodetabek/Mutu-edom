-- =============================================================================
-- Mutu (EDOM) - Initial PostgreSQL Schema Migration
-- Stack: Self-Hosted PostgreSQL 14+ (VPS) + .NET 8 (Npgsql)
-- Architectural Rules:
--   1. Strict student anonymity via decoupled tables:
--      - mahasiswa_evaluasi_status (tracks completion only)
--      - jawaban_evaluasi (stores anonymous Likert scores, NO student FK/NIM)
--   2. Exact numeric types: SMALLINT for Likert (1-5), NUMERIC for averages.
--   3. All timestamps stored in UTC using TIMESTAMPTZ.
-- =============================================================================

BEGIN;

-- 1. Master Program Studi
CREATE TABLE IF NOT EXISTS program_studi (
    id_prodi SERIAL PRIMARY KEY,
    kode_prodi VARCHAR(16) NOT NULL UNIQUE,
    nama_prodi VARCHAR(120) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Master Semester / Periode Evaluasi EDOM
CREATE TABLE IF NOT EXISTS semester (
    id_semester SERIAL PRIMARY KEY,
    nama_semester VARCHAR(60) NOT NULL UNIQUE,
    tanggal_mulai DATE NOT NULL,
    tanggal_selesai DATE NOT NULL,
    is_aktif BOOLEAN NOT NULL DEFAULT FALSE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT chk_semester_dates CHECK (tanggal_selesai >= tanggal_mulai)
);

-- 3. Akun Pengguna (Autentikasi Terpusat)
CREATE TABLE IF NOT EXISTS users (
    id_user SERIAL PRIMARY KEY,
    username VARCHAR(60) NOT NULL UNIQUE, -- NIM untuk mahasiswa, NIP untuk dosen, email/username untuk admin
    password_hash TEXT NOT NULL,
    role VARCHAR(20) NOT NULL CHECK (role IN ('mahasiswa', 'dosen', 'admin')),
    is_active BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 4. Master Dosen
CREATE TABLE IF NOT EXISTS dosen (
    id_dosen SERIAL PRIMARY KEY,
    id_user INT UNIQUE REFERENCES users(id_user) ON DELETE SET NULL,
    nip VARCHAR(30) NOT NULL UNIQUE,
    nidn VARCHAR(20),
    nama_lengkap VARCHAR(150) NOT NULL,
    id_prodi INT REFERENCES program_studi(id_prodi) ON DELETE SET NULL,
    ikatan_kerja VARCHAR(40) NOT NULL DEFAULT 'Dosen Tetap (PNS)',
    jabatan_fungsional VARCHAR(50),
    status_keaktifan VARCHAR(30) NOT NULL DEFAULT 'Aktif'
        CHECK (status_keaktifan IN ('Aktif', 'Tugas Belajar', 'Nonaktif')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 5. Master Mahasiswa
CREATE TABLE IF NOT EXISTS mahasiswa (
    id_mahasiswa SERIAL PRIMARY KEY,
    id_user INT UNIQUE REFERENCES users(id_user) ON DELETE SET NULL,
    nim VARCHAR(20) NOT NULL UNIQUE,
    nama_lengkap VARCHAR(150) NOT NULL,
    id_prodi INT NOT NULL REFERENCES program_studi(id_prodi) ON DELETE RESTRICT,
    nama_kelas_induk VARCHAR(20) NOT NULL,
    angkatan SMALLINT NOT NULL,
    semester_saat_ini SMALLINT NOT NULL CHECK (semester_saat_ini BETWEEN 1 AND 14),
    status_akademik VARCHAR(30) NOT NULL DEFAULT 'Aktif'
        CHECK (status_akademik IN ('Aktif', 'Cuti Akademik', 'Lulus', 'Nonaktif')),
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 6. Master Mata Kuliah
CREATE TABLE IF NOT EXISTS mata_kuliah (
    id_matkul SERIAL PRIMARY KEY,
    kode_mk VARCHAR(6) NOT NULL UNIQUE CHECK (char_length(kode_mk) = 6),
    nama_matkul VARCHAR(150) NOT NULL,
    sks SMALLINT NOT NULL CHECK (sks BETWEEN 1 AND 8),
    jenis_matkul VARCHAR(80) NOT NULL DEFAULT 'Wajib Prodi • Teori & Praktikum',
    id_prodi INT NOT NULL REFERENCES program_studi(id_prodi) ON DELETE RESTRICT,
    semester_kurikulum SMALLINT NOT NULL CHECK (semester_kurikulum BETWEEN 1 AND 8),
    is_wajib_edom BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_matkul_prodi_smt UNIQUE (nama_matkul, id_prodi, semester_kurikulum)
);

-- 7. Kelas Perkuliahan (Relasi Kelas - Mata Kuliah - Dosen - Semester)
CREATE TABLE IF NOT EXISTS kelas_kuliah (
    id_kelas SERIAL PRIMARY KEY,
    nama_kelas VARCHAR(30) NOT NULL,
    id_matkul INT NOT NULL REFERENCES mata_kuliah(id_matkul) ON DELETE RESTRICT,
    id_dosen INT NOT NULL REFERENCES dosen(id_dosen) ON DELETE RESTRICT,
    id_semester INT NOT NULL REFERENCES semester(id_semester) ON DELETE RESTRICT,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_kelas_mk_smt UNIQUE (nama_kelas, id_matkul, id_semester)
);

-- 8. Peserta Kelas (Pemetaan Mahasiswa ke Kelas Perkuliahan)
CREATE TABLE IF NOT EXISTS peserta_kelas (
    id_peserta SERIAL PRIMARY KEY,
    id_kelas INT NOT NULL REFERENCES kelas_kuliah(id_kelas) ON DELETE CASCADE,
    id_mahasiswa INT NOT NULL REFERENCES mahasiswa(id_mahasiswa) ON DELETE CASCADE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_peserta_kelas_mhs UNIQUE (id_kelas, id_mahasiswa)
);

-- 9. Instrumen 27 Butir Pertanyaan Evaluasi EDOM
CREATE TABLE IF NOT EXISTS pertanyaan_evaluasi (
    id_pertanyaan SERIAL PRIMARY KEY,
    nomor_butir SMALLINT NOT NULL UNIQUE CHECK (nomor_butir BETWEEN 1 AND 27),
    kategori_kompetensi VARCHAR(20) NOT NULL
        CHECK (kategori_kompetensi IN ('Pedagogik', 'Profesional', 'Kepribadian', 'Sosial')),
    teks_pertanyaan TEXT NOT NULL,
    is_aktif BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 10. Pelacak Status Penyelesaian Mahasiswa (Decoupled Completion Tracker)
--     Melacak SIAPA yang sudah menyelesaikan survei untuk membuka akses KHS & mencegah double-voting.
CREATE TABLE IF NOT EXISTS mahasiswa_evaluasi_status (
    id_status SERIAL PRIMARY KEY,
    id_mahasiswa INT NOT NULL REFERENCES mahasiswa(id_mahasiswa) ON DELETE CASCADE,
    id_kelas INT NOT NULL REFERENCES kelas_kuliah(id_kelas) ON DELETE CASCADE,
    is_selesai BOOLEAN NOT NULL DEFAULT TRUE,
    waktu_selesai TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT uq_mhs_kelas UNIQUE (id_mahasiswa, id_kelas)
);

-- 11. Jawaban Evaluasi Anonim (Anonymous Survey Responses)
--     DILARANG menyimpan id_mahasiswa atau NIM di tabel ini demi anonimitas 100%.
CREATE TABLE IF NOT EXISTS jawaban_evaluasi (
    id_jawaban BIGSERIAL PRIMARY KEY,
    id_kelas INT NOT NULL REFERENCES kelas_kuliah(id_kelas) ON DELETE CASCADE,
    id_pertanyaan INT NOT NULL REFERENCES pertanyaan_evaluasi(id_pertanyaan) ON DELETE CASCADE,
    skor_likert SMALLINT NOT NULL CHECK (skor_likert BETWEEN 1 AND 5),
    batch_token UUID NOT NULL DEFAULT gen_random_uuid(),
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- =============================================================================
-- Hot Path Indexes
-- =============================================================================
CREATE INDEX IF NOT EXISTS idx_jawaban_kelas_q
    ON jawaban_evaluasi(id_kelas, id_pertanyaan);

CREATE UNIQUE INDEX IF NOT EXISTS idx_status_mhs_kelas
    ON mahasiswa_evaluasi_status(id_mahasiswa, id_kelas);

CREATE INDEX IF NOT EXISTS idx_kelas_semester_dosen
    ON kelas_kuliah(id_semester, id_dosen);

CREATE INDEX IF NOT EXISTS idx_peserta_mhs
    ON peserta_kelas(id_mahasiswa);

-- =============================================================================
-- Reporting Views (Menggunakan NUMERIC eksak, bukan floating-point)
-- =============================================================================
CREATE OR REPLACE VIEW vw_rekap_indikator_kelas AS
SELECT
    j.id_kelas,
    p.id_pertanyaan,
    p.nomor_butir,
    p.kategori_kompetensi,
    p.teks_pertanyaan,
    COUNT(*) FILTER (WHERE j.skor_likert = 1) AS freq_1,
    COUNT(*) FILTER (WHERE j.skor_likert = 2) AS freq_2,
    COUNT(*) FILTER (WHERE j.skor_likert = 3) AS freq_3,
    COUNT(*) FILTER (WHERE j.skor_likert = 4) AS freq_4,
    COUNT(*) FILTER (WHERE j.skor_likert = 5) AS freq_5,
    COUNT(*) AS total_responden,
    ROUND(AVG(j.skor_likert)::numeric, 2) AS rata_rata_likert,
    ROUND(((AVG(j.skor_likert) / 5.0) * 100.0)::numeric, 2) AS indeks_skor
FROM jawaban_evaluasi j
INNER JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan
GROUP BY j.id_kelas, p.id_pertanyaan, p.nomor_butir, p.kategori_kompetensi, p.teks_pertanyaan;

CREATE OR REPLACE VIEW vw_rekap_kompetensi_kelas AS
SELECT
    k.id_kelas,
    k.nama_kelas,
    k.id_semester,
    k.id_dosen,
    k.id_matkul,
    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Pedagogik' THEN (j.skor_likert / 5.0) * 100.0 END)::numeric, 2) AS skor_pedagogik,
    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Profesional' THEN (j.skor_likert / 5.0) * 100.0 END)::numeric, 2) AS skor_profesional,
    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Kepribadian' THEN (j.skor_likert / 5.0) * 100.0 END)::numeric, 2) AS skor_kepribadian,
    ROUND(AVG(CASE WHEN p.kategori_kompetensi = 'Sosial' THEN (j.skor_likert / 5.0) * 100.0 END)::numeric, 2) AS skor_sosial,
    ROUND(AVG((j.skor_likert / 5.0) * 100.0)::numeric, 2) AS nilai_edom_rata_rata,
    COUNT(DISTINCT j.batch_token) AS jumlah_responden
FROM kelas_kuliah k
LEFT JOIN jawaban_evaluasi j ON j.id_kelas = k.id_kelas
LEFT JOIN pertanyaan_evaluasi p ON p.id_pertanyaan = j.id_pertanyaan
GROUP BY k.id_kelas, k.nama_kelas, k.id_semester, k.id_dosen, k.id_matkul;

COMMIT;
