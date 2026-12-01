-- =============================================================================
-- Mutu (EDOM) - Script Reset / Kosongkan Isi Semua Tabel
-- Menghapus seluruh data di semua tabel dan mereset sequence ID ke 1,
-- tanpa menghapus struktur tabel (schema).
-- =============================================================================

BEGIN;

TRUNCATE TABLE
    jawaban_evaluasi,
    mahasiswa_evaluasi_status,
    peserta_kelas,
    kelas_kuliah,
    mata_kuliah,
    mahasiswa,
    dosen,
    kelas_induk,
    users,
    pertanyaan_evaluasi,
    semester,
    program_studi
RESTART IDENTITY CASCADE;

COMMIT;
