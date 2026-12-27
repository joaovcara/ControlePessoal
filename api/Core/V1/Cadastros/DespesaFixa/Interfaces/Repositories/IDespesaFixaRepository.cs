using Core.V1.Cadastros.DespesaFixa.Models;

namespace Core.V1.Cadastros.DespesaFixa.Interfaces.Repositories
{
    public interface IDespesaFixaRepository
    {
        Task<int> AddAsync(DespesaFixaModel despesaFixa);
        Task<int> UpdateAsync(int id, DespesaFixaModel despesaFixa);
        Task<int> DeleteAsync(int id, int usuarioId);
        Task<DespesaFixaModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<DespesaFixaModel>> GetAllAsync(int usuarioId);
        Task<IEnumerable<DespesaFixaModel>> GetVigentesAsync(int usuarioId, DateTime competencia);
        Task<bool> ExisteLancamentoAsync(int id, int usuarioId);
        Task<bool> CompetenciaFoiPuladaAsync(int idDespesaFixa, DateTime competencia);
        Task RegistrarCompetenciaPuladaAsync(int idDespesaFixa, DateTime competencia, int usuarioId);
        Task RemoverCompetenciasPuladasAsync(int idDespesaFixa, int usuarioId);
    }
}
