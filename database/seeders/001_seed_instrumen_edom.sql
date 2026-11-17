-- =============================================================================
-- Mutu (EDOM) - Seed Data Awal (Program Studi, Semester Aktif, 27 Butir EDOM)
-- =============================================================================

BEGIN;

-- 1. Program Studi Jurusan TIK
INSERT INTO program_studi (kode_prodi, nama_prodi) VALUES
    ('TI', 'D4 Teknik Informatika'),
    ('TMJ', 'D4 Teknik Multimedia & Jaringan'),
    ('TMD', 'D4 Teknik Multimedia Digital'),
    ('RKS', 'D4 Rekayasa Keamanan Siber')
ON CONFLICT (kode_prodi) DO NOTHING;

-- 2. Semester Aktif
INSERT INTO semester (nama_semester, tanggal_mulai, tanggal_selesai, is_aktif) VALUES
    ('2026/2027 Ganjil', '2026-08-17', '2026-12-20', TRUE)
ON CONFLICT (nama_semester) DO NOTHING;

-- 3. 27 Butir Instrumen Evaluasi Dosen Oleh Mahasiswa (Resmi Kampus)
INSERT INTO pertanyaan_evaluasi (nomor_butir, kategori_kompetensi, teks_pertanyaan) VALUES
    -- A. Kompetensi Pedagogik (1 - 9)
    (1, 'Pedagogik', 'Kesiapan memberikan kuliah dan/atau praktek/praktikum'),
    (2, 'Pedagogik', 'Keteraturan dan ketertiban penyelenggaraan perkuliahan'),
    (3, 'Pedagogik', 'Kemampuan menghidupkan suasana kelas'),
    (4, 'Pedagogik', 'Kejelasan penyampaian materi dan jawaban terhadap pertanyaan di kelas'),
    (5, 'Pedagogik', 'Pemanfaatan media dan teknologi pembelajaran'),
    (6, 'Pedagogik', 'Keanekaragaman cara pengukuran/penilaian hasil belajar'),
    (7, 'Pedagogik', 'Pemberian umpan balik terhadap tugas/penilaian'),
    (8, 'Pedagogik', 'Kesesuaian materi ujian dan/atau tugas dengan tujuan mata kuliah'),
    (9, 'Pedagogik', 'Kesesuaian nilai yang diberikan dengan hasil belajar'),

    -- B. Kompetensi Profesional (10 - 17)
    (10, 'Profesional', 'Kemampuan menjelaskan pokok bahasan/topik secara tepat sesuai Garis-garis Besar Pengajaran (GBPP) dan Satuan Acara Pengajaran (SAP)'),
    (11, 'Profesional', 'Kemampuan memberi contoh relevan dari konsep yang diajarkan berdasarkan Program Studi'),
    (12, 'Profesional', 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan bidang/topik lain'),
    (13, 'Profesional', 'Kemampuan menjelaskan keterkaitan bidang/topik yang diajarkan dengan konteks kehidupan'),
    (14, 'Profesional', 'Penguasaan akan isu-isu mutakhir dalam bidang yang diajarkan (kemutakhiran bahan/referensi kuliah)'),
    (15, 'Profesional', 'Penggunaan hasil-hasil penelitian untuk meningkatkan kualitas perkuliahan'),
    (16, 'Profesional', 'Pelibatan mahasiswa dalam penelitian/kajian dan atau pengembangan/rekayasa/desain yang dilakukan dosen'),
    (17, 'Profesional', 'Kemampuan menggunakan beragam teknologi komunikasi'),

    -- C. Kompetensi Kepribadian (18 - 23)
    (18, 'Kepribadian', 'Kewibaan sebagai pribadi dosen'),
    (19, 'Kepribadian', 'Kearifan dalam mengambil keputusan'),
    (20, 'Kepribadian', 'Menjadi contoh dalam bersikap dan berperilaku'),
    (21, 'Kepribadian', 'Satu kata dan tindakan'),
    (22, 'Kepribadian', 'Kemampuan mengendalikan diri dalam berbagai situasi dan kondisi'),
    (23, 'Kepribadian', 'Adil dalam memperlakukan mahasiswa'),

    -- D. Kompetensi Sosial (24 - 27)
    (24, 'Sosial', 'Kemampuan menyampaikan pendapat'),
    (25, 'Sosial', 'Kemampuan menerima kritik, saran, dan pendapat dari mahasiswa'),
    (26, 'Sosial', 'Mengenal dengan baik mahasiswa yang mengikuti kuliahnya'),
    (27, 'Sosial', 'Toleransi terhadap keberagaman mahasiswa')
ON CONFLICT (nomor_butir) DO NOTHING;

-- 4. Akun Admin Awal (PBKDF2-HMAC-SHA256, 100.000 iterasi — kompatibel dengan Mutu.Security.PasswordHasher)
INSERT INTO users (username, password_hash, role, is_active) VALUES
    ('admin@jabodetabek.ac.id', 'PBKDF2$SHA256$100000$RI7yQERoRxpMVyUGHpB5Zw==$c4YyZFgIs5uIO5r7TPf/yDT2IKY+vIdYBWvaNYdDZaU=', 'admin', TRUE)
ON CONFLICT (username) DO NOTHING;

COMMIT;
