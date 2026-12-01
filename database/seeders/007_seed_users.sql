-- =============================================================================
-- Mutu (EDOM) - Seeder 007: Akun Pengguna (users) untuk Dosen & Mahasiswa
-- Prasyarat: 005_seed_dosen.sql, 006_seed_mahasiswa.sql
-- Format hash sesuai Mutu\Security\PasswordHasher.vb (PBKDF2-HMAC-SHA256):
--   - Dosen     : Dosen#123
--   - Mahasiswa : Mahasiswa#123
-- =============================================================================

BEGIN;

-- 1. Buat akun user untuk semua Dosen yang belum memiliki akun
INSERT INTO users (username, password_hash, role, is_active)
SELECT
    d.nip,
    'PBKDF2$SHA256$100000$NkzhMhbjvniJEGlGu5tp3g==$jykXJAzMJ9Att66QBa75W6dszCQg7VeJ+hB//eEXyOU=',
    'dosen',
    TRUE
FROM dosen d
ON CONFLICT (username) DO UPDATE
    SET password_hash = EXCLUDED.password_hash;

-- 2. Hubungkan dosen.id_user ke users.id_user
UPDATE dosen d
SET id_user = u.id_user
FROM users u
WHERE u.username = d.nip
  AND u.role = 'dosen'
  AND d.id_user IS NULL;

-- 3. Buat akun user untuk semua Mahasiswa yang belum memiliki akun
INSERT INTO users (username, password_hash, role, is_active)
SELECT
    m.nim,
    'PBKDF2$SHA256$100000$HN/waJkT48PJmcBlorvP5g==$KRl0HZ0llIINZ/Ishx90ziDyTLWYJ4fRMggDbVCuxlM=',
    'mahasiswa',
    TRUE
FROM mahasiswa m
ON CONFLICT (username) DO UPDATE
    SET password_hash = EXCLUDED.password_hash;

-- 4. Hubungkan mahasiswa.id_user ke users.id_user
UPDATE mahasiswa m
SET id_user = u.id_user
FROM users u
WHERE u.username = m.nim
  AND u.role = 'mahasiswa'
  AND m.id_user IS NULL;

COMMIT;
