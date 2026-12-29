using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Services
{
    public interface ICobrancaRecorrenteCartaoService
    {
        Task<int> AddAsync(CobrancaRecorrenteCartaoModel cobranca);
        Task UpdateAsync(int id, CobrancaRecorrenteCartaoModel cobranca);
        Task DeleteAsync(int id, int usuarioId);
        Task<CobrancaRecorrenteCartaoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId);
        Task ReajustarAsync(int id, CobrancaRecorrenteReajusteRequest reajuste);
        Task DesativarAsync(int id, int usuarioId, bool removerMesVigente);
        Task ReativarAsync(int id, int usuarioId);
        Task GerarParaFaturaAsync(int idCartao, int usuarioId, DateTime competenciaFatura);
    }
}
