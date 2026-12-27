using System.Data;
using Npgsql;
using Dapper;
using Microsoft.Extensions.Configuration;
using Core.V1.Financeiro.Conta.Models;
using Core.V1.Financeiro.Conta.Interfaces.Repositories;
using Core.V1.Financeiro.Banco.Models;

namespace Core.V1.Financeiro.Conta.Repositories
{
    public class ContaRepository : IContaRepository
    {
        private readonly string _connectionString;
        const string _databaseName = "conta";

        public ContaRepository(IConfiguration configuration)
        {
            _connectionString = configuration?.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(ContaModel conta)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"INSERT INTO {_databaseName} (Descricao, IdTipoConta, IdBanco, Agencia, DigitoAgencia, Conta, DigitoConta, ComputaSaldo, SaldoInicial, UsuarioId)
                             VALUES (@Descricao, @IdTipoConta, @IdBanco, @Agencia, @DigitoAgencia, @Conta, @DigitoConta, @ComputaSaldo, @SaldoInicial, @UsuarioId)";
                return await db.ExecuteAsync(sql, conta);
            }
        }

        public async Task<int> UpdateAsync(int id, ContaModel conta)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"UPDATE {_databaseName} 
                             SET Descricao = @Descricao,
                                 IdTipoConta = @IdTipoConta,
                                 IdBanco = @IdBanco,
                                 Agencia = @Agencia,
                                 DigitoAgencia = @DigitoAgencia,
                                 Conta = @Conta,
                                 DigitoConta = @DigitoConta,
                                 ComputaSaldo = @ComputaSaldo,
                                 SaldoInicial = @SaldoInicial,
                                 UsuarioId = @UsuarioId
                             WHERE Id = @Id
                               AND UsuarioId = @UsuarioId";
                return await db.ExecuteAsync(sql,
                    new
                    {
                        conta.Descricao,
                        conta.IdTipoConta,
                        conta.IdBanco,
                        conta.Agencia,
                        conta.DigitoAgencia,
                        conta.Conta,
                        conta.DigitoConta,
                        conta.ComputaSaldo,
                        conta.SaldoInicial,
                        conta.UsuarioId,
                        Id = id
                    });
            }
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"DELETE FROM {_databaseName} WHERE Id = @Id AND UsuarioId = @UsuarioId";
                return await db.ExecuteAsync(sql, new { Id = id, UsuarioId = usuarioId });
            }
        }

        public async Task<ContaModel> GetByIdAsync(int id)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"SELECT * FROM {_databaseName} WHERE Id = @Id";
                var result = await db.QueryFirstOrDefaultAsync<ContaModel>(sql, new { Id = id });
                if (result == null)
                {
                    throw new KeyNotFoundException($"Conta com Id {id} não encontrado.");
                }
                return result;
            }
        }

        public async Task<IEnumerable<ContaModel>> GetAllAsync(int usuarioId)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"SELECT conta.*,
                                    banco.Descricao AS BancoDescricao,
                                    banco.Cor       AS BancoCor
                             FROM {_databaseName}
                             LEFT JOIN banco ON banco.Id = conta.IdBanco
                             WHERE UsuarioId = @UsuarioId";
                return await db.QueryAsync<ContaModel>(sql, new { UsuarioId = usuarioId });
            }
        }

        public async Task<IEnumerable<BancoModel>> GetBancoAsync()
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"SELECT * FROM banco ORDER BY codigo";
                return await db.QueryAsync<BancoModel>(sql);
            }
        }

        public async Task<IEnumerable<ContaModel>> GetByUsuarioIdAsync(int usuarioId)
        {
            using (IDbConnection db = new NpgsqlConnection(_connectionString))
            {
                var sql = $@"SELECT conta.*,
                                    banco.Descricao AS BancoDescricao,
                                    banco.Cor       AS BancoCor
                             FROM {_databaseName}
                             LEFT JOIN banco ON banco.Id = conta.IdBanco
                             WHERE UsuarioId = @UsuarioId";
                return await db.QueryAsync<ContaModel>(sql, new { UsuarioId = usuarioId });
            }
        }

        public async Task<IEnumerable<ContaSaldoModel>> GetSaldosAsync(int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT conta.Id,
                               conta.Descricao,
                               conta.IdTipoConta,
                               COALESCE(banco.Descricao, '') AS BancoDescricao,
                               COALESCE(banco.Cor, '') AS BancoCor,
                               conta.ComputaSaldo,
                               conta.SaldoInicial,
                               conta.SaldoInicial + COALESCE(SUM(
                                   CASE
                                       WHEN movimentacaoconta.Tipo IN ('Receita', 'AjusteEntrada', 'TransferenciaEntrada') THEN movimentacaoconta.Valor
                                       WHEN movimentacaoconta.Id IS NULL THEN 0
                                       ELSE -movimentacaoconta.Valor
                                   END
                               ), 0) AS Saldo
                          FROM conta
                          LEFT JOIN banco ON banco.Id = conta.IdBanco
                          LEFT JOIN movimentacaoconta ON movimentacaoconta.IdConta = conta.Id
                         WHERE conta.UsuarioId = @UsuarioId
                         GROUP BY conta.Id, conta.Descricao, conta.IdTipoConta, banco.Descricao, banco.Cor, conta.ComputaSaldo, conta.SaldoInicial
                         ORDER BY conta.IdTipoConta, conta.Descricao";
            return await db.QueryAsync<ContaSaldoModel>(sql, new { UsuarioId = usuarioId });
        }
    }
}
