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
('Dzaky',  'Freelance', 4,  1, 1),
('Anton',  'Full Time', 6,  3, 2),
('Budi',   'Freelance', 3,  2, 2),
('Chris',  'Full Time', 8,  4, 3),
('Darsi',  'Full Time', 7,  2, 3),
('Enel',   'Full Time', 10, 5, 4),
('Fadli',  'Freelance', 4,  1, 4),
('Gon',    'Full Time', 12, 6, 5),
('Hayday', 'Full Time', 11, 3, 5);

CREATE OR REPLACE FUNCTION proyek_select()
RETURNS TABLE (
    _id_proyek   INT,
    _nama_proyek VARCHAR,
    _client      VARCHAR,
    _budget      BIGINT
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT id_proyek, nama_proyek, client, budget
    FROM proyek
    ORDER BY id_proyek;
END;
$$;

CREATE OR REPLACE FUNCTION developer_select()
RETURNS TABLE (
    _id_dev         INT,
    _nama_dev       VARCHAR,
    _status_kontrak VARCHAR,
    _fitur_selesai  INT,
    _jumlah_bug     INT,
    _id_proyek      INT,
    _nama_proyek    VARCHAR
)
LANGUAGE plpgsql AS $$
BEGIN
    RETURN QUERY
    SELECT d.id_dev, d.nama_dev, d.status_kontrak, d.fitur_selesai,
           d.jumlah_bug, d.id_proyek, p.nama_proyek
    FROM developer d
    LEFT JOIN proyek p ON p.id_proyek = d.id_proyek
    ORDER BY d.id_dev;
END;
$$;

CREATE OR REPLACE FUNCTION developer_insert(
    p_nama TEXT, p_status_kontrak TEXT, p_fitur_selesai INT, p_jumlah_bug INT, p_id_proyek INT
)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_id INT;
BEGIN
    INSERT INTO developer (nama_dev, status_kontrak, fitur_selesai, jumlah_bug, id_proyek)
    VALUES (p_nama, p_status_kontrak, p_fitur_selesai, p_jumlah_bug, p_id_proyek)
    RETURNING id_dev INTO v_id;
    RETURN v_id;
END;
$$;

CREATE OR REPLACE FUNCTION developer_update(
    p_id INT, p_nama TEXT, p_status_kontrak TEXT, p_fitur_selesai INT, p_jumlah_bug INT, p_id_proyek INT
)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_rows INT;
BEGIN
    UPDATE developer
    SET nama_dev       = p_nama,
        status_kontrak = p_status_kontrak,
        fitur_selesai  = p_fitur_selesai,
        jumlah_bug     = p_jumlah_bug,
        id_proyek      = p_id_proyek
    WHERE id_dev = p_id;
    GET DIAGNOSTICS v_rows = ROW_COUNT;
    RETURN v_rows;
END;
$$;

CREATE OR REPLACE FUNCTION developer_delete(p_id INT)
RETURNS INT
LANGUAGE plpgsql AS $$
DECLARE
    v_rows INT;
BEGIN
    DELETE FROM developer WHERE id_dev = p_id;
    GET DIAGNOSTICS v_rows = ROW_COUNT;
    RETURN v_rows;
END;
$$;
