using Core.V1.Financeiro.FluxoCaixa.Models;

namespace Core.V1.Financeiro.FluxoCaixa.Interfaces.Services
{
    public interface IFluxoCaixaService
    {
        Task<FluxoCaixaModel> GetAsync(int usuarioId, DateTime competencia, int? idConta);
        Task<int> AddAjusteAsync(AjusteContaRequest ajuste);
        Task<int> DeleteAjusteAsync(int id, int usuarioId);
        Task<int> AddTransferenciaAsync(TransferenciaContaRequest transferencia);
        Task<int> DeleteTransferenciaAsync(int id, int usuarioId);
    }
}
