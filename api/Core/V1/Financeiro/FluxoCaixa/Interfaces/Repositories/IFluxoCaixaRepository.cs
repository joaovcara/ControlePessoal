using Core.V1.Financeiro.FluxoCaixa.Models;

namespace Core.V1.Financeiro.FluxoCaixa.Interfaces.Repositories
{
    public interface IFluxoCaixaRepository
    {
        Task<IEnumerable<MovimentacaoContaModel>> GetMovimentosAsync(int usuarioId, DateTime inicio, DateTime fim, int? idConta);
        Task<decimal> GetSaldoAnteriorAsync(int usuarioId, DateTime inicio, int? idConta);
        Task<int> AddAjusteAsync(AjusteContaRequest ajuste);
        Task<MovimentacaoContaModel?> GetAjusteByIdAsync(int id, int usuarioId);
        Task<int> DeleteAjusteAsync(int id, int usuarioId);
        Task<int> AddTransferenciaAsync(TransferenciaContaRequest transferencia);
        Task<int> DeleteTransferenciaAsync(int id, int usuarioId);
        Task<bool> TransferenciaPertenceAoUsuarioAsync(int id, int usuarioId);
        Task AddMovimentacaoDocumentoAsync(MovimentacaoContaModel movimentacao);
        Task UpdateMovimentacaoDocumentoAsync(int idDocumentoFinanceiro, int usuarioId, DateTime data, decimal valor, string descricao);
        Task DeleteMovimentacaoDocumentoAsync(int idDocumentoFinanceiro, int usuarioId);
        Task<bool> ContaPossuiVinculoAsync(int idConta, int usuarioId);
    }
}
