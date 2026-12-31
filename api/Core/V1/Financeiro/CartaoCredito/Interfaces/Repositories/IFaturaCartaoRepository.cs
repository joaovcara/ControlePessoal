using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories
{
    public interface IFaturaCartaoRepository
    {
        Task<FaturaCartaoModel> GarantirFaturaAsync(int idCartao, int usuarioId, DateTime competencia, DateTime dataFechamento, DateTime dataVencimento);
        Task<FaturaCartaoModel?> GetByCartaoCompetenciaAsync(int idCartao, int usuarioId, DateTime competencia);
        Task<FaturaCartaoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<FaturaCartaoItemModel>> GetItensAsync(int idFatura, int usuarioId);
        Task<IEnumerable<FaturaCartaoPagamentoModel>> GetPagamentosAsync(int idFatura, int usuarioId);
        Task<decimal> GetValorTotalAsync(int idFatura, int usuarioId);
        Task<decimal> GetValorPagoAsync(int idFatura, int usuarioId);
        Task PagarAsync(int id, int usuarioId, DateTime dataPagamento, int idConta, decimal valor, string descricao);
        Task EstornarPagamentoAsync(int idFatura, int idMovimento, int usuarioId);
        Task<IEnumerable<FaturaCartaoResumoModel>> GetResumoPorCompetenciaAsync(int usuarioId, DateTime competencia);
        Task ExcluirFaturasSemParcelasAsync(int idCartao, int usuarioId);
    }
}
