ALTER TABLE movimentacaoconta
    ADD COLUMN idfaturacartao INTEGER;

ALTER TABLE movimentacaoconta
    ADD CONSTRAINT fk_movimentacaoconta_fatura
        FOREIGN KEY (idfaturacartao) REFERENCES faturacartao (id);

ALTER TABLE movimentacaoconta
    DROP CONSTRAINT ck_movimentacaoconta_tipo;

ALTER TABLE movimentacaoconta
    ADD CONSTRAINT ck_movimentacaoconta_tipo CHECK (
        tipo IN (
            'Receita',
            'Despesa',
            'AjusteEntrada',
            'AjusteSaida',
            'TransferenciaEntrada',
            'TransferenciaSaida',
            'PagamentoFatura'
        )
    );

CREATE UNIQUE INDEX ux_movimentacaoconta_fatura
    ON movimentacaoconta (idfaturacartao)
    WHERE idfaturacartao IS NOT NULL;
