INSERT INTO banco (codigo, descricao, cor)
SELECT 413, '413 - BANCO BV S.A.', '#0A3D8F'
WHERE NOT EXISTS (
    SELECT 1
    FROM banco
    WHERE codigo = 413
);
