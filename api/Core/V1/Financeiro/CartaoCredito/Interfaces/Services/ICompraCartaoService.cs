using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Services
{
    public interface ICompraCartaoService
    {
        Task<int> AddAsync(CompraCartaoModel compra);
        Task UpdateAsync(int id, CompraCartaoModel compra);
        Task DeleteAsync(int id, int usuarioId);
        Task<CompraCartaoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CompraCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId);
    }
}
