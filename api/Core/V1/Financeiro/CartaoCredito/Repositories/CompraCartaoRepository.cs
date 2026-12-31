using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Financeiro.CartaoCredito.Repositories
{
    public class CompraCartaoRepository : ICompraCartaoRepository
    {
        private readonly string _connectionString;

        public CompraCartaoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(CompraCartaoModel compra, IEnumerable<ParcelaCartaoModel> parcelas)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var idCompra = await db.ExecuteScalarAsync<int>(
                    @"INSERT INTO compracartao
                        (IdCartao, Descricao, IdCategoria, DataCompra, ValorTotal, QuantidadeParcelas, UsuarioId, IdCobrancaRecorrente, Competencia)
                      VALUES
                        (@IdCartao, @Descricao, @IdCategoria, @DataCompra, @ValorTotal, @QuantidadeParcelas, @UsuarioId, @IdCobrancaRecorrente, @Competencia)
                      RETURNING Id",
                    compra,
                    transaction);

                await InserirParcelasAsync(db, transaction, idCompra, compra.UsuarioId, parcelas);
                await transaction.CommitAsync();
                return idCompra;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task UpdateAsync(int id, CompraCartaoModel compra, IEnumerable<ParcelaCartaoModel> parcelas)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var atualizados = await db.ExecuteAsync(
                    @"UPDATE compracartao
                         SET Descricao = @Descricao,
                             IdCategoria = @IdCategoria,
                             DataCompra = @DataCompra,
                             ValorTotal = @ValorTotal,
                             QuantidadeParcelas = @QuantidadeParcelas
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId
                         AND IdCartao = @IdCartao",
                    new
                    {
                        compra.Descricao,
                        compra.IdCategoria,
                        compra.DataCompra,
                        compra.ValorTotal,
                        compra.QuantidadeParcelas,
                        compra.UsuarioId,
                        compra.IdCartao,
                        Id = id
                    },
                    transaction);

                if (atualizados == 0)
                    throw new KeyNotFoundException("Compra não encontrada.");

                await db.ExecuteAsync(
                    @"DELETE FROM parcelacartao
                       WHERE IdCompra = @IdCompra
                         AND UsuarioId = @UsuarioId",
                    new { IdCompra = id, UsuarioId = compra.UsuarioId },
                    transaction);

                await InserirParcelasAsync(db, transaction, id, compra.UsuarioId, parcelas);
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task DeleteAsync(int id, int usuarioId)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"DELETE FROM parcelacartao
                       WHERE IdCompra = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var afetados = await db.ExecuteAsync(
                    @"DELETE FROM compracartao
                       WHERE Id = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                if (afetados == 0)
                    throw new KeyNotFoundException("Compra não encontrada.");

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<CompraCartaoModel> GetByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT compracartao.Id,
                               compracartao.IdCartao,
                               compracartao.Descricao,
                               compracartao.IdCategoria,
                               categoria.Descricao AS DescricaoCategoria,
                               compracartao.DataCompra,
                               compracartao.ValorTotal,
                               compracartao.QuantidadeParcelas,
                               compracartao.UsuarioId,
                               compracartao.IdCobrancaRecorrente,
                               compracartao.Competencia
                          FROM compracartao
                          LEFT JOIN categoria ON categoria.Id = compracartao.IdCategoria
                         WHERE compracartao.Id = @Id
                           AND compracartao.UsuarioId = @UsuarioId";

            var compra = await db.QueryFirstOrDefaultAsync<CompraCartaoModel>(sql, new { Id = id, UsuarioId = usuarioId });
            if (compra == null)
                throw new KeyNotFoundException("Compra não encontrada.");

            return compra;
        }

        public async Task<IEnumerable<CompraCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT compracartao.Id,
                               compracartao.IdCartao,
                               compracartao.Descricao,
                               compracartao.IdCategoria,
                               categoria.Descricao AS DescricaoCategoria,
                               compracartao.DataCompra,
                               compracartao.ValorTotal,
                               compracartao.QuantidadeParcelas,
                               compracartao.UsuarioId,
                               compracartao.IdCobrancaRecorrente,
                               compracartao.Competencia
                          FROM compracartao
                          LEFT JOIN categoria ON categoria.Id = compracartao.IdCategoria
                         WHERE compracartao.IdCartao = @IdCartao
                           AND compracartao.UsuarioId = @UsuarioId
                         ORDER BY compracartao.DataCompra DESC, compracartao.Id DESC";

            return await db.QueryAsync<CompraCartaoModel>(sql, new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<ParcelaCartaoModel>> GetParcelasAsync(int idCompra, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT Id, IdCompra, IdFatura, NumeroParcela, TotalParcelas, Valor, UsuarioId
                          FROM parcelacartao
                         WHERE IdCompra = @IdCompra
                           AND UsuarioId = @UsuarioId";
            return await db.QueryAsync<ParcelaCartaoModel>(sql, new { IdCompra = idCompra, UsuarioId = usuarioId });
        }

        public async Task<bool> PossuiParcelaEmFaturaFechadaAsync(int idCompra, int usuarioId, DateTime hoje)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM parcelacartao
                              INNER JOIN faturacartao ON faturacartao.Id = parcelacartao.IdFatura
                             WHERE parcelacartao.IdCompra = @IdCompra
                               AND parcelacartao.UsuarioId = @UsuarioId
                               AND faturacartao.DataFechamento < @Hoje
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { IdCompra = idCompra, UsuarioId = usuarioId, Hoje = hoje.Date });
        }

        public async Task<decimal> GetValorNaoPagoAsync(int idCompra, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT COALESCE(SUM(
                                   GREATEST(
                                       COALESCE((
                                           SELECT SUM(p2.Valor)
                                             FROM parcelacartao p2
                                            WHERE p2.IdFatura = parcelacartao.IdFatura
                                       ), 0)
                                       - COALESCE((
                                           SELECT SUM(movimentacaoconta.Valor)
                                             FROM movimentacaoconta
                                            WHERE movimentacaoconta.IdFaturaCartao = parcelacartao.IdFatura
                                              AND movimentacaoconta.Tipo = 'PagamentoFatura'
                                       ), 0)
                                   , 0)
                                   -
                                   GREATEST(
                                       COALESCE((
                                           SELECT SUM(p2.Valor)
                                             FROM parcelacartao p2
                                            WHERE p2.IdFatura = parcelacartao.IdFatura
                                       ), 0) - parcelacartao.Valor
                                       - COALESCE((
                                           SELECT SUM(movimentacaoconta.Valor)
                                             FROM movimentacaoconta
                                            WHERE movimentacaoconta.IdFaturaCartao = parcelacartao.IdFatura
                                              AND movimentacaoconta.Tipo = 'PagamentoFatura'
                                       ), 0)
                                   , 0)
                               ), 0)
                          FROM parcelacartao
                         WHERE parcelacartao.IdCompra = @IdCompra
                           AND parcelacartao.UsuarioId = @UsuarioId";
            return await db.ExecuteScalarAsync<decimal>(sql, new { IdCompra = idCompra, UsuarioId = usuarioId });
        }

        private static async Task InserirParcelasAsync(
            NpgsqlConnection db,
            IDbTransaction transaction,
            int idCompra,
            int usuarioId,
            IEnumerable<ParcelaCartaoModel> parcelas)
        {
            var sql = @"INSERT INTO parcelacartao
                            (IdCompra, IdFatura, NumeroParcela, TotalParcelas, Valor, UsuarioId)
                         VALUES
                            (@IdCompra, @IdFatura, @NumeroParcela, @TotalParcelas, @Valor, @UsuarioId)";

            foreach (var parcela in parcelas)
            {
                parcela.IdCompra = idCompra;
                parcela.UsuarioId = usuarioId;
                await db.ExecuteAsync(sql, parcela, transaction);
            }
        }
    }
}
