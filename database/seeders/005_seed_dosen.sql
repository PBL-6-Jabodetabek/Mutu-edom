-- =============================================================================
-- Mutu (EDOM) - Seeder 005: Master Dosen
-- Prasyarat: 001_seed_instrumen_edom.sql (program_studi sudah terisi)
-- =============================================================================

BEGIN;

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

COMMIT;
