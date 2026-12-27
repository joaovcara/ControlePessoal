using Microsoft.Extensions.Configuration;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Models;
using System.Data;
using Npgsql;
using Dapper;

namespace Core.V1.Financeiro.DocumentoFinanceiro.Repositories
{
    public class DocumentoFinanceiroRepository : IDocumentoFinanceiroRepository
    {
        private readonly string _connectionString;
        const string _databaseName = "documentofinanceiro";

        public DocumentoFinanceiroRepository(IConfiguration configuration)
        {
            _connectionString = configuration?.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(DocumentoFinanceiroModel documentoFinanceiro)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"INSERT INTO {_databaseName} (DataDocumento, 
                                                          NumeroDocumento,
                                                          Descricao,
                                                          IdCategoria,
                                                          Valor,
                                                          DataVencimento,
                                                          DataPagamento, 
                                                          UsuarioId,
                                                          IdDespesaFixa,
                                                          Competencia,
                                                          AjustadoManualmente,
                                                          IdConta,
                                                          IdParcelamento,
                                                          NumeroParcela,
                                                          TotalParcelas)
                                  VALUES (@DataDocumento, 
                                          @NumeroDocumento,
                                          @Descricao,
                                          @IdCategoria,
                                          @Valor,
                                          @DataVencimento,
                                          @DataPagamento, 
                                          @UsuarioId,
                                          @IdDespesaFixa,
                                          @Competencia,
                                          @AjustadoManualmente,
                                          @IdConta,
                                          @IdParcelamento,
                                          @NumeroParcela,
                                          @TotalParcelas)";
                return await db.ExecuteAsync(sql, documentoFinanceiro);
            }
        }

        public async Task AddParceladoAsync(IEnumerable<DocumentoFinanceiroModel> parcelas)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var sql = $@"INSERT INTO {_databaseName} (DataDocumento, 
                                                          NumeroDocumento,
                                                          Descricao,
                                                          IdCategoria,
                                                          Valor,
                                                          DataVencimento,
                                                          DataPagamento, 
                                                          UsuarioId,
                                                          IdDespesaFixa,
                                                          Competencia,
                                                          AjustadoManualmente,
                                                          IdConta,
                                                          IdParcelamento,
                                                          NumeroParcela,
                                                          TotalParcelas)
                                  VALUES (@DataDocumento, 
                                          @NumeroDocumento,
                                          @Descricao,
                                          @IdCategoria,
                                          @Valor,
                                          @DataVencimento,
                                          @DataPagamento, 
                                          @UsuarioId,
                                          @IdDespesaFixa,
                                          @Competencia,
                                          @AjustadoManualmente,
                                          @IdConta,
                                          @IdParcelamento,
                                          @NumeroParcela,
                                          @TotalParcelas)";

                foreach (var parcela in parcelas)
                    await db.ExecuteAsync(sql, parcela, transaction);

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<int> UpdateAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"UPDATE {_databaseName} 
                                SET DataDocumento = @DataDocumento, 
                                    NumeroDocumento = @NumeroDocumento,
                                    Descricao = @Descricao,
                                    IdCategoria = @IdCategoria,
                                    Valor = @Valor,
                                    DataVencimento = @DataVencimento,
                                    DataPagamento = @DataPagamento,
                                    UsuarioId = @UsuarioId,
                                    AjustadoManualmente = @AjustadoManualmente,
                                    IdConta = @IdConta,
                                    IdParcelamento = @IdParcelamento,
                                    NumeroParcela = @NumeroParcela,
                                    TotalParcelas = @TotalParcelas
                              WHERE Id = @Id AND UsuarioId = @UsuarioId";
                documentoFinanceiro.Id = id;
                return await db.ExecuteAsync(sql, documentoFinanceiro);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"DELETE FROM movimentacaoconta
                       WHERE IdDocumentoFinanceiro = @Id",
                    new { Id = id },
                    transaction);

                var afetados = await db.ExecuteAsync(
                    $@"DELETE FROM {_databaseName}
                             WHERE Id = @Id",
                    new { Id = id },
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

        public async Task<IEnumerable<DocumentoFinanceiroModel>> GetPendentesPorParcelamentoAsync(Guid idParcelamento, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"SELECT *
                           FROM {_databaseName}
                          WHERE IdParcelamento = @IdParcelamento
                            AND UsuarioId = @UsuarioId
                            AND DataPagamento IS NULL";
            return await db.QueryAsync<DocumentoFinanceiroModel>(sql, new { IdParcelamento = idParcelamento, UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<DocumentoFinanceiroModel>> GetAllAsync(int usuarioId, string tipoReceitaDespesa, DateTime? competencia = null)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var query = $@"SELECT DocumentoFinanceiro.*, 
                                      Categoria.Descricao AS DescricaoCategoria,
                                      Categoria.Cor AS CorCategoria,
                                      Categoria.Icone AS IconeCategoria,
                                      Conta.Descricao AS DescricaoConta
                               FROM {_databaseName}
                               INNER JOIN Categoria ON DocumentoFinanceiro.IdCategoria = Categoria.Id
                               INNER JOIN TipoReceitaDespesa ON TipoReceitaDespesa.Id = Categoria.IdTipoReceitaDespesa
                               LEFT JOIN Conta ON Conta.Id = DocumentoFinanceiro.IdConta
                               WHERE TipoReceitaDespesa.Descricao = @TipoReceitaDespesa
                               AND DocumentoFinanceiro.UsuarioId = @UsuarioId";

                if (competencia.HasValue)
                {
                    query += @" AND (
                                    (DocumentoFinanceiro.Competencia IS NOT NULL AND DocumentoFinanceiro.Competencia = @Competencia)
                                    OR (
                                        DocumentoFinanceiro.Competencia IS NULL
                                        AND DATE_TRUNC('month', DocumentoFinanceiro.DataVencimento) = @Competencia
                                    )
                               )";
                }

                return await db.QueryAsync<DocumentoFinanceiroModel>(query, new
                {
                    TipoReceitaDespesa = tipoReceitaDespesa,
                    UsuarioId = usuarioId,
                    Competencia = competencia?.Date
                });
            }
        }

        public async Task<DocumentoFinanceiroModel> GetByIdAsync(int id, int usuarioId)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var query = $@"SELECT * FROM {_databaseName} WHERE Id = @Id AND UsuarioId = @UsuarioId";
                var documentoFinanceiro = await db.QueryFirstOrDefaultAsync<DocumentoFinanceiroModel>(query, new { Id = id, UsuarioId = usuarioId });

                if (documentoFinanceiro == null)
                    throw new KeyNotFoundException($"Registro com Id {id} não encontrado na base de dados {_databaseName}.");

                return documentoFinanceiro;
            }
        }

        public async Task<DocumentoFinanceiroModel?> GetByIdAsync(int id)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var query = $@"SELECT * FROM {_databaseName} WHERE Id = @Id";
                return await db.QueryFirstOrDefaultAsync<DocumentoFinanceiroModel>(query, new { Id = id });
            }
        }

        public async Task<int> PagamentoAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"UPDATE {_databaseName} 
                             SET DataPagamento = @DataPagamento,
                                 Valor = @Valor,
                                 IdConta = @IdConta
                             WHERE Id = @Id AND UsuarioId = @UsuarioId";
                return await db.ExecuteAsync(sql, new { Id = id, 
                                                        DataPagamento = documentoFinanceiro.DataPagamento,
                                                        Valor = documentoFinanceiro.Valor,
                                                        IdConta = documentoFinanceiro.IdConta,
                                                        UsuarioId = documentoFinanceiro.UsuarioId });
            }
        }

        public async Task BaixarAsync(int id, DocumentoFinanceiroModel documentoFinanceiro, string tipoMovimento)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                var sqlDocumento = $@"UPDATE {_databaseName}
                                         SET DataPagamento = @DataPagamento,
                                             Valor = @Valor,
                                             IdConta = @IdConta
                                       WHERE Id = @Id
                                         AND UsuarioId = @UsuarioId
                                         AND DataPagamento IS NULL";

                var atualizados = await db.ExecuteAsync(sqlDocumento, new
                {
                    Id = id,
                    documentoFinanceiro.DataPagamento,
                    documentoFinanceiro.Valor,
                    documentoFinanceiro.IdConta,
                    documentoFinanceiro.UsuarioId
                }, transaction);

                if (atualizados == 0)
                    throw new InvalidOperationException("Documento não encontrado ou já baixado.");

                var sqlMovimento = @"INSERT INTO movimentacaoconta
                                        (IdConta, Data, Valor, Tipo, Descricao, IdDocumentoFinanceiro, UsuarioId)
                                     VALUES
                                        (@IdConta, @Data, @Valor, @Tipo, @Descricao, @IdDocumentoFinanceiro, @UsuarioId)";

                await db.ExecuteAsync(sqlMovimento, new
                {
                    documentoFinanceiro.IdConta,
                    Data = documentoFinanceiro.DataPagamento,
                    documentoFinanceiro.Valor,
                    Tipo = tipoMovimento,
                    Descricao = documentoFinanceiro.Descricao,
                    IdDocumentoFinanceiro = id,
                    documentoFinanceiro.UsuarioId
                }, transaction);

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
                       WHERE IdDocumentoFinanceiro = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var atualizados = await db.ExecuteAsync(
                    $@"UPDATE {_databaseName}
                          SET DataPagamento = NULL,
                              IdConta = NULL
                        WHERE Id = @Id
                          AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                if (atualizados == 0)
                    throw new KeyNotFoundException($"Registro com Id {id} não encontrado na base de dados {_databaseName}.");

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<string> GetTipoReceitaDespesaAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"SELECT TipoReceitaDespesa.Descricao
                           FROM {_databaseName}
                           INNER JOIN Categoria ON DocumentoFinanceiro.IdCategoria = Categoria.Id
                           INNER JOIN TipoReceitaDespesa ON TipoReceitaDespesa.Id = Categoria.IdTipoReceitaDespesa
                          WHERE DocumentoFinanceiro.Id = @Id
                            AND DocumentoFinanceiro.UsuarioId = @UsuarioId";
            var tipo = await db.ExecuteScalarAsync<string>(sql, new { Id = id, UsuarioId = usuarioId });
            if (string.IsNullOrWhiteSpace(tipo))
                throw new KeyNotFoundException($"Registro com Id {id} não encontrado na base de dados {_databaseName}.");

            return tipo;
        }

        public async Task<bool> ExisteProjecaoAsync(int usuarioId, int idDespesaFixa, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"SELECT EXISTS (
                            SELECT 1
                              FROM {_databaseName}
                             WHERE UsuarioId = @UsuarioId
                               AND IdDespesaFixa = @IdDespesaFixa
                               AND Competencia = @Competencia
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new
            {
                UsuarioId = usuarioId,
                IdDespesaFixa = idDespesaFixa,
                Competencia = competencia.Date
            });
        }

        public async Task AtualizarProjecoesNaoAjustadasAsync(int usuarioId, int idDespesaFixa, string descricao, int idCategoria, decimal valor, int diaVencimento, DateTime competenciaMinima)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"UPDATE {_databaseName}
                            SET Descricao = @Descricao,
                                IdCategoria = @IdCategoria,
                                Valor = @Valor,
                                DataVencimento = make_date(
                                    EXTRACT(YEAR FROM Competencia)::int,
                                    EXTRACT(MONTH FROM Competencia)::int,
                                    LEAST(
                                        @DiaVencimento,
                                        EXTRACT(DAY FROM (DATE_TRUNC('month', Competencia) + INTERVAL '1 month - 1 day'))::int
                                    )
                                )
                          WHERE UsuarioId = @UsuarioId
                            AND IdDespesaFixa = @IdDespesaFixa
                            AND DataPagamento IS NULL
                            AND AjustadoManualmente = FALSE
                            AND Competencia >= @CompetenciaMinima";
            await db.ExecuteAsync(sql, new
            {
                UsuarioId = usuarioId,
                IdDespesaFixa = idDespesaFixa,
                Descricao = descricao,
                IdCategoria = idCategoria,
                Valor = valor,
                DiaVencimento = diaVencimento,
                CompetenciaMinima = competenciaMinima.Date
            });
        }

        public async Task<int> ExcluirProjecoesPendentesAsync(int usuarioId, int idDespesaFixa, DateTime competenciaMinima)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"DELETE FROM {_databaseName}
                          WHERE UsuarioId = @UsuarioId
                            AND IdDespesaFixa = @IdDespesaFixa
                            AND DataPagamento IS NULL
                            AND Competencia >= @CompetenciaMinima";
            return await db.ExecuteAsync(sql, new
            {
                UsuarioId = usuarioId,
                IdDespesaFixa = idDespesaFixa,
                CompetenciaMinima = competenciaMinima.Date
            });
        }
    }
}
