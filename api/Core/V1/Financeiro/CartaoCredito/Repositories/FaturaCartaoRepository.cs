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

        private const string SqlValorPago = @"COALESCE((
                               SELECT SUM(movimentacaoconta.Valor)
                                 FROM movimentacaoconta
                                WHERE movimentacaoconta.IdFaturaCartao = faturacartao.Id
                                  AND movimentacaoconta.UsuarioId = faturacartao.UsuarioId
                                  AND movimentacaoconta.Tipo = 'PagamentoFatura'
                           ), 0)";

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
            var sql = $@"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               faturacartao.IdConta,
                               conta.Descricao AS DescricaoConta,
                               {SqlValorPago} AS ValorPago,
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
            var sql = $@"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               faturacartao.IdConta,
                               conta.Descricao AS DescricaoConta,
                               {SqlValorPago} AS ValorPago,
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

        public async Task<IEnumerable<FaturaCartaoPagamentoModel>> GetPagamentosAsync(int idFatura, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT movimentacaoconta.Id,
                               movimentacaoconta.Data,
                               movimentacaoconta.Valor,
                               movimentacaoconta.IdConta,
                               conta.Descricao AS DescricaoConta
                          FROM movimentacaoconta
                          INNER JOIN conta ON conta.Id = movimentacaoconta.IdConta
                         WHERE movimentacaoconta.IdFaturaCartao = @IdFatura
                           AND movimentacaoconta.UsuarioId = @UsuarioId
                           AND movimentacaoconta.Tipo = 'PagamentoFatura'
                         ORDER BY movimentacaoconta.Data, movimentacaoconta.Id";

            return await db.QueryAsync<FaturaCartaoPagamentoModel>(sql, new { IdFatura = idFatura, UsuarioId = usuarioId });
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

        public async Task<decimal> GetValorPagoAsync(int idFatura, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT COALESCE(SUM(Valor), 0)
                          FROM movimentacaoconta
                         WHERE IdFaturaCartao = @IdFatura
                           AND UsuarioId = @UsuarioId
                           AND Tipo = 'PagamentoFatura'";
            return await db.ExecuteScalarAsync<decimal>(sql, new { IdFatura = idFatura, UsuarioId = usuarioId });
        }

        public async Task PagarAsync(int id, int usuarioId, DateTime dataPagamento, int idConta, decimal valor, string descricao)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var faturaId = await db.ExecuteScalarAsync<int?>(
                    @"SELECT Id
                        FROM faturacartao
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId
                       FOR UPDATE",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                if (faturaId == null)
                    throw new KeyNotFoundException("Fatura não encontrada.");

                var valorTotal = await db.ExecuteScalarAsync<decimal>(
                    @"SELECT COALESCE(SUM(Valor), 0)
                        FROM parcelacartao
                       WHERE IdFatura = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var valorPago = await db.ExecuteScalarAsync<decimal>(
                    @"SELECT COALESCE(SUM(Valor), 0)
                        FROM movimentacaoconta
                       WHERE IdFaturaCartao = @Id
                         AND UsuarioId = @UsuarioId
                         AND Tipo = 'PagamentoFatura'",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var saldoAberto = valorTotal - valorPago;
                if (saldoAberto <= 0)
                    throw new InvalidOperationException("Não há saldo em aberto nesta fatura.");

                if (valor > saldoAberto)
                    throw new InvalidOperationException("O valor do pagamento não pode ser maior que o saldo em aberto.");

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

                var novoValorPago = valorPago + valor;
                var liquidada = novoValorPago >= valorTotal;
                await db.ExecuteAsync(
                    @"UPDATE faturacartao
                         SET ValorPago = @ValorPago,
                             DataPagamento = @DataPagamento,
                             IdConta = @IdConta
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId",
                    new
                    {
                        Id = id,
                        UsuarioId = usuarioId,
                        ValorPago = novoValorPago,
                        DataPagamento = liquidada ? dataPagamento : (DateTime?)null,
                        IdConta = liquidada ? idConta : (int?)null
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

        public async Task EstornarPagamentoAsync(int idFatura, int idMovimento, int usuarioId)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var faturaId = await db.ExecuteScalarAsync<int?>(
                    @"SELECT Id
                        FROM faturacartao
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId
                       FOR UPDATE",
                    new { Id = idFatura, UsuarioId = usuarioId },
                    transaction);

                if (faturaId == null)
                    throw new KeyNotFoundException("Fatura não encontrada.");

                var removidos = await db.ExecuteAsync(
                    @"DELETE FROM movimentacaoconta
                       WHERE Id = @IdMovimento
                         AND IdFaturaCartao = @IdFatura
                         AND UsuarioId = @UsuarioId
                         AND Tipo = 'PagamentoFatura'",
                    new { IdMovimento = idMovimento, IdFatura = idFatura, UsuarioId = usuarioId },
                    transaction);

                if (removidos == 0)
                    throw new KeyNotFoundException("Pagamento não encontrado.");

                var valorTotal = await db.ExecuteScalarAsync<decimal>(
                    @"SELECT COALESCE(SUM(Valor), 0)
                        FROM parcelacartao
                       WHERE IdFatura = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = idFatura, UsuarioId = usuarioId },
                    transaction);

                var ultimoPagamento = await db.QueryFirstOrDefaultAsync<FaturaCartaoPagamentoModel>(
                    @"SELECT movimentacaoconta.Id,
                             movimentacaoconta.Data,
                             movimentacaoconta.Valor,
                             movimentacaoconta.IdConta
                        FROM movimentacaoconta
                       WHERE movimentacaoconta.IdFaturaCartao = @IdFatura
                         AND movimentacaoconta.UsuarioId = @UsuarioId
                         AND movimentacaoconta.Tipo = 'PagamentoFatura'
                       ORDER BY movimentacaoconta.Data DESC, movimentacaoconta.Id DESC
                       LIMIT 1",
                    new { IdFatura = idFatura, UsuarioId = usuarioId },
                    transaction);

                var valorPago = await db.ExecuteScalarAsync<decimal>(
                    @"SELECT COALESCE(SUM(Valor), 0)
                        FROM movimentacaoconta
                       WHERE IdFaturaCartao = @Id
                         AND UsuarioId = @UsuarioId
                         AND Tipo = 'PagamentoFatura'",
                    new { Id = idFatura, UsuarioId = usuarioId },
                    transaction);

                var liquidada = valorPago > 0 && valorPago >= valorTotal && ultimoPagamento != null;
                await db.ExecuteAsync(
                    @"UPDATE faturacartao
                         SET ValorPago = @ValorPago,
                             DataPagamento = @DataPagamento,
                             IdConta = @IdConta
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId",
                    new
                    {
                        Id = idFatura,
                        UsuarioId = usuarioId,
                        ValorPago = valorPago,
                        DataPagamento = liquidada ? ultimoPagamento!.Data : (DateTime?)null,
                        IdConta = liquidada ? ultimoPagamento!.IdConta : (int?)null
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

        public async Task<IEnumerable<FaturaCartaoResumoModel>> GetResumoPorCompetenciaAsync(int usuarioId, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"SELECT faturacartao.Id,
                               faturacartao.IdCartao,
                               cartaocredito.Descricao AS DescricaoCartao,
                               faturacartao.Competencia,
                               faturacartao.DataFechamento,
                               faturacartao.DataVencimento,
                               faturacartao.DataPagamento,
                               COALESCE(SUM(parcelacartao.Valor), 0) AS ValorTotal,
                               {SqlValorPago} AS ValorPago
                          FROM faturacartao
                          INNER JOIN cartaocredito ON cartaocredito.Id = faturacartao.IdCartao
                          LEFT JOIN parcelacartao ON parcelacartao.IdFatura = faturacartao.Id
                         WHERE faturacartao.UsuarioId = @UsuarioId
                           AND faturacartao.Competencia = @Competencia
                         GROUP BY faturacartao.Id, faturacartao.IdCartao, cartaocredito.Descricao,
                                  faturacartao.Competencia, faturacartao.DataFechamento, faturacartao.DataVencimento,
                                  faturacartao.DataPagamento, faturacartao.UsuarioId
                         HAVING COALESCE(SUM(parcelacartao.Valor), 0) > 0
                             OR {SqlValorPago} > 0
                         ORDER BY faturacartao.DataVencimento, cartaocredito.Descricao";

            var faturas = (await db.QueryAsync<FaturaCartaoResumoModel>(sql, new
            {
                UsuarioId = usuarioId,
                Competencia = CartaoCiclo.NormalizarCompetencia(competencia)
            })).ToList();

            foreach (var fatura in faturas)
            {
                fatura.SaldoAberto = Math.Max(0, fatura.ValorTotal - fatura.ValorPago);
                fatura.Status = CalcularStatus(fatura.DataFechamento, fatura.SaldoAberto, fatura.ValorTotal, fatura.ValorPago, DateTime.Today);
            }

            return faturas;
        }

        public async Task ExcluirFaturasSemParcelasAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"DELETE FROM faturacartao
                         WHERE IdCartao = @IdCartao
                           AND UsuarioId = @UsuarioId
                           AND NOT EXISTS (
                               SELECT 1
                                 FROM parcelacartao
                                WHERE parcelacartao.IdFatura = faturacartao.Id
                           )
                           AND NOT EXISTS (
                               SELECT 1
                                 FROM movimentacaoconta
                                WHERE movimentacaoconta.IdFaturaCartao = faturacartao.Id
                                  AND movimentacaoconta.Tipo = 'PagamentoFatura'
                           )";
            await db.ExecuteAsync(sql, new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public static bool EstaFechada(DateTime dataFechamento, DateTime hoje)
        {
            return hoje.Date > dataFechamento.Date;
        }

        public static string CalcularStatus(DateTime dataFechamento, decimal saldoAberto, decimal valorTotal, decimal valorPago, DateTime hoje)
        {
            if (hoje.Date <= dataFechamento.Date)
                return "Aberta";

            if (saldoAberto > 0)
                return "Fechada";

            if (valorTotal > 0 || valorPago > 0)
                return "Paga";

            return "Fechada";
        }
    }
}
