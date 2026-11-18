-- =============================================================================
-- Mutu (EDOM) - Migration 002: Master Tabel Kelas Induk (Rombongan Belajar)
-- Tujuan: Menjadikan kelas seperti TI-2A, TI-5A, TMD-5C terkelola terpusat
--         dalam tabel master kelas_induk, tidak lagi berupa input teks bebas.
-- =============================================================================

BEGIN;

-- 1. Tabel Master Kelas Induk
CREATE TABLE IF NOT EXISTS kelas_induk (
    id_kelas_induk SERIAL PRIMARY KEY,
    nama_kelas VARCHAR(20) NOT NULL UNIQUE,
    id_prodi INT NOT NULL REFERENCES program_studi(id_prodi) ON DELETE RESTRICT,
    angkatan SMALLINT NOT NULL,
    semester_saat_ini SMALLINT NOT NULL DEFAULT 1 CHECK (semester_saat_ini BETWEEN 1 AND 14),
    is_aktif BOOLEAN NOT NULL DEFAULT TRUE,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- 2. Tambah relasi FK id_kelas_induk pada mahasiswa & kelas_kuliah
ALTER TABLE mahasiswa
    ADD COLUMN IF NOT EXISTS id_kelas_induk INT REFERENCES kelas_induk(id_kelas_induk) ON DELETE RESTRICT;

ALTER TABLE kelas_kuliah
    ADD COLUMN IF NOT EXISTS id_kelas_induk INT REFERENCES kelas_induk(id_kelas_induk) ON DELETE RESTRICT;

CREATE INDEX IF NOT EXISTS idx_kelas_induk_prodi ON kelas_induk(id_prodi);
CREATE INDEX IF NOT EXISTS idx_mahasiswa_kelas_induk ON mahasiswa(id_kelas_induk);
CREATE INDEX IF NOT EXISTS idx_kelas_kuliah_kelas_induk ON kelas_kuliah(id_kelas_induk);

-- 3. Backfill otomatis kelas induk yang sudah pernah tercatat di tabel mahasiswa
INSERT INTO kelas_induk (nama_kelas, id_prodi, angkatan, semester_saat_ini, is_aktif)
SELECT DISTINCT ON (UPPER(TRIM(m.nama_kelas_induk)))
    UPPER(TRIM(m.nama_kelas_induk)),
    m.id_prodi,
    m.angkatan,
    m.semester_saat_ini,
    TRUE
FROM mahasiswa m
WHERE TRIM(COALESCE(m.nama_kelas_induk, '')) <> ''
ON CONFLICT (nama_kelas) DO NOTHING;

COMMIT;
