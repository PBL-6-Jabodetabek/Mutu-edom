-- =============================================================================
-- Mutu (EDOM) - Seeder 006: Master Mahasiswa (288 Mahasiswa)
-- Prasyarat: 001_seed_instrumen_edom.sql, 003_seed_kelas_induk.sql
-- Distribusi: 96 kelas (TI, TMD, TMJ, RKS semester 1-8 A/B/C) x 3 mahasiswa
-- =============================================================================

BEGIN;

WITH raw_mhs (nim, nama_lengkap, kode_prodi, nama_kelas_induk, angkatan, semester_saat_ini) AS (
    VALUES
        -- TI-1A (3 mahasiswa)
        ('2607411101', 'Aditya Saputra',       'TI', 'TI-1A', 2026, 1),
        ('2607411102', 'Andi Nugroho',         'TI', 'TI-1A', 2026, 1),
        ('2607411103', 'Bela Permana',         'TI', 'TI-1A', 2026, 1),
        -- TI-1B (3 mahasiswa)
        ('2607411201', 'Bagas Putri',          'TI', 'TI-1B', 2026, 1),
        ('2607411202', 'Cahyo Rahmawati',      'TI', 'TI-1B', 2026, 1),
        ('2607411203', 'Citra Anggraini',      'TI', 'TI-1B', 2026, 1),
        -- TI-1C (3 mahasiswa)
        ('2607411301', 'Daffa Firmansyah',     'TI', 'TI-1C', 2026, 1),
        ('2607411302', 'Dina Pratama',         'TI', 'TI-1C', 2026, 1),
        ('2607411303', 'Eko Maharani',         'TI', 'TI-1C', 2026, 1),
        -- TI-2A (3 mahasiswa)
        ('2607412101', 'Elsa Pertiwi',         'TI', 'TI-2A', 2026, 2),
        ('2607412102', 'Fajar Wijaya',         'TI', 'TI-2A', 2026, 2),
        ('2607412103', 'Farah Kurniawan',      'TI', 'TI-2A', 2026, 2),
        -- TI-2B (3 mahasiswa)
        ('2607412201', 'Galih Setiawan',       'TI', 'TI-2B', 2026, 2),
        ('2607412202', 'Gita Lestari',         'TI', 'TI-2B', 2026, 2),
        ('2607412203', 'Hafiz Kusuma',         'TI', 'TI-2B', 2026, 2),
        -- TI-2C (3 mahasiswa)
        ('2607412301', 'Hana Ramadhan',        'TI', 'TI-2C', 2026, 2),
        ('2607412302', 'Ilham Maulana',        'TI', 'TI-2C', 2026, 2),
        ('2607412303', 'Indah Dewi',           'TI', 'TI-2C', 2026, 2),
        -- TI-3A (3 mahasiswa)
        ('2507413101', 'Jihan Hidayat',        'TI', 'TI-3A', 2025, 3),
        ('2507413102', 'Kevin Azzahra',        'TI', 'TI-3A', 2025, 3),
        ('2507413103', 'Larasati Saputra',     'TI', 'TI-3A', 2025, 3),
        -- TI-3B (3 mahasiswa)
        ('2507413201', 'Naufal Nugroho',       'TI', 'TI-3B', 2025, 3),
        ('2507413202', 'Raka Permana',         'TI', 'TI-3B', 2025, 3),
        ('2507413203', 'Zahra Putri',          'TI', 'TI-3B', 2025, 3),
        -- TI-3C (3 mahasiswa)
        ('2507413301', 'Aditya Pratama',       'TI', 'TI-3C', 2025, 3),
        ('2507413302', 'Andi Maharani',        'TI', 'TI-3C', 2025, 3),
        ('2507413303', 'Bela Pertiwi',         'TI', 'TI-3C', 2025, 3),
        -- TI-4A (3 mahasiswa)
        ('2507414101', 'Bagas Wijaya',         'TI', 'TI-4A', 2025, 4),
        ('2507414102', 'Cahyo Kurniawan',      'TI', 'TI-4A', 2025, 4),
        ('2507414103', 'Citra Setiawan',       'TI', 'TI-4A', 2025, 4),
        -- TI-4B (3 mahasiswa)
        ('2507414201', 'Daffa Lestari',        'TI', 'TI-4B', 2025, 4),
        ('2507414202', 'Dina Kusuma',          'TI', 'TI-4B', 2025, 4),
        ('2507414203', 'Eko Ramadhan',         'TI', 'TI-4B', 2025, 4),
        -- TI-4C (3 mahasiswa)
        ('2507414301', 'Elsa Maulana',         'TI', 'TI-4C', 2025, 4),
        ('2507414302', 'Fajar Dewi',           'TI', 'TI-4C', 2025, 4),
        ('2507414303', 'Farah Hidayat',        'TI', 'TI-4C', 2025, 4),
        -- TI-5A (3 mahasiswa)
        ('2407415101', 'Galih Azzahra',        'TI', 'TI-5A', 2024, 5),
        ('2407415102', 'Gita Saputra',         'TI', 'TI-5A', 2024, 5),
        ('2407415103', 'Hafiz Nugroho',        'TI', 'TI-5A', 2024, 5),
        -- TI-5B (3 mahasiswa)
        ('2407415201', 'Hana Permana',         'TI', 'TI-5B', 2024, 5),
        ('2407415202', 'Ilham Putri',          'TI', 'TI-5B', 2024, 5),
        ('2407415203', 'Indah Rahmawati',      'TI', 'TI-5B', 2024, 5),
        -- TI-5C (3 mahasiswa)
        ('2407415301', 'Jihan Anggraini',      'TI', 'TI-5C', 2024, 5),
        ('2407415302', 'Kevin Firmansyah',     'TI', 'TI-5C', 2024, 5),
        ('2407415303', 'Larasati Pratama',     'TI', 'TI-5C', 2024, 5),
        -- TI-6A (3 mahasiswa)
        ('2407416101', 'Naufal Maharani',      'TI', 'TI-6A', 2024, 6),
        ('2407416102', 'Raka Pertiwi',         'TI', 'TI-6A', 2024, 6),
        ('2407416103', 'Zahra Wijaya',         'TI', 'TI-6A', 2024, 6),
        -- TI-6B (3 mahasiswa)
        ('2407416201', 'Aditya Kusuma',        'TI', 'TI-6B', 2024, 6),
        ('2407416202', 'Andi Ramadhan',        'TI', 'TI-6B', 2024, 6),
        ('2407416203', 'Bela Maulana',         'TI', 'TI-6B', 2024, 6),
        -- TI-6C (3 mahasiswa)
        ('2407416301', 'Bagas Dewi',           'TI', 'TI-6C', 2024, 6),
        ('2407416302', 'Cahyo Hidayat',        'TI', 'TI-6C', 2024, 6),
        ('2407416303', 'Citra Azzahra',        'TI', 'TI-6C', 2024, 6),
        -- TI-7A (3 mahasiswa)
        ('2307417101', 'Daffa Saputra',        'TI', 'TI-7A', 2023, 7),
        ('2307417102', 'Dina Nugroho',         'TI', 'TI-7A', 2023, 7),
        ('2307417103', 'Eko Permana',          'TI', 'TI-7A', 2023, 7),
        -- TI-7B (3 mahasiswa)
        ('2307417201', 'Elsa Putri',           'TI', 'TI-7B', 2023, 7),
        ('2307417202', 'Fajar Rahmawati',      'TI', 'TI-7B', 2023, 7),
        ('2307417203', 'Farah Anggraini',      'TI', 'TI-7B', 2023, 7),
        -- TI-7C (3 mahasiswa)
        ('2307417301', 'Galih Firmansyah',     'TI', 'TI-7C', 2023, 7),
        ('2307417302', 'Gita Pratama',         'TI', 'TI-7C', 2023, 7),
        ('2307417303', 'Hafiz Maharani',       'TI', 'TI-7C', 2023, 7),
        -- TI-8A (3 mahasiswa)
        ('2307418101', 'Hana Pertiwi',         'TI', 'TI-8A', 2023, 8),
        ('2307418102', 'Ilham Wijaya',         'TI', 'TI-8A', 2023, 8),
        ('2307418103', 'Indah Kurniawan',      'TI', 'TI-8A', 2023, 8),
        -- TI-8B (3 mahasiswa)
        ('2307418201', 'Jihan Setiawan',       'TI', 'TI-8B', 2023, 8),
        ('2307418202', 'Kevin Lestari',        'TI', 'TI-8B', 2023, 8),
        ('2307418203', 'Larasati Kusuma',      'TI', 'TI-8B', 2023, 8),
        -- TI-8C (3 mahasiswa)
        ('2307418301', 'Naufal Ramadhan',      'TI', 'TI-8C', 2023, 8),
        ('2307418302', 'Raka Maulana',         'TI', 'TI-8C', 2023, 8),
        ('2307418303', 'Zahra Dewi',           'TI', 'TI-8C', 2023, 8),
        -- TMD-1A (3 mahasiswa)
        ('2607431101', 'Aditya Nugroho',       'TMD', 'TMD-1A', 2026, 1),
        ('2607431102', 'Andi Permana',         'TMD', 'TMD-1A', 2026, 1),
        ('2607431103', 'Bela Putri',           'TMD', 'TMD-1A', 2026, 1),
        -- TMD-1B (3 mahasiswa)
        ('2607431201', 'Bagas Rahmawati',      'TMD', 'TMD-1B', 2026, 1),
        ('2607431202', 'Cahyo Anggraini',      'TMD', 'TMD-1B', 2026, 1),
        ('2607431203', 'Citra Firmansyah',     'TMD', 'TMD-1B', 2026, 1),
        -- TMD-1C (3 mahasiswa)
        ('2607431301', 'Daffa Pratama',        'TMD', 'TMD-1C', 2026, 1),
        ('2607431302', 'Dina Maharani',        'TMD', 'TMD-1C', 2026, 1),
        ('2607431303', 'Eko Pertiwi',          'TMD', 'TMD-1C', 2026, 1),
        -- TMD-2A (3 mahasiswa)
        ('2607432101', 'Elsa Wijaya',          'TMD', 'TMD-2A', 2026, 2),
        ('2607432102', 'Fajar Kurniawan',      'TMD', 'TMD-2A', 2026, 2),
        ('2607432103', 'Farah Setiawan',       'TMD', 'TMD-2A', 2026, 2),
        -- TMD-2B (3 mahasiswa)
        ('2607432201', 'Galih Lestari',        'TMD', 'TMD-2B', 2026, 2),
        ('2607432202', 'Gita Kusuma',          'TMD', 'TMD-2B', 2026, 2),
        ('2607432203', 'Hafiz Ramadhan',       'TMD', 'TMD-2B', 2026, 2),
        -- TMD-2C (3 mahasiswa)
        ('2607432301', 'Hana Maulana',         'TMD', 'TMD-2C', 2026, 2),
        ('2607432302', 'Ilham Dewi',           'TMD', 'TMD-2C', 2026, 2),
        ('2607432303', 'Indah Hidayat',        'TMD', 'TMD-2C', 2026, 2),
        -- TMD-3A (3 mahasiswa)
        ('2507433101', 'Jihan Azzahra',        'TMD', 'TMD-3A', 2025, 3),
        ('2507433102', 'Kevin Saputra',        'TMD', 'TMD-3A', 2025, 3),
        ('2507433103', 'Larasati Nugroho',     'TMD', 'TMD-3A', 2025, 3),
        -- TMD-3B (3 mahasiswa)
        ('2507433201', 'Naufal Permana',       'TMD', 'TMD-3B', 2025, 3),
        ('2507433202', 'Raka Putri',           'TMD', 'TMD-3B', 2025, 3),
        ('2507433203', 'Zahra Rahmawati',      'TMD', 'TMD-3B', 2025, 3),
        -- TMD-3C (3 mahasiswa)
        ('2507433301', 'Aditya Maharani',      'TMD', 'TMD-3C', 2025, 3),
        ('2507433302', 'Andi Pertiwi',         'TMD', 'TMD-3C', 2025, 3),
        ('2507433303', 'Bela Wijaya',          'TMD', 'TMD-3C', 2025, 3),
        -- TMD-4A (3 mahasiswa)
        ('2507434101', 'Bagas Kurniawan',      'TMD', 'TMD-4A', 2025, 4),
        ('2507434102', 'Cahyo Setiawan',       'TMD', 'TMD-4A', 2025, 4),
        ('2507434103', 'Citra Lestari',        'TMD', 'TMD-4A', 2025, 4),
        -- TMD-4B (3 mahasiswa)
        ('2507434201', 'Daffa Kusuma',         'TMD', 'TMD-4B', 2025, 4),
        ('2507434202', 'Dina Ramadhan',        'TMD', 'TMD-4B', 2025, 4),
        ('2507434203', 'Eko Maulana',          'TMD', 'TMD-4B', 2025, 4),
        -- TMD-4C (3 mahasiswa)
        ('2507434301', 'Elsa Dewi',            'TMD', 'TMD-4C', 2025, 4),
        ('2507434302', 'Fajar Hidayat',        'TMD', 'TMD-4C', 2025, 4),
        ('2507434303', 'Farah Azzahra',        'TMD', 'TMD-4C', 2025, 4),
        -- TMD-5A (3 mahasiswa)
        ('2407435101', 'Galih Saputra',        'TMD', 'TMD-5A', 2024, 5),
        ('2407435102', 'Gita Nugroho',         'TMD', 'TMD-5A', 2024, 5),
        ('2407435103', 'Hafiz Permana',        'TMD', 'TMD-5A', 2024, 5),
        -- TMD-5B (3 mahasiswa)
        ('2407435201', 'Hana Putri',           'TMD', 'TMD-5B', 2024, 5),
        ('2407435202', 'Ilham Rahmawati',      'TMD', 'TMD-5B', 2024, 5),
        ('2407435203', 'Indah Anggraini',      'TMD', 'TMD-5B', 2024, 5),
        -- TMD-5C (3 mahasiswa)
        ('2407435301', 'Jihan Firmansyah',     'TMD', 'TMD-5C', 2024, 5),
        ('2407435302', 'Kevin Pratama',        'TMD', 'TMD-5C', 2024, 5),
        ('2407435303', 'Larasati Maharani',    'TMD', 'TMD-5C', 2024, 5),
        -- TMD-6A (3 mahasiswa)
        ('2407436101', 'Naufal Pertiwi',       'TMD', 'TMD-6A', 2024, 6),
        ('2407436102', 'Raka Wijaya',          'TMD', 'TMD-6A', 2024, 6),
        ('2407436103', 'Zahra Kurniawan',      'TMD', 'TMD-6A', 2024, 6),
        -- TMD-6B (3 mahasiswa)
        ('2407436201', 'Aditya Ramadhan',      'TMD', 'TMD-6B', 2024, 6),
        ('2407436202', 'Andi Maulana',         'TMD', 'TMD-6B', 2024, 6),
        ('2407436203', 'Bela Dewi',            'TMD', 'TMD-6B', 2024, 6),
        -- TMD-6C (3 mahasiswa)
        ('2407436301', 'Bagas Hidayat',        'TMD', 'TMD-6C', 2024, 6),
        ('2407436302', 'Cahyo Azzahra',        'TMD', 'TMD-6C', 2024, 6),
        ('2407436303', 'Citra Saputra',        'TMD', 'TMD-6C', 2024, 6),
        -- TMD-7A (3 mahasiswa)
        ('2307437101', 'Daffa Nugroho',        'TMD', 'TMD-7A', 2023, 7),
        ('2307437102', 'Dina Permana',         'TMD', 'TMD-7A', 2023, 7),
        ('2307437103', 'Eko Putri',            'TMD', 'TMD-7A', 2023, 7),
        -- TMD-7B (3 mahasiswa)
        ('2307437201', 'Elsa Rahmawati',       'TMD', 'TMD-7B', 2023, 7),
        ('2307437202', 'Fajar Anggraini',      'TMD', 'TMD-7B', 2023, 7),
        ('2307437203', 'Farah Firmansyah',     'TMD', 'TMD-7B', 2023, 7),
        -- TMD-7C (3 mahasiswa)
        ('2307437301', 'Galih Pratama',        'TMD', 'TMD-7C', 2023, 7),
        ('2307437302', 'Gita Maharani',        'TMD', 'TMD-7C', 2023, 7),
        ('2307437303', 'Hafiz Pertiwi',        'TMD', 'TMD-7C', 2023, 7),
        -- TMD-8A (3 mahasiswa)
        ('2307438101', 'Hana Wijaya',          'TMD', 'TMD-8A', 2023, 8),
        ('2307438102', 'Ilham Kurniawan',      'TMD', 'TMD-8A', 2023, 8),
        ('2307438103', 'Indah Setiawan',       'TMD', 'TMD-8A', 2023, 8),
        -- TMD-8B (3 mahasiswa)
        ('2307438201', 'Jihan Lestari',        'TMD', 'TMD-8B', 2023, 8),
        ('2307438202', 'Kevin Kusuma',         'TMD', 'TMD-8B', 2023, 8),
        ('2307438203', 'Larasati Ramadhan',    'TMD', 'TMD-8B', 2023, 8),
        -- TMD-8C (3 mahasiswa)
        ('2307438301', 'Naufal Maulana',       'TMD', 'TMD-8C', 2023, 8),
        ('2307438302', 'Raka Dewi',            'TMD', 'TMD-8C', 2023, 8),
        ('2307438303', 'Zahra Hidayat',        'TMD', 'TMD-8C', 2023, 8),
        -- TMJ-1A (3 mahasiswa)
        ('2607421101', 'Aditya Permana',       'TMJ', 'TMJ-1A', 2026, 1),
        ('2607421102', 'Andi Putri',           'TMJ', 'TMJ-1A', 2026, 1),
        ('2607421103', 'Bela Rahmawati',       'TMJ', 'TMJ-1A', 2026, 1),
        -- TMJ-1B (3 mahasiswa)
        ('2607421201', 'Bagas Anggraini',      'TMJ', 'TMJ-1B', 2026, 1),
        ('2607421202', 'Cahyo Firmansyah',     'TMJ', 'TMJ-1B', 2026, 1),
        ('2607421203', 'Citra Pratama',        'TMJ', 'TMJ-1B', 2026, 1),
        -- TMJ-1C (3 mahasiswa)
        ('2607421301', 'Daffa Maharani',       'TMJ', 'TMJ-1C', 2026, 1),
        ('2607421302', 'Dina Pertiwi',         'TMJ', 'TMJ-1C', 2026, 1),
        ('2607421303', 'Eko Wijaya',           'TMJ', 'TMJ-1C', 2026, 1),
        -- TMJ-2A (3 mahasiswa)
        ('2607422101', 'Elsa Kurniawan',       'TMJ', 'TMJ-2A', 2026, 2),
        ('2607422102', 'Fajar Setiawan',       'TMJ', 'TMJ-2A', 2026, 2),
        ('2607422103', 'Farah Lestari',        'TMJ', 'TMJ-2A', 2026, 2),
        -- TMJ-2B (3 mahasiswa)
        ('2607422201', 'Galih Kusuma',         'TMJ', 'TMJ-2B', 2026, 2),
        ('2607422202', 'Gita Ramadhan',        'TMJ', 'TMJ-2B', 2026, 2),
        ('2607422203', 'Hafiz Maulana',        'TMJ', 'TMJ-2B', 2026, 2),
        -- TMJ-2C (3 mahasiswa)
        ('2607422301', 'Hana Dewi',            'TMJ', 'TMJ-2C', 2026, 2),
        ('2607422302', 'Ilham Hidayat',        'TMJ', 'TMJ-2C', 2026, 2),
        ('2607422303', 'Indah Azzahra',        'TMJ', 'TMJ-2C', 2026, 2),
        -- TMJ-3A (3 mahasiswa)
        ('2507423101', 'Jihan Saputra',        'TMJ', 'TMJ-3A', 2025, 3),
        ('2507423102', 'Kevin Nugroho',        'TMJ', 'TMJ-3A', 2025, 3),
        ('2507423103', 'Larasati Permana',     'TMJ', 'TMJ-3A', 2025, 3),
        -- TMJ-3B (3 mahasiswa)
        ('2507423201', 'Naufal Putri',         'TMJ', 'TMJ-3B', 2025, 3),
        ('2507423202', 'Raka Rahmawati',       'TMJ', 'TMJ-3B', 2025, 3),
        ('2507423203', 'Zahra Anggraini',      'TMJ', 'TMJ-3B', 2025, 3),
        -- TMJ-3C (3 mahasiswa)
        ('2507423301', 'Aditya Pertiwi',       'TMJ', 'TMJ-3C', 2025, 3),
        ('2507423302', 'Andi Wijaya',          'TMJ', 'TMJ-3C', 2025, 3),
        ('2507423303', 'Bela Kurniawan',       'TMJ', 'TMJ-3C', 2025, 3),
        -- TMJ-4A (3 mahasiswa)
        ('2507424101', 'Bagas Setiawan',       'TMJ', 'TMJ-4A', 2025, 4),
        ('2507424102', 'Cahyo Lestari',        'TMJ', 'TMJ-4A', 2025, 4),
        ('2507424103', 'Citra Kusuma',         'TMJ', 'TMJ-4A', 2025, 4),
        -- TMJ-4B (3 mahasiswa)
        ('2507424201', 'Daffa Ramadhan',       'TMJ', 'TMJ-4B', 2025, 4),
        ('2507424202', 'Dina Maulana',         'TMJ', 'TMJ-4B', 2025, 4),
        ('2507424203', 'Eko Dewi',             'TMJ', 'TMJ-4B', 2025, 4),
        -- TMJ-4C (3 mahasiswa)
        ('2507424301', 'Elsa Hidayat',         'TMJ', 'TMJ-4C', 2025, 4),
        ('2507424302', 'Fajar Azzahra',        'TMJ', 'TMJ-4C', 2025, 4),
        ('2507424303', 'Farah Saputra',        'TMJ', 'TMJ-4C', 2025, 4),
        -- TMJ-5A (3 mahasiswa)
        ('2407425101', 'Galih Nugroho',        'TMJ', 'TMJ-5A', 2024, 5),
        ('2407425102', 'Gita Permana',         'TMJ', 'TMJ-5A', 2024, 5),
        ('2407425103', 'Hafiz Putri',          'TMJ', 'TMJ-5A', 2024, 5),
        -- TMJ-5B (3 mahasiswa)
        ('2407425201', 'Hana Rahmawati',       'TMJ', 'TMJ-5B', 2024, 5),
        ('2407425202', 'Ilham Anggraini',      'TMJ', 'TMJ-5B', 2024, 5),
        ('2407425203', 'Indah Firmansyah',     'TMJ', 'TMJ-5B', 2024, 5),
        -- TMJ-5C (3 mahasiswa)
        ('2407425301', 'Jihan Pratama',        'TMJ', 'TMJ-5C', 2024, 5),
        ('2407425302', 'Kevin Maharani',       'TMJ', 'TMJ-5C', 2024, 5),
        ('2407425303', 'Larasati Pertiwi',     'TMJ', 'TMJ-5C', 2024, 5),
        -- TMJ-6A (3 mahasiswa)
        ('2407426101', 'Naufal Wijaya',        'TMJ', 'TMJ-6A', 2024, 6),
        ('2407426102', 'Raka Kurniawan',       'TMJ', 'TMJ-6A', 2024, 6),
        ('2407426103', 'Zahra Setiawan',       'TMJ', 'TMJ-6A', 2024, 6),
        -- TMJ-6B (3 mahasiswa)
        ('2407426201', 'Aditya Maulana',       'TMJ', 'TMJ-6B', 2024, 6),
        ('2407426202', 'Andi Dewi',            'TMJ', 'TMJ-6B', 2024, 6),
        ('2407426203', 'Bela Hidayat',         'TMJ', 'TMJ-6B', 2024, 6),
        -- TMJ-6C (3 mahasiswa)
        ('2407426301', 'Bagas Azzahra',        'TMJ', 'TMJ-6C', 2024, 6),
        ('2407426302', 'Cahyo Saputra',        'TMJ', 'TMJ-6C', 2024, 6),
        ('2407426303', 'Citra Nugroho',        'TMJ', 'TMJ-6C', 2024, 6),
        -- TMJ-7A (3 mahasiswa)
        ('2307427101', 'Daffa Permana',        'TMJ', 'TMJ-7A', 2023, 7),
        ('2307427102', 'Dina Putri',           'TMJ', 'TMJ-7A', 2023, 7),
        ('2307427103', 'Eko Rahmawati',        'TMJ', 'TMJ-7A', 2023, 7),
        -- TMJ-7B (3 mahasiswa)
        ('2307427201', 'Elsa Anggraini',       'TMJ', 'TMJ-7B', 2023, 7),
        ('2307427202', 'Fajar Firmansyah',     'TMJ', 'TMJ-7B', 2023, 7),
        ('2307427203', 'Farah Pratama',        'TMJ', 'TMJ-7B', 2023, 7),
        -- TMJ-7C (3 mahasiswa)
        ('2307427301', 'Galih Maharani',       'TMJ', 'TMJ-7C', 2023, 7),
        ('2307427302', 'Gita Pertiwi',         'TMJ', 'TMJ-7C', 2023, 7),
        ('2307427303', 'Hafiz Wijaya',         'TMJ', 'TMJ-7C', 2023, 7),
        -- TMJ-8A (3 mahasiswa)
        ('2307428101', 'Hana Kurniawan',       'TMJ', 'TMJ-8A', 2023, 8),
        ('2307428102', 'Ilham Setiawan',       'TMJ', 'TMJ-8A', 2023, 8),
        ('2307428103', 'Indah Lestari',        'TMJ', 'TMJ-8A', 2023, 8),
        -- TMJ-8B (3 mahasiswa)
        ('2307428201', 'Jihan Kusuma',         'TMJ', 'TMJ-8B', 2023, 8),
        ('2307428202', 'Kevin Ramadhan',       'TMJ', 'TMJ-8B', 2023, 8),
        ('2307428203', 'Larasati Maulana',     'TMJ', 'TMJ-8B', 2023, 8),
        -- TMJ-8C (3 mahasiswa)
        ('2307428301', 'Naufal Dewi',          'TMJ', 'TMJ-8C', 2023, 8),
        ('2307428302', 'Raka Hidayat',         'TMJ', 'TMJ-8C', 2023, 8),
        ('2307428303', 'Zahra Azzahra',        'TMJ', 'TMJ-8C', 2023, 8),
        -- RKS-1A (3 mahasiswa)
        ('2607441101', 'Aditya Putri',         'RKS', 'RKS-1A', 2026, 1),
        ('2607441102', 'Andi Rahmawati',       'RKS', 'RKS-1A', 2026, 1),
        ('2607441103', 'Bela Anggraini',       'RKS', 'RKS-1A', 2026, 1),
        -- RKS-1B (3 mahasiswa)
        ('2607441201', 'Bagas Firmansyah',     'RKS', 'RKS-1B', 2026, 1),
        ('2607441202', 'Cahyo Pratama',        'RKS', 'RKS-1B', 2026, 1),
        ('2607441203', 'Citra Maharani',       'RKS', 'RKS-1B', 2026, 1),
        -- RKS-1C (3 mahasiswa)
        ('2607441301', 'Daffa Pertiwi',        'RKS', 'RKS-1C', 2026, 1),
        ('2607441302', 'Dina Wijaya',          'RKS', 'RKS-1C', 2026, 1),
        ('2607441303', 'Eko Kurniawan',        'RKS', 'RKS-1C', 2026, 1),
        -- RKS-2A (3 mahasiswa)
        ('2607442101', 'Elsa Setiawan',        'RKS', 'RKS-2A', 2026, 2),
        ('2607442102', 'Fajar Lestari',        'RKS', 'RKS-2A', 2026, 2),
        ('2607442103', 'Farah Kusuma',         'RKS', 'RKS-2A', 2026, 2),
        -- RKS-2B (3 mahasiswa)
        ('2607442201', 'Galih Ramadhan',       'RKS', 'RKS-2B', 2026, 2),
        ('2607442202', 'Gita Maulana',         'RKS', 'RKS-2B', 2026, 2),
        ('2607442203', 'Hafiz Dewi',           'RKS', 'RKS-2B', 2026, 2),
        -- RKS-2C (3 mahasiswa)
        ('2607442301', 'Hana Hidayat',         'RKS', 'RKS-2C', 2026, 2),
        ('2607442302', 'Ilham Azzahra',        'RKS', 'RKS-2C', 2026, 2),
        ('2607442303', 'Indah Saputra',        'RKS', 'RKS-2C', 2026, 2),
        -- RKS-3A (3 mahasiswa)
        ('2507443101', 'Jihan Nugroho',        'RKS', 'RKS-3A', 2025, 3),
        ('2507443102', 'Kevin Permana',        'RKS', 'RKS-3A', 2025, 3),
        ('2507443103', 'Larasati Putri',       'RKS', 'RKS-3A', 2025, 3),
        -- RKS-3B (3 mahasiswa)
        ('2507443201', 'Naufal Rahmawati',     'RKS', 'RKS-3B', 2025, 3),
        ('2507443202', 'Raka Anggraini',       'RKS', 'RKS-3B', 2025, 3),
        ('2507443203', 'Zahra Firmansyah',     'RKS', 'RKS-3B', 2025, 3),
        -- RKS-3C (3 mahasiswa)
        ('2507443301', 'Aditya Wijaya',        'RKS', 'RKS-3C', 2025, 3),
        ('2507443302', 'Andi Kurniawan',       'RKS', 'RKS-3C', 2025, 3),
        ('2507443303', 'Bela Setiawan',        'RKS', 'RKS-3C', 2025, 3),
        -- RKS-4A (3 mahasiswa)
        ('2507444101', 'Bagas Lestari',        'RKS', 'RKS-4A', 2025, 4),
        ('2507444102', 'Cahyo Kusuma',         'RKS', 'RKS-4A', 2025, 4),
        ('2507444103', 'Citra Ramadhan',       'RKS', 'RKS-4A', 2025, 4),
        -- RKS-4B (3 mahasiswa)
        ('2507444201', 'Daffa Maulana',        'RKS', 'RKS-4B', 2025, 4),
        ('2507444202', 'Dina Dewi',            'RKS', 'RKS-4B', 2025, 4),
        ('2507444203', 'Eko Hidayat',          'RKS', 'RKS-4B', 2025, 4),
        -- RKS-4C (3 mahasiswa)
        ('2507444301', 'Elsa Azzahra',         'RKS', 'RKS-4C', 2025, 4),
        ('2507444302', 'Fajar Saputra',        'RKS', 'RKS-4C', 2025, 4),
        ('2507444303', 'Farah Nugroho',        'RKS', 'RKS-4C', 2025, 4),
        -- RKS-5A (3 mahasiswa)
        ('2407445101', 'Galih Permana',        'RKS', 'RKS-5A', 2024, 5),
        ('2407445102', 'Gita Putri',           'RKS', 'RKS-5A', 2024, 5),
        ('2407445103', 'Hafiz Rahmawati',      'RKS', 'RKS-5A', 2024, 5),
        -- RKS-5B (3 mahasiswa)
        ('2407445201', 'Hana Anggraini',       'RKS', 'RKS-5B', 2024, 5),
        ('2407445202', 'Ilham Firmansyah',     'RKS', 'RKS-5B', 2024, 5),
        ('2407445203', 'Indah Pratama',        'RKS', 'RKS-5B', 2024, 5),
        -- RKS-5C (3 mahasiswa)
        ('2407445301', 'Jihan Maharani',       'RKS', 'RKS-5C', 2024, 5),
        ('2407445302', 'Kevin Pertiwi',        'RKS', 'RKS-5C', 2024, 5),
        ('2407445303', 'Larasati Wijaya',      'RKS', 'RKS-5C', 2024, 5),
        -- RKS-6A (3 mahasiswa)
        ('2407446101', 'Naufal Kurniawan',     'RKS', 'RKS-6A', 2024, 6),
        ('2407446102', 'Raka Setiawan',        'RKS', 'RKS-6A', 2024, 6),
        ('2407446103', 'Zahra Lestari',        'RKS', 'RKS-6A', 2024, 6),
        -- RKS-6B (3 mahasiswa)
        ('2407446201', 'Aditya Dewi',          'RKS', 'RKS-6B', 2024, 6),
        ('2407446202', 'Andi Hidayat',         'RKS', 'RKS-6B', 2024, 6),
        ('2407446203', 'Bela Azzahra',         'RKS', 'RKS-6B', 2024, 6),
        -- RKS-6C (3 mahasiswa)
        ('2407446301', 'Bagas Saputra',        'RKS', 'RKS-6C', 2024, 6),
        ('2407446302', 'Cahyo Nugroho',        'RKS', 'RKS-6C', 2024, 6),
        ('2407446303', 'Citra Permana',        'RKS', 'RKS-6C', 2024, 6),
        -- RKS-7A (3 mahasiswa)
        ('2307447101', 'Daffa Putri',          'RKS', 'RKS-7A', 2023, 7),
        ('2307447102', 'Dina Rahmawati',       'RKS', 'RKS-7A', 2023, 7),
        ('2307447103', 'Eko Anggraini',        'RKS', 'RKS-7A', 2023, 7),
        -- RKS-7B (3 mahasiswa)
        ('2307447201', 'Elsa Firmansyah',      'RKS', 'RKS-7B', 2023, 7),
        ('2307447202', 'Fajar Pratama',        'RKS', 'RKS-7B', 2023, 7),
        ('2307447203', 'Farah Maharani',       'RKS', 'RKS-7B', 2023, 7),
        -- RKS-7C (3 mahasiswa)
        ('2307447301', 'Galih Pertiwi',        'RKS', 'RKS-7C', 2023, 7),
        ('2307447302', 'Gita Wijaya',          'RKS', 'RKS-7C', 2023, 7),
        ('2307447303', 'Hafiz Kurniawan',      'RKS', 'RKS-7C', 2023, 7),
        -- RKS-8A (3 mahasiswa)
        ('2307448101', 'Hana Setiawan',        'RKS', 'RKS-8A', 2023, 8),
        ('2307448102', 'Ilham Lestari',        'RKS', 'RKS-8A', 2023, 8),
        ('2307448103', 'Indah Kusuma',         'RKS', 'RKS-8A', 2023, 8),
        -- RKS-8B (3 mahasiswa)
        ('2307448201', 'Jihan Ramadhan',       'RKS', 'RKS-8B', 2023, 8),
        ('2307448202', 'Kevin Maulana',        'RKS', 'RKS-8B', 2023, 8),
        ('2307448203', 'Larasati Dewi',        'RKS', 'RKS-8B', 2023, 8),
        -- RKS-8C (3 mahasiswa)
        ('2307448301', 'Naufal Hidayat',       'RKS', 'RKS-8C', 2023, 8),
        ('2307448302', 'Raka Azzahra',         'RKS', 'RKS-8C', 2023, 8),
        ('2307448303', 'Zahra Saputra',        'RKS', 'RKS-8C', 2023, 8)
)
INSERT INTO mahasiswa (nim, nama_lengkap, id_prodi, nama_kelas_induk, id_kelas_induk, angkatan, semester_saat_ini, status_akademik)
SELECT
    r.nim,
    r.nama_lengkap,
    p.id_prodi,
    r.nama_kelas_induk,
    ki.id_kelas_induk,
    r.angkatan,
    r.semester_saat_ini,
    'Aktif'
FROM raw_mhs r
JOIN program_studi p ON p.kode_prodi = r.kode_prodi
JOIN kelas_induk ki ON ki.nama_kelas = r.nama_kelas_induk
ON CONFLICT (nim) DO NOTHING;

COMMIT;
