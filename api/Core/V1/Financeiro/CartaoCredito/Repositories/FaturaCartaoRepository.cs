using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Financeiro.CartaoCredito.Repositories
{
    public class FaturaCartaoRepository : IFaturaCartaoRepository
    {
        private readonly string _connectionString;

        public FaturaCartaoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<FaturaCartaoModel> GarantirFaturaAsync(int idCartao, int usuarioId, DateTime competencia, DateTime dataFechamento, DateTime dataVencimento)
        {
            var existente = await GetByCartaoCompetenciaAsync(idCartao, usuarioId, competencia);
            if (existente != null)
                return existente;

            using IDbConnection db = new NpgsqlConnection(_connectionString);
            try
            {
                var sql = @"INSERT INTO faturacartao
                                (IdCartao, Competencia, DataFechamento, DataVencimento, UsuarioId)
                             VALUES
                                (@IdCartao, @Competencia, @DataFechamento, @DataVencimento, @UsuarioId)
                             RETURNING Id";
                await db.ExecuteScalarAsync<int>(sql, new
                {
                    IdCartao = idCartao,
                    Competencia = CartaoCiclo.NormalizarCompetencia(competencia),
                    DataFechamento = dataFechamento.Date,
                    DataVencimento = dataVencimento.Date,
                    UsuarioId = usuarioId
                });
            }
            catch (PostgresException ex) when (ex.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                // Outra requisição criou a mesma fatura.
            }

            var fatura = await GetByCartaoCompetenciaAsync(idCartao, usuarioId, competencia);
            if (fatura == null)
                throw new InvalidOperationException("Não foi possível obter a fatura do cartão.");

            return fatura;
        }

        public async Task<FaturaCartaoModel?> GetByCartaoCompetenciaAsync(int idCartao, int usuarioId, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               faturacartao.IdConta,
                               conta.Descricao AS DescricaoConta,
                               faturacartao.ValorPago,
                               faturacartao.UsuarioId,
                               cartaocredito.Limite,
                               cartaocredito.IdContaPagamento
                          FROM faturacartao
                          INNER JOIN cartaocredito ON cartaocredito.Id = faturacartao.IdCartao
                          LEFT JOIN conta ON conta.Id = faturacartao.IdConta
                         WHERE faturacartao.IdCartao = @IdCartao
                           AND faturacartao.UsuarioId = @UsuarioId
                           AND faturacartao.Competencia = @Competencia";

            return await db.QueryFirstOrDefaultAsync<FaturaCartaoModel>(sql, new
            {
                IdCartao = idCartao,
                UsuarioId = usuarioId,
                Competencia = CartaoCiclo.NormalizarCompetencia(competencia)
            });
        }

        public async Task<FaturaCartaoModel> GetByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               faturacartao.IdConta,
                               conta.Descricao AS DescricaoConta,
                               faturacartao.ValorPago,
                               faturacartao.UsuarioId,
                               cartaocredito.Limite,
                               cartaocredito.IdContaPagamento
                          FROM faturacartao
                          INNER JOIN cartaocredito ON cartaocredito.Id = faturacartao.IdCartao
                          LEFT JOIN conta ON conta.Id = faturacartao.IdConta
                         WHERE faturacartao.Id = @Id
                           AND faturacartao.UsuarioId = @UsuarioId";

            var fatura = await db.QueryFirstOrDefaultAsync<FaturaCartaoModel>(sql, new { Id = id, UsuarioId = usuarioId });
            if (fatura == null)
                throw new KeyNotFoundException("Fatura não encontrada.");

            return fatura;
        }

        public async Task<IEnumerable<FaturaCartaoItemModel>> GetItensAsync(int idFatura, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT parcelacartao.Id AS IdParcela,
                               compracartao.Id AS IdCompra,
                               compracartao.DataCompra,
                               CASE
                                   WHEN parcelacartao.TotalParcelas > 1
                                       THEN compracartao.Descricao || ' ' || parcelacartao.NumeroParcela || '/' || parcelacartao.TotalParcelas
                                   ELSE compracartao.Descricao
                               END AS Descricao,
                               compracartao.IdCategoria,
                               categoria.Descricao AS DescricaoCategoria,
                               categoria.Cor AS CorCategoria,
                               categoria.Icone AS IconeCategoria,
                               parcelacartao.NumeroParcela,
                               parcelacartao.TotalParcelas,
                               parcelacartao.Valor,
                               compracartao.ValorTotal AS ValorTotalCompra,
                               compracartao.QuantidadeParcelas,
                               compracartao.IdCobrancaRecorrente
                          FROM parcelacartao
                          INNER JOIN compracartao ON compracartao.Id = parcelacartao.IdCompra
                          LEFT JOIN categoria ON categoria.Id = compracartao.IdCategoria
                         WHERE parcelacartao.IdFatura = @IdFatura
                           AND parcelacartao.UsuarioId = @UsuarioId
                         ORDER BY compracartao.DataCompra, parcelacartao.Id";

            return await db.QueryAsync<FaturaCartaoItemModel>(sql, new { IdFatura = idFatura, UsuarioId = usuarioId });
        }

        public async Task<decimal> GetValorTotalAsync(int idFatura, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT COALESCE(SUM(Valor), 0)
                          FROM parcelacartao
                         WHERE IdFatura = @IdFatura
                           AND UsuarioId = @UsuarioId";
            return await db.ExecuteScalarAsync<decimal>(sql, new { IdFatura = idFatura, UsuarioId = usuarioId });
        }

        public async Task PagarAsync(int id, int usuarioId, DateTime dataPagamento, int idConta, decimal valor, string descricao)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var atualizados = await db.ExecuteAsync(
                    @"UPDATE faturacartao
                         SET DataPagamento = @DataPagamento,
                             IdConta = @IdConta,
                             ValorPago = @ValorPago
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId
                         AND DataPagamento IS NULL",
                    new
                    {
                        Id = id,
                        UsuarioId = usuarioId,
                        DataPagamento = dataPagamento,
                        IdConta = idConta,
                        ValorPago = valor
                    },
                    transaction);

                if (atualizados == 0)
                    throw new InvalidOperationException("Esta fatura já foi paga ou não foi encontrada.");

                await db.ExecuteAsync(
                    @"INSERT INTO movimentacaoconta
                        (IdConta, Data, Valor, Tipo, Descricao, IdFaturaCartao, UsuarioId)
                      VALUES
                        (@IdConta, @Data, @Valor, @Tipo, @Descricao, @IdFaturaCartao, @UsuarioId)",
                    new
                    {
                        IdConta = idConta,
                        Data = dataPagamento,
                        Valor = valor,
                        Tipo = "PagamentoFatura",
                        Descricao = descricao,
                        IdFaturaCartao = id,
                        UsuarioId = usuarioId
                    },
                    transaction);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ReabrirAsync(int id, int usuarioId)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"DELETE FROM movimentacaoconta
                       WHERE IdFaturaCartao = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var atualizados = await db.ExecuteAsync(
                    @"UPDATE faturacartao
                         SET DataPagamento = NULL,
                             IdConta = NULL,
                             ValorPago = NULL
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                if (atualizados == 0)
                    throw new KeyNotFoundException("Fatura não encontrada.");

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<IEnumerable<FaturaCartaoResumoModel>> GetResumoPorCompetenciaAsync(int usuarioId, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               COALESCE(SUM(parcelacartao.Valor), 0) AS ValorTotal
                          FROM faturacartao
                          INNER JOIN cartaocredito ON cartaocredito.Id = faturacartao.IdCartao
                          LEFT JOIN parcelacartao ON parcelacartao.IdFatura = faturacartao.Id
                         WHERE faturacartao.UsuarioId = @UsuarioId
                           AND faturacartao.Competencia = @Competencia
                         GROUP BY faturacartao.Id, faturacartao.IdCartao, cartaocredito.Descricao,
                                  faturacartao.Competencia, faturacartao.DataFechamento, faturacartao.DataVencimento, faturacartao.DataPagamento
                         HAVING COALESCE(SUM(parcelacartao.Valor), 0) > 0
                             OR faturacartao.DataPagamento IS NOT NULL
                         ORDER BY faturacartao.DataVencimento, cartaocredito.Descricao";

            var faturas = (await db.QueryAsync<FaturaCartaoResumoModel>(sql, new
            {
                UsuarioId = usuarioId,
                Competencia = CartaoCiclo.NormalizarCompetencia(competencia)
            })).ToList();

            foreach (var fatura in faturas)
                fatura.Status = CalcularStatus(fatura.DataPagamento, fatura.DataFechamento, DateTime.Today);

            return faturas;
        }

        public async Task ExcluirFaturasSemParcelasAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"DELETE FROM faturacartao
                         WHERE IdCartao = @IdCartao
                           AND UsuarioId = @UsuarioId
                           AND DataPagamento IS NULL
                           AND NOT EXISTS (
                               SELECT 1
                                 FROM parcelacartao
                                WHERE parcelacartao.IdFatura = faturacartao.Id
                           )";
            await db.ExecuteAsync(sql, new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public static string CalcularStatus(DateTime? dataPagamento, DateTime dataFechamento, DateTime hoje)
        {
            if (dataPagamento.HasValue)
                return "Paga";

            return hoje.Date > dataFechamento.Date ? "Fechada" : "Aberta";
        }
    }
}
