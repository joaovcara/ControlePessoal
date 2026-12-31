using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Models;
using Dapper;
using Microsoft.Extensions.Configuration;
using Npgsql;
using System.Data;

namespace Core.V1.Financeiro.CartaoCredito.Repositories
{
    public class CartaoCreditoRepository : ICartaoCreditoRepository
    {
        private readonly string _connectionString;

        public CartaoCreditoRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("A string de conexão 'DefaultConnection' não foi encontrada ou está vazia nas configurações.");
        }

        public async Task<int> AddAsync(CartaoCreditoModel cartao)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"INSERT INTO cartaocredito
                            (Descricao, IdBanco, Limite, DiaFechamento, DiaVencimento, IdContaPagamento, Ativo, UsuarioId)
                         VALUES
                            (@Descricao, @IdBanco, @Limite, @DiaFechamento, @DiaVencimento, @IdContaPagamento, @Ativo, @UsuarioId)
                         RETURNING Id";
            return await db.ExecuteScalarAsync<int>(sql, cartao);
        }

        public async Task<int> UpdateAsync(int id, CartaoCreditoModel cartao)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"UPDATE cartaocredito
                           SET Descricao = @Descricao,
                               IdBanco = @IdBanco,
                               Limite = @Limite,
                               DiaFechamento = @DiaFechamento,
                               DiaVencimento = @DiaVencimento,
                               IdContaPagamento = @IdContaPagamento,
                               Ativo = @Ativo
                         WHERE Id = @Id
                           AND UsuarioId = @UsuarioId";
            return await db.ExecuteAsync(sql, new
            {
                cartao.Descricao,
                cartao.IdBanco,
                cartao.Limite,
                cartao.DiaFechamento,
                cartao.DiaVencimento,
                cartao.IdContaPagamento,
                cartao.Ativo,
                cartao.UsuarioId,
                Id = id
            });
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            using var db = new NpgsqlConnection(_connectionString);
            await db.OpenAsync();
            using var transaction = await db.BeginTransactionAsync();

            try
            {
                await db.ExecuteAsync(
                    @"DELETE FROM faturacartao
                       WHERE IdCartao = @Id
                         AND UsuarioId = @UsuarioId",
                    new { Id = id, UsuarioId = usuarioId },
                    transaction);

                var afetados = await db.ExecuteAsync(
                    @"DELETE FROM cartaocredito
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

        public async Task<CartaoCreditoModel> GetByIdAsync(int id, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT cartaocredito.Id,
                               cartaocredito.Descricao,
                               cartaocredito.IdBanco,
                               COALESCE(banco.Descricao, '') AS BancoDescricao,
                               COALESCE(banco.Cor, '') AS BancoCor,
                               cartaocredito.Limite,
                               cartaocredito.DiaFechamento,
                               cartaocredito.DiaVencimento,
                               cartaocredito.IdContaPagamento,
                               conta.Descricao AS DescricaoContaPagamento,
                               cartaocredito.Ativo,
                               cartaocredito.UsuarioId
                          FROM cartaocredito
                          LEFT JOIN banco ON banco.Id = cartaocredito.IdBanco
                          LEFT JOIN conta ON conta.Id = cartaocredito.IdContaPagamento
                         WHERE cartaocredito.Id = @Id
                           AND cartaocredito.UsuarioId = @UsuarioId";

            var cartao = await db.QueryFirstOrDefaultAsync<CartaoCreditoModel>(sql, new { Id = id, UsuarioId = usuarioId });
            if (cartao == null)
                throw new KeyNotFoundException("Cartão não encontrado.");

            return cartao;
        }

        public async Task<IEnumerable<CartaoCreditoModel>> GetAllAsync(int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT cartaocredito.Id,
                               cartaocredito.Descricao,
                               cartaocredito.IdBanco,
                               COALESCE(banco.Descricao, '') AS BancoDescricao,
                               COALESCE(banco.Cor, '') AS BancoCor,
                               cartaocredito.Limite,
                               cartaocredito.DiaFechamento,
                               cartaocredito.DiaVencimento,
                               cartaocredito.IdContaPagamento,
                               conta.Descricao AS DescricaoContaPagamento,
                               cartaocredito.Ativo,
                               cartaocredito.UsuarioId,
                               COALESCE((
                                   SELECT SUM(GREATEST(
                                       COALESCE((
                                           SELECT SUM(parcelacartao.Valor)
                                             FROM parcelacartao
                                            WHERE parcelacartao.IdFatura = faturacartao.Id
                                              AND parcelacartao.UsuarioId = faturacartao.UsuarioId
                                       ), 0)
                                       - COALESCE((
                                           SELECT SUM(movimentacaoconta.Valor)
                                             FROM movimentacaoconta
                                            WHERE movimentacaoconta.IdFaturaCartao = faturacartao.Id
                                              AND movimentacaoconta.UsuarioId = faturacartao.UsuarioId
                                              AND movimentacaoconta.Tipo = 'PagamentoFatura'
                                       ), 0)
                                   , 0))
                                     FROM faturacartao
                                    WHERE faturacartao.IdCartao = cartaocredito.Id
                                      AND faturacartao.UsuarioId = cartaocredito.UsuarioId
                               ), 0) AS LimiteUsado
                          FROM cartaocredito
                          LEFT JOIN banco ON banco.Id = cartaocredito.IdBanco
                          LEFT JOIN conta ON conta.Id = cartaocredito.IdContaPagamento
                         WHERE cartaocredito.UsuarioId = @UsuarioId
                         ORDER BY cartaocredito.Descricao";

            var cartoes = (await db.QueryAsync<CartaoCreditoModel>(sql, new { UsuarioId = usuarioId })).ToList();
            foreach (var cartao in cartoes)
                cartao.LimiteDisponivel = cartao.Limite - cartao.LimiteUsado;

            return cartoes;
        }

        public async Task<decimal> GetLimiteUsadoAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT COALESCE(SUM(GREATEST(
                                   COALESCE((
                                       SELECT SUM(parcelacartao.Valor)
                                         FROM parcelacartao
                                        WHERE parcelacartao.IdFatura = faturacartao.Id
                                          AND parcelacartao.UsuarioId = faturacartao.UsuarioId
                                   ), 0)
                                   - COALESCE((
                                       SELECT SUM(movimentacaoconta.Valor)
                                         FROM movimentacaoconta
                                        WHERE movimentacaoconta.IdFaturaCartao = faturacartao.Id
                                          AND movimentacaoconta.UsuarioId = faturacartao.UsuarioId
                                          AND movimentacaoconta.Tipo = 'PagamentoFatura'
                                   ), 0)
                               , 0)), 0)
                          FROM faturacartao
                         WHERE faturacartao.IdCartao = @IdCartao
                           AND faturacartao.UsuarioId = @UsuarioId";
            return await db.ExecuteScalarAsync<decimal>(sql, new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public async Task<bool> PossuiComprasAsync(int idCartao, int usuarioId)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM compracartao
                             WHERE IdCartao = @IdCartao
                               AND UsuarioId = @UsuarioId
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { IdCartao = idCartao, UsuarioId = usuarioId });
        }

        public async Task<bool> PossuiFaturasFechadasOuPagasAsync(int idCartao, int usuarioId, DateTime hoje)
        {
            using IDbConnection db = new NpgsqlConnection(_connectionString);
            var sql = @"SELECT EXISTS (
                            SELECT 1
                              FROM faturacartao
                             WHERE faturacartao.IdCartao = @IdCartao
                               AND faturacartao.UsuarioId = @UsuarioId
                               AND (
                                    (
                                        faturacartao.DataFechamento < @Hoje
                                        AND EXISTS (
                                            SELECT 1
                                              FROM parcelacartao
                                             WHERE parcelacartao.IdFatura = faturacartao.Id
                                        )
                                    )
                                    OR EXISTS (
                                        SELECT 1
                                          FROM movimentacaoconta
                                         WHERE movimentacaoconta.IdFaturaCartao = faturacartao.Id
                                           AND movimentacaoconta.Tipo = 'PagamentoFatura'
                                    )
                               )
                        )";
            return await db.ExecuteScalarAsync<bool>(sql, new { IdCartao = idCartao, UsuarioId = usuarioId, Hoje = hoje.Date });
        }
    }
}
