using Core.V1.Financeiro.CartaoCredito.Models;

namespace Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories
{
    public interface ICobrancaRecorrenteCartaoRepository
    {
        Task<int> AddAsync(CobrancaRecorrenteCartaoModel cobranca);
        Task UpdateAsync(int id, CobrancaRecorrenteCartaoModel cobranca);
        Task DeleteAsync(int id, int usuarioId);
        Task<CobrancaRecorrenteCartaoModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId);
        Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetVigentesPorCartaoAsync(int idCartao, int usuarioId, DateTime competenciaCobranca);
        Task<bool> PossuiPorCartaoAsync(int idCartao, int usuarioId);
        Task<bool> ExisteLancamentoAsync(int idCobranca, int usuarioId);
        Task AdicionarVigenciaAsync(int idCobranca, DateTime competencia, decimal valor, int usuarioId);
        Task<decimal?> GetValorVigenteAsync(int idCobranca, DateTime competencia);
        Task<bool> CompetenciaFoiPuladaAsync(int idCobranca, DateTime competencia);
        Task RegistrarCompetenciaPuladaAsync(int idCobranca, DateTime competencia, int usuarioId);
        Task RemoverCompetenciasPuladasAsync(int idCobranca, int usuarioId);
        Task RemoverVigenciasAsync(int idCobranca, int usuarioId);
        Task<CobrancaRecorrenteLancamentoModel?> GetLancamentoAsync(int idCobranca, DateTime competencia, int usuarioId);
        Task<IEnumerable<CobrancaRecorrenteLancamentoModel>> GetLancamentosFaturaAbertaAPartirAsync(int idCobranca, DateTime competencia, int usuarioId, DateTime hoje);
        Task AtualizarLancamentoAsync(int idCompra, int usuarioId, string descricao, int idCategoria, DateTime dataCompra, decimal valor, int idFatura);
        Task ExcluirLancamentosFaturaAbertaAPartirAsync(int idCobranca, DateTime competencia, int usuarioId, DateTime hoje);
        Task ExcluirLancamentosAntecipadosAsync(int idCartao, int usuarioId, DateTime dataReferencia);
    }
}
