using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories
{
    public interface ICompraCartaoRepository
    {
        Task<int> AddAsync(CompraCartaoModel compra, IEnumerable<ParcelaCartaoModel> parcelas);
        Task UpdateAsync(int id, CompraCartaoModel compra, IEnumerable<ParcelaCartaoModel> parcelas);
        Task DeleteAsync(int id, int usuarioId);
        Task<CompraCartaoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CompraCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId);
        Task<IEnumerable<ParcelaCartaoModel>> GetParcelasAsync(int idCompra, int usuarioId);
        Task<bool> PossuiParcelaEmFaturaFechadaAsync(int idCompra, int usuarioId, DateTime hoje);
        Task<decimal> GetValorNaoPagoAsync(int idCompra, int usuarioId);
    }
}
