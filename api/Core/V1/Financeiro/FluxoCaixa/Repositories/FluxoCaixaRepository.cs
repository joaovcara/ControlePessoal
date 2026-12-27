using Core.V1.Financeiro.FluxoCaixa.Interfaces.Repositories;
using Core.V1.Financeiro.FluxoCaixa.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Financeiro.FluxoCaixa.Repositories
{
    public class FluxoCaixaRepository : IFluxoCaixaRepository
    {
        private readonly string _connectionString;

        public FluxoCaixaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<IEnumerable<MovimentacaoContaModel>> GetMovimentosAsync(int usuarioId, DateTime inicio, DateTime fim, int? idConta)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT movimentacaoconta.Id,
                               movimentacaoconta.IdConta,
                               conta.Descricao AS DescricaoConta,
                               movimentacaoconta.Data,
                               movimentacaoconta.Valor,
                               movimentacaoconta.Tipo,
                               movimentacaoconta.Descricao,
                               movimentacaoconta.IdDocumentoFinanceiro,
                               movimentacaoconta.IdTransferenciaConta,
                               movimentacaoconta.UsuarioId,
                               CASE
                                   WHEN movimentacaoconta.Tipo IN ('Receita', 'AjusteEntrada', 'TransferenciaEntrada') THEN TRUE
                                   ELSE FALSE
                               END AS Entrada
                          FROM movimentacaoconta
                          INNER JOIN conta ON conta.Id = movimentacaoconta.IdConta
                         WHERE movimentacaoconta.UsuarioId = @UsuarioId
                           AND movimentacaoconta.Data >= @Inicio
                           AND movimentacaoconta.Data < @Fim";

            if (idConta.HasValue)
                sql += " AND movimentacaoconta.IdConta = @IdConta";

            sql += " ORDER BY movimentacaoconta.Data, movimentacaoconta.Id";

            return await db.QueryAsync<MovimentacaoContaModel>(sql, new
            {
                UsuarioId = usuarioId,
                Inicio = inicio,
                Fim = fim,
                IdConta = idConta
            });
        }

        public async Task<decimal> GetSaldoAnteriorAsync(int usuarioId, DateTime inicio, int? idConta)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);

            var sqlSaldoInicial = @"SELECT COALESCE(SUM(SaldoInicial), 0)
                                      FROM conta
                                     WHERE UsuarioId = @UsuarioId";
            var sqlMovimentos = @"SELECT COALESCE(SUM(
                                        CASE
                                            WHEN Tipo IN ('Receita', 'AjusteEntrada', 'TransferenciaEntrada') THEN Valor
                                            ELSE -Valor
                                        END
                                    ), 0)
                                   FROM movimentacaoconta
                                  WHERE UsuarioId = @UsuarioId
                                    AND Data < @Inicio";

            if (idConta.HasValue)
            {
                sqlSaldoInicial += " AND Id = @IdConta";
                sqlMovimentos += " AND IdConta = @IdConta";
            }

            var parametros = new { UsuarioId = usuarioId, Inicio = inicio, IdConta = idConta };
            var saldoInicial = await db.ExecuteScalarAsync<decimal>(sqlSaldoInicial, parametros);
            var movimentos = await db.ExecuteScalarAsync<decimal>(sqlMovimentos, parametros);
            return saldoInicial + movimentos;
        }

        public async Task<int> AddAjusteAsync(AjusteContaRequest ajuste)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO movimentacaoconta
                            (IdConta, Data, Valor, Tipo, Descricao, UsuarioId)
                        VALUES
                            (@IdConta, @Data, @Valor, @Tipo, @Descricao, @UsuarioId)
                        RETURNING Id";
            return await db.ExecuteScalarAsync<int>(sql, ajuste);
        }

        public async Task<MovimentacaoContaModel?> GetAjusteByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT *
                          FROM movimentacaoconta
                         WHERE Id = @Id
                           AND UsuarioId = @UsuarioId
                           AND Tipo IN ('AjusteEntrada', 'AjusteSaida')";
            return await db.QueryFirstOrDefaultAsync<MovimentacaoContaModel>(sql, new { Id = id, UsuarioId = usuarioId });
        }

        public async Task<int> DeleteAjusteAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"DELETE FROM movimentacaoconta
                         WHERE Id = @Id
                           AND UsuarioId = @UsuarioId
                           AND Tipo IN ('AjusteEntrada', 'AjusteSaida')";
            return await db.ExecuteAsync(sql, new { Id = id, UsuarioId = usuarioId });
        }

        public async Task<int> AddTransferenciaAsync(TransferenciaContaRequest transferencia)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var sqlTransferencia = @"INSERT INTO transferenciaconta
                                            (IdContaOrigem, IdContaDestino, Data, Valor, Descricao, UsuarioId)
                                         VALUES
                                            (@IdContaOrigem, @IdContaDestino, @Data, @Valor, @Descricao, @UsuarioId)
                                         RETURNING Id";
                var idTransferencia = await db.ExecuteScalarAsync<int>(sqlTransferencia, transferencia, transaction);

                var sqlMovimento = @"INSERT INTO movimentacaoconta
                                        (IdConta, Data, Valor, Tipo, Descricao, IdTransferenciaConta, UsuarioId)
                                     VALUES
                                        (@IdConta, @Data, @Valor, @Tipo, @Descricao, @IdTransferenciaConta, @UsuarioId)";

                await db.ExecuteAsync(sqlMovimento, new
                {
                    IdConta = transferencia.IdContaOrigem,
                    transferencia.Data,
                    transferencia.Valor,
                    Tipo = "TransferenciaSaida",
                    transferencia.Descricao,
                    IdTransferenciaConta = idTransferencia,
                    transferencia.UsuarioId
                }, transaction);

                await db.ExecuteAsync(sqlMovimento, new
                {
                    IdConta = transferencia.IdContaDestino,
                    transferencia.Data,
                    transferencia.Valor,
                    Tipo = "TransferenciaEntrada",
                    transferencia.Descricao,
                    IdTransferenciaConta = idTransferencia,
                    transferencia.UsuarioId
                }, transaction);

                await transaction.CommitAsync();
                return idTransferencia;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> DeleteTransferenciaAsync(int id, int usuarioId)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"DELETE FROM movimentacaoconta
                       WHERE IdTransferenciaConta = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var afetados = await db.ExecuteAsync(
                    @"DELETE FROM transferenciaconta
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                await transaction.CommitAsync();
                return afetados;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> TransferenciaPertenceAoUsuarioAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM transferenciaconta
                             WHERE Id = @Id
                               AND UsuarioId = @UsuarioId
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { Id = id, UsuarioId = usuarioId });
        }

        public async Task AddMovimentacaoDocumentoAsync(MovimentacaoContaModel movimentacao)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO movimentacaoconta
                            (IdConta, Data, Valor, Tipo, Descricao, IdDocumentoFinanceiro, UsuarioId)
                        VALUES
                            (@IdConta, @Data, @Valor, @Tipo, @Descricao, @IdDocumentoFinanceiro, @UsuarioId)";
            await db.ExecuteAsync(sql, movimentacao);
        }

        public async Task UpdateMovimentacaoDocumentoAsync(int idDocumentoFinanceiro, int usuarioId, DateTime data, decimal valor, string descricao)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"UPDATE movimentacaoconta
                           SET Data = @Data,
                               Valor = @Valor,
                               Descricao = @Descricao
                         WHERE IdDocumentoFinanceiro = @IdDocumentoFinanceiro
                           AND UsuarioId = @UsuarioId";
            await db.ExecuteAsync(sql, new
            {
                IdDocumentoFinanceiro = idDocumentoFinanceiro,
                UsuarioId = usuarioId,
                Data = data,
                Valor = valor,
                Descricao = descricao
            });
        }

        public async Task DeleteMovimentacaoDocumentoAsync(int idDocumentoFinanceiro, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"DELETE FROM movimentacaoconta
                         WHERE IdDocumentoFinanceiro = @IdDocumentoFinanceiro
                           AND UsuarioId = @UsuarioId";
            await db.ExecuteAsync(sql, new { IdDocumentoFinanceiro = idDocumentoFinanceiro, UsuarioId = usuarioId });
        }

        public async Task<bool> ContaPossuiVinculoAsync(int idConta, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1 FROM movimentacaoconta
                             WHERE IdConta = @IdConta AND UsuarioId = @UsuarioId
                        ) OR EXISTS (
                            SELECT 1 FROM documentofinanceiro
                             WHERE IdConta = @IdConta AND UsuarioId = @UsuarioId
                        ) OR EXISTS (
                            SELECT 1 FROM transferenciaconta
                             WHERE UsuarioId = @UsuarioId
                               AND (IdContaOrigem = @IdConta OR IdContaDestino = @IdConta)
                        ) OR EXISTS (
                            SELECT 1 FROM cartaocredito
                             WHERE IdContaPagamento = @IdConta AND UsuarioId = @UsuarioId
                        ) OR EXISTS (
                            SELECT 1 FROM faturacartao
                             WHERE IdConta = @IdConta AND UsuarioId = @UsuarioId
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { IdConta = idConta, UsuarioId = usuarioId });
        }
    }
}
