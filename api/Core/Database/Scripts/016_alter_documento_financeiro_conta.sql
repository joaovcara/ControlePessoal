ALTER TABLE documentofinanceiro
    ADD COLUMN idconta INTEGER;

ALTER TABLE documentofinanceiro
    ADD CONSTRAINT fk_documentofinanceiro_conta
        FOREIGN KEY (idconta) REFERENCES conta (id);
