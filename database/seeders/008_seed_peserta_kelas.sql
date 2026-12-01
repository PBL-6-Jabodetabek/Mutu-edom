-- =============================================================================
-- Mutu (EDOM) - Seeder 008: Peserta Kelas (peserta_kelas)
-- Memetakan seluruh mahasiswa ke kelas_kuliah sesuai kelas_induk masing-masing
-- pada semester aktif.
-- Prasyarat: 004_seed_kelas_kuliah.sql, 006_seed_mahasiswa.sql
-- =============================================================================

BEGIN;

INSERT INTO peserta_kelas (id_kelas, id_mahasiswa)
SELECT
    kk.id_kelas,
    m.id_mahasiswa
FROM mahasiswa m
JOIN kelas_kuliah kk
    ON kk.id_kelas_induk = m.id_kelas_induk
JOIN semester s
    ON s.id_semester = kk.id_semester
   AND s.is_aktif = TRUE
WHERE m.status_akademik = 'Aktif'
ON CONFLICT (id_kelas, id_mahasiswa) DO NOTHING;

COMMIT;
