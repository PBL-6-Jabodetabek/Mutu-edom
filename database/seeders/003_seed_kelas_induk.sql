-- =============================================================================
-- Mutu (EDOM) - Seeder 003: Master Kelas Induk (Rombongan Belajar)
-- Format nama_kelas: <Inisial_Prodi>-<Semester><A|B|C>
-- Total: 4 Prodi (TI, TMD, TMJ, RKS) x 8 Semester x 3 Kelas (A, B, C) = 96 Kelas
-- Prasyarat: 001_seed_instrumen_edom.sql (program_studi sudah terisi)
-- =============================================================================

BEGIN;

INSERT INTO kelas_induk (nama_kelas, id_prodi, angkatan, semester_saat_ini, is_aktif)
SELECT
    p.kode_prodi || '-' || smt::TEXT || huruf AS nama_kelas,
    p.id_prodi,
    (2026 - ((smt - 1) / 2))::SMALLINT AS angkatan,
    smt::SMALLINT AS semester_saat_ini,
    TRUE AS is_aktif
FROM program_studi p
CROSS JOIN generate_series(1, 8) AS smt
CROSS JOIN unnest(ARRAY['A', 'B', 'C']) AS huruf
WHERE p.kode_prodi IN ('TI', 'TMD', 'TMJ', 'RKS')
ORDER BY p.kode_prodi, smt, huruf
ON CONFLICT (nama_kelas) DO NOTHING;

COMMIT;
