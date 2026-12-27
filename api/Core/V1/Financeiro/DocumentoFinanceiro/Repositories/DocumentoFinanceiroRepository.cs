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
                                                          AjustadoManualmente)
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
                                          @AjustadoManualmente)";
                return await db.ExecuteAsync(sql, documentoFinanceiro);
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
                                    AjustadoManualmente = @AjustadoManualmente
                              WHERE Id = @Id";
                documentoFinanceiro.Id = id;
                return await db.ExecuteAsync(sql, documentoFinanceiro);
            }
        }

        public async Task<int> DeleteAsync(int id)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"DELETE FROM {_databaseName} 
                                   WHERE Id = @Id";
                return await db.ExecuteAsync(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<DocumentoFinanceiroModel>> GetAllAsync(int usuarioId, string tipoReceitaDespesa, DateTime? competencia = null)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var query = $@"SELECT DocumentoFinanceiro.*, 
                                      Categoria.Descricao AS DescricaoCategoria,
                                      Categoria.Cor AS CorCategoria,
                                      Categoria.Icone AS IconeCategoria
                               FROM {_databaseName}
                               INNER JOIN Categoria ON DocumentoFinanceiro.IdCategoria = Categoria.Id
                               INNER JOIN TipoReceitaDespesa ON TipoReceitaDespesa.Id = Categoria.IdTipoReceitaDespesa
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
                                 Valor = @Valor                                    
                             WHERE Id = @Id AND UsuarioId = @UsuarioId";
                return await db.ExecuteAsync(sql, new { Id = id, 
                                                        DataPagamento = documentoFinanceiro.DataPagamento,
                                                        Valor = documentoFinanceiro.Valor, 
                                                        UsuarioId = documentoFinanceiro.UsuarioId });
            }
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
