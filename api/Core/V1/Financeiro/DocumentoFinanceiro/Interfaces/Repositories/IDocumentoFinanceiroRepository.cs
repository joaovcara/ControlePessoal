using Core.V1.Financeiro.DocumentoFinanceiro.Models;

namespace Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Repositories
{
    public interface IDocumentoFinanceiroRepository
    {
        Task<int> AddAsync(DocumentoFinanceiroModel documentoFinanceiro);
        Task AddParceladoAsync(IEnumerable<DocumentoFinanceiroModel> parcelas);
        Task<int> UpdateAsync(int id, DocumentoFinanceiroModel documentoFinanceiro);
        Task<int> DeleteAsync(int id);
        Task<IEnumerable<DocumentoFinanceiroModel>> GetPendentesPorParcelamentoAsync(Guid idParcelamento, int usuarioId);
        Task<IEnumerable<DocumentoFinanceiroModel>> GetAllAsync(int usuarioId, string tipoReceitaDespesa, DateTime? competencia = null);
        Task<DocumentoFinanceiroModel> GetByIdAsync(int id, int usuarioId);
        Task<DocumentoFinanceiroModel?> GetByIdAsync(int id);
        Task<int> PagamentoAsync(int id, DocumentoFinanceiroModel documentoFinanceiro);
        Task BaixarAsync(int id, DocumentoFinanceiroModel documentoFinanceiro, string tipoMovimento);
        Task ReabrirAsync(int id, int usuarioId);
        Task<string> GetTipoReceitaDespesaAsync(int id, int usuarioId);
        Task<bool> ExisteProjecaoAsync(int usuarioId, int idDespesaFixa, DateTime competencia);
        Task AtualizarProjecoesNaoAjustadasAsync(int usuarioId, int idDespesaFixa, string descricao, int idCategoria, decimal valor, int diaVencimento, DateTime competenciaMinima);
        Task<int> ExcluirProjecoesPendentesAsync(int usuarioId, int idDespesaFixa, DateTime competenciaMinima);
    }
}
