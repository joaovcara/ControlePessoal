using Core.V1.Cadastros.DespesaFixa.Interfaces.Repositories;
using Core.V1.Cadastros.DespesaFixa.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Cadastros.DespesaFixa.Repositories
{
    public class DespesaFixaRepository : IDespesaFixaRepository
    {
        private readonly string _connectionString;
        const string _databaseName = "despesafixa";

        public DespesaFixaRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(DespesaFixaModel despesaFixa)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"INSERT INTO {_databaseName}
                            (Descricao, IdCategoria, Valor, DiaVencimento, DataInicio, DataFim, Ativo, UsuarioId)
                         VALUES
                            (@Descricao, @IdCategoria, @Valor, @DiaVencimento, @DataInicio, @DataFim, @Ativo, @UsuarioId)
                         RETURNING Id";
            return await db.ExecuteScalarAsync<int>(sql, despesaFixa);
        }

        public async Task<int> UpdateAsync(int id, DespesaFixaModel despesaFixa)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"UPDATE {_databaseName}
                            SET Descricao = @Descricao,
                                IdCategoria = @IdCategoria,
                                Valor = @Valor,
                                DiaVencimento = @DiaVencimento,
                                DataInicio = @DataInicio,
                                DataFim = @DataFim,
                                Ativo = @Ativo
                          WHERE Id = @Id
                            AND UsuarioId = @UsuarioId";
            return await db.ExecuteAsync(sql, new
            {
                despesaFixa.Descricao,
                despesaFixa.IdCategoria,
                despesaFixa.Valor,
                despesaFixa.DiaVencimento,
                despesaFixa.DataInicio,
                despesaFixa.DataFim,
                despesaFixa.Ativo,
                despesaFixa.UsuarioId,
                Id = id
            });
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = $@"DELETE FROM {_databaseName}
                          WHERE Id = @Id
                            AND UsuarioId = @UsuarioId";
            return await db.ExecuteAsync(sql, new { Id = id, UsuarioId = usuarioId });
        }

        public async Task<DespesaFixaModel> GetByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var query = $@"SELECT DespesaFixa.*,
                                  Categoria.Descricao AS DescricaoCategoria,
                                  Categoria.Cor AS CorCategoria,
                                  Categoria.Icone AS IconeCategoria
                             FROM {_databaseName}
                             INNER JOIN Categoria ON Categoria.Id = DespesaFixa.IdCategoria
                            WHERE DespesaFixa.Id = @Id
                              AND DespesaFixa.UsuarioId = @UsuarioId";
            var despesaFixa = await db.QueryFirstOrDefaultAsync<DespesaFixaModel>(query, new { Id = id, UsuarioId = usuarioId });

            if (despesaFixa == null)
                throw new KeyNotFoundException($"Registro com Id {id} não encontrado na base de dados {_databaseName}.");

            return despesaFixa;
        }

        public async Task<IEnumerable<DespesaFixaModel>> GetAllAsync(int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var query = $@"SELECT DespesaFixa.*,
                                  Categoria.Descricao AS DescricaoCategoria,
                                  Categoria.Cor AS CorCategoria,
                                  Categoria.Icone AS IconeCategoria
                             FROM {_databaseName}
                             INNER JOIN Categoria ON Categoria.Id = DespesaFixa.IdCategoria
                            WHERE DespesaFixa.UsuarioId = @UsuarioId
                            ORDER BY DespesaFixa.Descricao";
            return await db.QueryAsync<DespesaFixaModel>(query, new { UsuarioId = usuarioId });
        }

        public async Task<IEnumerable<DespesaFixaModel>> GetVigentesAsync(int usuarioId, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var query = $@"SELECT *
                             FROM {_databaseName}
                            WHERE UsuarioId = @UsuarioId
                              AND DataInicio <= @Competencia
                              AND (DataFim IS NULL OR DataFim >= @Competencia)
                              AND (Ativo = TRUE OR DataFim IS NOT NULL)";
            return await db.QueryAsync<DespesaFixaModel>(query, new { UsuarioId = usuarioId, Competencia = competencia.Date });
        }

        public async Task<bool> ExisteLancamentoAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM documentofinanceiro
                             WHERE IdDespesaFixa = @Id
                               AND UsuarioId = @UsuarioId
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { Id = id, UsuarioId = usuarioId });
        }

        public async Task<bool> CompetenciaFoiPuladaAsync(int idDespesaFixa, DateTime competencia)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM despesafixa_competencia_pulada
                             WHERE IdDespesaFixa = @IdDespesaFixa
                               AND Competencia = @Competencia
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { IdDespesaFixa = idDespesaFixa, Competencia = competencia.Date });
        }

        public async Task RegistrarCompetenciaPuladaAsync(int idDespesaFixa, DateTime competencia, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO despesafixa_competencia_pulada (IdDespesaFixa, Competencia, UsuarioId)
                        VALUES (@IdDespesaFixa, @Competencia, @UsuarioId)
                        ON CONFLICT (IdDespesaFixa, Competencia) DO NOTHING";
            await db.ExecuteAsync(sql, new { IdDespesaFixa = idDespesaFixa, Competencia = competencia.Date, UsuarioId = usuarioId });
        }

        public async Task RemoverCompetenciasPuladasAsync(int idDespesaFixa, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"DELETE FROM despesafixa_competencia_pulada
                         WHERE IdDespesaFixa = @IdDespesaFixa
                           AND UsuarioId = @UsuarioId";
            await db.ExecuteAsync(sql, new { IdDespesaFixa = idDespesaFixa, UsuarioId = usuarioId });
        }
    }
}
