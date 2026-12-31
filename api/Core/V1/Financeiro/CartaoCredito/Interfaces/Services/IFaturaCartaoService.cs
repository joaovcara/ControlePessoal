using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Services
{
    public interface IFaturaCartaoService
    {
        Task<FaturaCartaoModel> GetAsync(int idCartao, int usuarioId, DateTime competencia);
        Task PagarAsync(int id, FaturaPagamentoRequest pagamento);
        Task EstornarPagamentoAsync(int idFatura, int idMovimento, int usuarioId);
        Task<FaturaCartaoDashboardModel> GetDashboardAsync(int usuarioId, DateTime competencia);
    }
}
