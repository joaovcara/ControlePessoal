DROP INDEX IF EXISTS ux_movimentacaoconta_fatura;

CREATE INDEX IF NOT EXISTS ix_movimentacaoconta_fatura
    ON movimentacaoconta (idfaturacartao)
    WHERE idfaturacartao IS NOT NULL;

UPDATE faturacartao
   SET valorpago = COALESCE((
           SELECT SUM(movimentacaoconta.valor)
             FROM movimentacaoconta
            WHERE movimentacaoconta.idfaturacartao = faturacartao.id
              AND movimentacaoconta.tipo = 'PagamentoFatura'
       ), 0)
 WHERE EXISTS (
           SELECT 1
             FROM movimentacaoconta
            WHERE movimentacaoconta.idfaturacartao = faturacartao.id
              AND movimentacaoconta.tipo = 'PagamentoFatura'
       );
