using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Financeiro.CartaoCredito.Repositories
{
    public class CobrancaRecorrenteCartaoRepository : ICobrancaRecorrenteCartaoRepository
    {
        private readonly string _connectionString;

        public CobrancaRecorrenteCartaoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(CobrancaRecorrenteCartaoModel cobranca)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO cobrancarecorrentecartao
                            (IdCartao, Descricao, IdCategoria, DiaCobranca, DataInicio, DataFim, Ativo, UsuarioId)
                         VALUES
                            (@IdCartao, @Descricao, @IdCategoria, @DiaCobranca, @DataInicio, @DataFim, @Ativo, @UsuarioId)
                         RETURNING Id";
            return await db.ExecuteScalarAsync<int>(sql, cobranca);
        }

        public async Task UpdateAsync(int id, CobrancaRecorrenteCartaoModel cobranca)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"UPDATE cobrancarecorrentecartao
                           SET Descricao = @Descricao,
                               IdCategoria = @IdCategoria,
                               DiaCobranca = @DiaCobranca,
                               DataInicio = @DataInicio,
                               DataFim = @DataFim,
                               Ativo = @Ativo
                         WHERE Id = @Id
                           AND UsuarioId = @UsuarioId";
            var atualizados = await db.ExecuteAsync(sql, new
            {
                cobranca.Descricao,
                cobranca.IdCategoria,
                cobranca.DiaCobranca,
                cobranca.DataInicio,
                cobranca.DataFim,
                cobranca.Ativo,
                cobranca.UsuarioId,
                Id = id
            });

            if (atualizados == 0)
                throw new KeyNotFoundException("Cobrança recorrente não encontrada.");
        }

        public async Task DeleteAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var afetados = await db.ExecuteAsync(
                @"DELETE FROM cobrancarecorrentecartao
                   WHERE Id = @Id
                     AND UsuarioId = @UsuarioId",
                new { Id = id, UsuarioId = usuarioId });

            if (afetados == 0)
                throw new KeyNotFoundException("Cobrança recorrente não encontrada.");
        }

        public async Task<CobrancaRecorrenteCartaoModel> GetByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var cobranca = await db.QueryFirstOrDefaultAsync<CobrancaRecorrenteCartaoModel>(
                SqlSelect + @" WHERE cobrancarecorrentecartao.Id = @Id
                                 AND cobrancarecorrentecartao.UsuarioId = @UsuarioId",
                new { Id = id, UsuarioId = usuarioId });

            if (cobranca == null)
                throw new KeyNotFoundException("Cobrança recorrente não encontrada.");

            return cobranca;
        }

        public async Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.QueryAsync<CobrancaRecorrenteCartaoModel>(
                SqlSelect + @" WHERE cobrancarecorrentecartao.IdCartao = @IdCartao
                                 AND cobrancarecorrentecartao.UsuarioId = @UsuarioId
                               ORDER BY cobrancarecorrentecartao.Ativo DESC, cobrancarecorrentecartao.Descricao",
                new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetVigentesPorCartaoAsync(int idCartao, int usuarioId, DateTime competenciaCobranca)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.QueryAsync<CobrancaRecorrenteCartaoModel>(
                SqlSelect + @" WHERE cobrancarecorrentecartao.IdCartao = @IdCartao
                                 AND cobrancarecorrentecartao.UsuarioId = @UsuarioId
                                 AND cobrancarecorrentecartao.DataInicio <= @Competencia
                                 AND (cobrancarecorrentecartao.DataFim IS NULL OR cobrancarecorrentecartao.DataFim >= @Competencia)
                                 AND (cobrancarecorrentecartao.Ativo = TRUE OR cobrancarecorrentecartao.DataFim IS NOT NULL)",
                new { IdCartao = idCartao, UsuarioId = usuarioId, Competencia = competenciaCobranca.Date });
        }

        public async Task<bool> PossuiPorCartaoAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.ExecuteScalarAsync<bool>(
                @"SELECT EXISTS (
                      SELECT 1
                        FROM cobrancarecorrentecartao
                       WHERE IdCartao = @IdCartao
                         AND UsuarioId = @UsuarioId
                  )",
                new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public async Task<bool> ExisteLancamentoAsync(int idCobranca, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.ExecuteScalarAsync<bool>(
                @"SELECT EXISTS (
                      SELECT 1
                        FROM compracartao
                       WHERE IdCobrancaRecorrente = @IdCobranca
                         AND UsuarioId = @UsuarioId
                  )",
                new { IdCobranca = idCobranca, UsuarioId = usuarioId });
        }

        public async Task AdicionarVigenciaAsync(int idCobranca, DateTime competencia, decimal valor, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            await db.ExecuteAsync(
                @"INSERT INTO cobrancarecorrentecartao_valor (IdCobranca, Competencia, Valor, UsuarioId)
                  VALUES (@IdCobranca, @Competencia, @Valor, @UsuarioId)
                  ON CONFLICT (IdCobranca, Competencia)
                  DO UPDATE SET Valor = EXCLUDED.Valor",
                new { IdCobranca = idCobranca, Competencia = competencia.Date, Valor = valor, UsuarioId = usuarioId });
        }

        public async Task<decimal?> GetValorVigenteAsync(int idCobranca, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.ExecuteScalarAsync<decimal?>(
                @"SELECT Valor
                    FROM cobrancarecorrentecartao_valor
                   WHERE IdCobranca = @IdCobranca
                     AND Competencia <= @Competencia
                   ORDER BY Competencia DESC
                   LIMIT 1",
                new { IdCobranca = idCobranca, Competencia = competencia.Date });
        }

        public async Task<bool> CompetenciaFoiPuladaAsync(int idCobranca, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.ExecuteScalarAsync<bool>(
                @"SELECT EXISTS (
                      SELECT 1
                        FROM cobrancarecorrentecartao_competencia_pulada
                       WHERE IdCobranca = @IdCobranca
                         AND Competencia = @Competencia
                  )",
                new { IdCobranca = idCobranca, Competencia = competencia.Date });
        }

        public async Task RegistrarCompetenciaPuladaAsync(int idCobranca, DateTime competencia, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            await db.ExecuteAsync(
                @"INSERT INTO cobrancarecorrentecartao_competencia_pulada (IdCobranca, Competencia, UsuarioId)
                  VALUES (@IdCobranca, @Competencia, @UsuarioId)
                  ON CONFLICT (IdCobranca, Competencia) DO NOTHING",
                new { IdCobranca = idCobranca, Competencia = competencia.Date, UsuarioId = usuarioId });
        }

        public async Task RemoverCompetenciasPuladasAsync(int idCobranca, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            await db.ExecuteAsync(
                @"DELETE FROM cobrancarecorrentecartao_competencia_pulada
                   WHERE IdCobranca = @IdCobranca
                     AND UsuarioId = @UsuarioId",
                new { IdCobranca = idCobranca, UsuarioId = usuarioId });
        }

        public async Task RemoverVigenciasAsync(int idCobranca, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            await db.ExecuteAsync(
                @"DELETE FROM cobrancarecorrentecartao_valor
                   WHERE IdCobranca = @IdCobranca
                     AND UsuarioId = @UsuarioId",
                new { IdCobranca = idCobranca, UsuarioId = usuarioId });
        }

        public async Task<CobrancaRecorrenteLancamentoModel?> GetLancamentoAsync(int idCobranca, DateTime competencia, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.QueryFirstOrDefaultAsync<CobrancaRecorrenteLancamentoModel>(
                SqlLancamento + @" WHERE compracartao.IdCobrancaRecorrente = @IdCobranca
                                     AND compracartao.Competencia = @Competencia
                                     AND compracartao.UsuarioId = @UsuarioId",
                new { IdCobranca = idCobranca, Competencia = competencia.Date, UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<CobrancaRecorrenteLancamentoModel>> GetLancamentosFaturaAbertaAPartirAsync(int idCobranca, DateTime competencia, int usuarioId, DateTime hoje)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            return await db.QueryAsync<CobrancaRecorrenteLancamentoModel>(
                SqlLancamento + @" WHERE compracartao.IdCobrancaRecorrente = @IdCobranca
                                     AND compracartao.Competencia >= @Competencia
                                     AND compracartao.UsuarioId = @UsuarioId
                                     AND faturacartao.DataFechamento >= @Hoje",
                new { IdCobranca = idCobranca, Competencia = competencia.Date, UsuarioId = usuarioId, Hoje = hoje.Date });
        }

        public async Task AtualizarLancamentoAsync(int idCompra, int usuarioId, string descricao, int idCategoria, DateTime dataCompra, decimal valor, int idFatura)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"UPDATE compracartao
                         SET Descricao = @Descricao,
                             IdCategoria = @IdCategoria,
                             DataCompra = @DataCompra,
                             ValorTotal = @Valor
                       WHERE Id = @IdCompra
                         AND UsuarioId = @UsuarioId",
                    new { Descricao = descricao, IdCategoria = idCategoria, DataCompra = dataCompra.Date, Valor = valor, IdCompra = idCompra, UsuarioId = usuarioId },
                    transaction);

                await db.ExecuteAsync(
                    @"UPDATE parcelacartao
                         SET Valor = @Valor,
                             IdFatura = @IdFatura
                       WHERE IdCompra = @IdCompra
                         AND UsuarioId = @UsuarioId",
                    new { Valor = valor, IdFatura = idFatura, IdCompra = idCompra, UsuarioId = usuarioId },
                    transaction);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ExcluirLancamentosFaturaAbertaAPartirAsync(int idCobranca, DateTime competencia, int usuarioId, DateTime hoje)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var ids = (await db.QueryAsync<int>(
                    @"SELECT compracartao.Id
                        FROM compracartao
                        INNER JOIN parcelacartao ON parcelacartao.IdCompra = compracartao.Id
                        INNER JOIN faturacartao ON faturacartao.Id = parcelacartao.IdFatura
                       WHERE compracartao.IdCobrancaRecorrente = @IdCobranca
                         AND compracartao.Competencia >= @Competencia
                         AND compracartao.UsuarioId = @UsuarioId
                         AND faturacartao.DataFechamento >= @Hoje",
                    new { IdCobranca = idCobranca, Competencia = competencia.Date, UsuarioId = usuarioId, Hoje = hoje.Date },
                    transaction)).ToList();

                if (ids.Count > 0)
                {
                    await db.ExecuteAsync(
                        @"DELETE FROM parcelacartao
                           WHERE IdCompra = ANY(@Ids)
                             AND UsuarioId = @UsuarioId",
                        new { Ids = ids.ToArray(), UsuarioId = usuarioId },
                        transaction);

                    await db.ExecuteAsync(
                        @"DELETE FROM compracartao
                           WHERE Id = ANY(@Ids)
                             AND UsuarioId = @UsuarioId",
                        new { Ids = ids.ToArray(), UsuarioId = usuarioId },
                        transaction);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task ExcluirLancamentosAntecipadosAsync(int idCartao, int usuarioId, DateTime dataReferencia)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var ids = (await db.QueryAsync<int>(
                    @"SELECT compracartao.Id
                        FROM compracartao
                        INNER JOIN parcelacartao ON parcelacartao.IdCompra = compracartao.Id
                        INNER JOIN faturacartao ON faturacartao.Id = parcelacartao.IdFatura
                       WHERE compracartao.IdCartao = @IdCartao
                         AND compracartao.UsuarioId = @UsuarioId
                         AND compracartao.IdCobrancaRecorrente IS NOT NULL
                         AND compracartao.DataCompra > @DataReferencia
                         AND faturacartao.DataFechamento >= @DataReferencia",
                    new { IdCartao = idCartao, UsuarioId = usuarioId, DataReferencia = dataReferencia.Date },
                    transaction)).ToList();

                if (ids.Count > 0)
                {
                    await db.ExecuteAsync(
                        @"DELETE FROM parcelacartao
                           WHERE IdCompra = ANY(@Ids)
                             AND UsuarioId = @UsuarioId",
                        new { Ids = ids.ToArray(), UsuarioId = usuarioId },
                        transaction);

                    await db.ExecuteAsync(
                        @"DELETE FROM compracartao
                           WHERE Id = ANY(@Ids)
                             AND UsuarioId = @UsuarioId",
                        new { Ids = ids.ToArray(), UsuarioId = usuarioId },
                        transaction);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private const string SqlSelect = @"SELECT cobrancarecorrentecartao.Id,
                                                 cobrancarecorrentecartao.IdCartao,
                                                 cobrancarecorrentecartao.Descricao,
                                                 cobrancarecorrentecartao.IdCategoria,
                                                 categoria.Descricao AS DescricaoCategoria,
                                                 categoria.Cor AS CorCategoria,
                                                 categoria.Icone AS IconeCategoria,
                                                 cobrancarecorrentecartao.DiaCobranca,
                                                 cobrancarecorrentecartao.DataInicio,
                                                 cobrancarecorrentecartao.DataFim,
                                                 cobrancarecorrentecartao.Ativo,
                                                 cobrancarecorrentecartao.UsuarioId,
                                                 vigencia.Valor,
                                                 vigencia.Competencia AS CompetenciaValor
                                            FROM cobrancarecorrentecartao
                                            LEFT JOIN categoria ON categoria.Id = cobrancarecorrentecartao.IdCategoria
                                            LEFT JOIN LATERAL (
                                                SELECT Valor, Competencia
                                                  FROM cobrancarecorrentecartao_valor
                                                 WHERE IdCobranca = cobrancarecorrentecartao.Id
                                                 ORDER BY Competencia DESC
                                                 LIMIT 1
                                            ) vigencia ON TRUE";

        private const string SqlLancamento = @"SELECT compracartao.Id AS IdCompra,
                                                     parcelacartao.Id AS IdParcela,
                                                     parcelacartao.IdFatura,
                                                     compracartao.Competencia,
                                                     compracartao.DataCompra,
                                                     parcelacartao.Valor,
                                                     faturacartao.DataFechamento AS DataFechamentoFatura
                                                FROM compracartao
                                                INNER JOIN parcelacartao ON parcelacartao.IdCompra = compracartao.Id
                                                INNER JOIN faturacartao ON faturacartao.Id = parcelacartao.IdFatura";
    }
}
