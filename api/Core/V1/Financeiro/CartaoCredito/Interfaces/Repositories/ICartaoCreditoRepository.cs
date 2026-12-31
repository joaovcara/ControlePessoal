using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories
{
    public interface ICartaoCreditoRepository
    {
        Task<int> AddAsync(CartaoCreditoModel cartao);
        Task<int> UpdateAsync(int id, CartaoCreditoModel cartao);
        Task<int> DeleteAsync(int id, int usuarioId);
        Task<CartaoCreditoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CartaoCreditoModel>> GetAllAsync(int usuarioId);
        Task<decimal> GetLimiteUsadoAsync(int idCartao, int usuarioId);
        Task<bool> PossuiComprasAsync(int idCartao, int usuarioId);
        Task<bool> PossuiFaturasFechadasOuPagasAsync(int idCartao, int usuarioId, DateTime hoje);
    }
}
