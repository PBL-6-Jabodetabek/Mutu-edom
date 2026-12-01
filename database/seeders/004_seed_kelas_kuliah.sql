-- =============================================================================
-- Mutu (EDOM) - Seeder 004: Kelas Perkuliahan (kelas_kuliah)
-- Setiap dosen (9 dosen) memiliki tepat 1 kelas dan 1 mata kuliah.
-- Prasyarat: 001_seed_instrumen_edom.sql, 002_seed_mata_kuliah.sql,
--            003_seed_kelas_induk.sql
-- =============================================================================

BEGIN;

-- 1. Pastikan seluruh 9 Dosen pengampu tersedia (idempoten, selaras dengan 005_seed_dosen.sql)
INSERT INTO dosen (nip, nidn, nama_lengkap, id_prodi, ikatan_kerja, jabatan_fungsional, status_keaktifan)
VALUES
    -- Prodi TI
    ('198501012010121001', '0001018501', 'Dr. Budi Santoso, S.Kom., M.Kom.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 'Dosen Tetap (PNS)', 'Lektor Kepala', 'Aktif'),
    ('198805152014042002', '0015058802', 'Siti Aminah, S.T., M.T.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 'Dosen Tetap (PNS)', 'Lektor', 'Aktif'),
    ('199204122020121006', '0012049206', 'Dimas Prasetyo, S.Kom., M.Kom.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TI'), 'Dosen Tetap (PPPK)', 'Asisten Ahli', 'Aktif'),

    -- Prodi TMJ
    ('199003202018031003', '0020039003', 'Ahmad Fauzi, S.Kom., M.Cs.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMJ'), 'Dosen Tetap (PNS)', 'Asisten Ahli', 'Aktif'),
    ('198608192012122007', '0019088607', 'Dewi Lestari, S.T., M.Kom.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMJ'), 'Dosen Tetap (PNS)', 'Lektor', 'Aktif'),

    -- Prodi TMD
    ('198711102015042004', '0010118704', 'Rina Wijaya, S.Sn., M.Ds.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMD'), 'Dosen Tetap (PNS)', 'Lektor', 'Aktif'),
    ('199302252021011008', '0025029308', 'Bagus Saputra, S.Ds., M.Sn.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'TMD'), 'Dosen Tetap (PPPK)', 'Asisten Ahli', 'Aktif'),

    -- Prodi RKS
    ('199107082019031005', '0008079105', 'Hendra Pratama, S.Kom., M.Kom.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'RKS'), 'Dosen Tetap (PNS)', 'Asisten Ahli', 'Aktif'),
    ('198409302009121009', '0030098409', 'Dr. Eko Nugroho, S.T., M.T.',
        (SELECT id_prodi FROM program_studi WHERE kode_prodi = 'RKS'), 'Dosen Tetap (PNS)', 'Lektor Kepala', 'Aktif')
ON CONFLICT (nip) DO NOTHING;

-- 2. Seed Kelas Perkuliahan (1 kelas & 1 mata kuliah untuk setiap dosen)
INSERT INTO kelas_kuliah (nama_kelas, id_matkul, id_dosen, id_semester, id_kelas_induk)
VALUES
    -- Prodi TI (3 dosen -> 3 kelas, 3 mata kuliah)
    ('TI-1A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TIK101'),
        (SELECT id_dosen FROM dosen WHERE nip = '198501012010121001'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TI-1A')),
    ('TI-1B',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TIK102'),
        (SELECT id_dosen FROM dosen WHERE nip = '198805152014042002'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TI-1B')),
    ('TI-3A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TIK301'),
        (SELECT id_dosen FROM dosen WHERE nip = '199204122020121006'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TI-3A')),

    -- Prodi TMJ (2 dosen -> 2 kelas, 2 mata kuliah)
    ('TMJ-1A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TMJ101'),
        (SELECT id_dosen FROM dosen WHERE nip = '199003202018031003'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TMJ-1A')),
    ('TMJ-3A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TMJ301'),
        (SELECT id_dosen FROM dosen WHERE nip = '198608192012122007'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TMJ-3A')),

    -- Prodi TMD (2 dosen -> 2 kelas, 2 mata kuliah)
    ('TMD-1A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TMD101'),
        (SELECT id_dosen FROM dosen WHERE nip = '198711102015042004'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TMD-1A')),
    ('TMD-5C',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'TMD501'),
        (SELECT id_dosen FROM dosen WHERE nip = '199302252021011008'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'TMD-5C')),

    -- Prodi RKS (2 dosen -> 2 kelas, 2 mata kuliah)
    ('RKS-1A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'RKS101'),
        (SELECT id_dosen FROM dosen WHERE nip = '199107082019031005'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'RKS-1A')),
    ('RKS-3A',
        (SELECT id_matkul FROM mata_kuliah WHERE kode_mk = 'RKS301'),
        (SELECT id_dosen FROM dosen WHERE nip = '198409302009121009'),
        (SELECT id_semester FROM semester WHERE nama_semester = '2026/2027 Ganjil'),
        (SELECT id_kelas_induk FROM kelas_induk WHERE nama_kelas = 'RKS-3A'))
ON CONFLICT (nama_kelas, id_matkul, id_semester) DO NOTHING;

COMMIT;
