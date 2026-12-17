DROP TABLE IF EXISTS developer CASCADE;
DROP TABLE IF EXISTS proyek CASCADE;

CREATE TABLE proyek (
    id_proyek   SERIAL PRIMARY KEY,
    nama_proyek VARCHAR(100) NOT NULL,
    client      VARCHAR(100) NOT NULL,
    budget      BIGINT NOT NULL CHECK (budget >= 0)
);

CREATE TABLE developer (
    id_dev         SERIAL PRIMARY KEY,
    nama_dev       VARCHAR(100) NOT NULL,
    status_kontrak VARCHAR(20) NOT NULL CHECK (status_kontrak IN ('Full Time', 'Freelance')),
    fitur_selesai  INT NOT NULL DEFAULT 0 CHECK (fitur_selesai >= 0),
    jumlah_bug     INT NOT NULL DEFAULT 0 CHECK (jumlah_bug >= 0),
    id_proyek      INT REFERENCES proyek (id_proyek) ON UPDATE CASCADE ON DELETE SET NULL
);

INSERT INTO proyek (nama_proyek, client, budget) VALUES
('Web Company Profile', 'CV Sejahtera',        8000000),
('Sistem Parkir QR',    'Dinas Perhubungan',   15000000),
('IoT Agriculture App', 'Tani Maju Indonesia', 25000000),
('E-Commerce Startup',  'PT Maju Mundur',      100000000),
('AI Fraud Detection',  'Unicorn Fintech',     150000000);

INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek) VALUES
('Nopal',  'Full Time', 5,  2, 1),
('Dzaky',  'Full Time', 4,  1, 1),
('Anton',  'Full Time', 6,  3, 2),
('Budi',   'Freelance', 3,  0, 2),
('Chris',  'Full Time', 8,  4, 3),
('Darsi',  'Full Time', 7,  2, 3),
('Enel',   'Full Time', 10, 5, 4),
('Fadli',  'Freelance', 4,  1, 4),
('Gon',    'Full Time', 12, 6, 5),
('Hayday', 'Full Time', 11, 3, 5);
