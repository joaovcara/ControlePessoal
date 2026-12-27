using System.Data;
using Npgsql;
using Core.V1.Cadastros.Usuario.Interfaces.Repositories;
using Core.V1.Cadastros.Usuario.Models;
using Dapper;
using Microsoft.Extensions.Configuration;

public class PasswordResetTokenRepository : IPasswordResetTokenRepository
{
    private readonly string _connectionString;
    const string _databaseName = "passwordresettokens";

    public PasswordResetTokenRepository(IConfiguration configuration)
    {
        _connectionString = configuration?.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
    }

    public async Task<int> AddAsync(PasswordResetToken token)
    {
        using (IDbConnection db = new NpgsqlConnection(_connectionString))
        {
            var sql = $@"INSERT INTO {_databaseName} (Token, Email, Expiration) 
                              VALUES (@Token, @Email, @Expiration)";
            return await db.ExecuteAsync(sql, token);
        }
    }

    public async Task<PasswordResetToken?> GetByTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            throw new ArgumentException("Token não pode ser nulo ou vazio.", nameof(token));

        using (IDbConnection db = new NpgsqlConnection(_connectionString))
        {
            var query = $"SELECT * FROM {_databaseName} WHERE Token = @Token";

            var result = await db.QueryFirstOrDefaultAsync<PasswordResetToken>(query, new { Token = token });

            if (result == null)
                throw new KeyNotFoundException($"Registro com token '{token}' não encontrado na base de dados.");

            return result;
        }
    }

    public async Task<int> DeleteAsync(PasswordResetToken token)
    {
        using (IDbConnection db = new NpgsqlConnection(_connectionString))
        {
            var sql = $@"DELETE FROM {_databaseName}
                               WHERE Token = @Token";
            return await db.ExecuteAsync(sql, token);
        }
    }
}
