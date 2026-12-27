ALTER TABLE documentofinanceiro
    ADD COLUMN idparcelamento UUID,
    ADD COLUMN numeroparcela INTEGER,
    ADD COLUMN totalparcelas INTEGER;

ALTER TABLE documentofinanceiro
    ADD CONSTRAINT ck_documentofinanceiro_parcela CHECK (
        (
            idparcelamento IS NULL
            AND numeroparcela IS NULL
            AND totalparcelas IS NULL
        )
        OR (
            idparcelamento IS NOT NULL
            AND numeroparcela >= 1
            AND totalparcelas >= 2
            AND numeroparcela <= totalparcelas
        )
    );

CREATE INDEX ix_documentofinanceiro_parcelamento
    ON documentofinanceiro (usuarioid, idparcelamento)
    WHERE idparcelamento IS NOT NULL;
