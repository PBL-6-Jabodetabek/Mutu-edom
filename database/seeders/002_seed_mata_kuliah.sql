-- =============================================================================
-- Mutu (EDOM) - Seeder 002: Master Mata Kuliah
-- Prasyarat: 001_seed_instrumen_edom.sql (program_studi sudah terisi)
-- =============================================================================

BEGIN;

INSERT INTO mata_kuliah (kode_mk, nama_matkul, sks, jenis_matkul, id_prodi, semester_kurikulum, is_wajib_edom)
VALUES
    -- Prodi TI (D4 Teknik Informatika)
    ('TIK101', 'Algoritma dan Pemrograman', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 1, TRUE),
    ('TIK102', 'Matematika Diskrit', 3, 'Wajib Prodi • Teori',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 1, TRUE),
    ('TIK301', 'Pemrograman Web Lanjut', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 3, TRUE),
    ('TIK302', 'Basis Data Relasional', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 3, TRUE),
    ('TIK501', 'Rekayasa Perangkat Lunak', 3, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 5, TRUE),

    -- Prodi TMJ (D4 Teknik Multimedia & Jaringan)
    ('TMJ101', 'Dasar Jaringan Komputer', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMJ'), 1, TRUE),
    ('TMJ301', 'Administrasi Sistem dan Jaringan', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMJ'), 3, TRUE),

    -- Prodi TMD (D4 Teknik Multimedia Digital)
    ('TMD101', 'Desain Grafis dan Tipografi', 3, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMD'), 1, TRUE),
    ('TMD501', 'Produksi Animasi 3D', 4, 'Wajib Prodi • Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMD'), 5, TRUE),

    -- Prodi RKS (D4 Rekayasa Keamanan Siber)
    ('RKS101', 'Pengantar Keamanan Siber', 3, 'Wajib Prodi • Teori',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'RKS'), 1, TRUE),
    ('RKS301', 'Kriptografi Terapan', 4, 'Wajib Prodi • Teori & Praktikum',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'RKS'), 3, TRUE)
ON CONFLICT (kode_mk) DO NOTHING;

COMMIT;
