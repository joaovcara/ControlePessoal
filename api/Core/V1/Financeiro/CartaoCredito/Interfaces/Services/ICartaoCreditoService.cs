using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Services
{
    public interface ICartaoCreditoService
    {
        Task<int> AddAsync(CartaoCreditoModel cartao);
        Task<int> UpdateAsync(int id, CartaoCreditoModel cartao);
        Task<int> DeleteAsync(int id, int usuarioId);
        Task<CartaoCreditoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CartaoCreditoModel>> GetAllAsync(int usuarioId);
    }
}
