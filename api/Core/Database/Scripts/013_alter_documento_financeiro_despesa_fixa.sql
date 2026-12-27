ALTER TABLE documentofinanceiro
    ADD COLUMN iddespesafixa INTEGER,
    ADD COLUMN competencia DATE,
    ADD COLUMN ajustadomanualmente BOOLEAN NOT NULL DEFAULT FALSE;

ALTER TABLE documentofinanceiro
    ADD CONSTRAINT fk_documentofinanceiro_despesafixa
        FOREIGN KEY (iddespesafixa) REFERENCES despesafixa (id);

CREATE UNIQUE INDEX ux_documentofinanceiro_despesafixa_competencia
    ON documentofinanceiro (usuarioid, iddespesafixa, competencia)
    WHERE iddespesafixa IS NOT NULL;
