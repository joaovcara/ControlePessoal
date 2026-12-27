using Core.V1.Cadastros.DespesaFixa.Models;

namespace Core.V1.Cadastros.DespesaFixa.Interfaces.Services
{
    public interface IDespesaFixaService
    {
        Task<int> AddAsync(DespesaFixaModel despesaFixa);
        Task<int> UpdateAsync(int id, DespesaFixaModel despesaFixa);
        Task<int> DeleteAsync(int id, int usuarioId);
        Task<DespesaFixaModel> GetByIdAsync(int id, int usuarioId);
        Task<IEnumerable<DespesaFixaModel>> GetAllAsync(int usuarioId);
        Task DesativarAsync(int id, int usuarioId, bool removerMesVigente);
        Task ReativarAsync(int id, int usuarioId);
    }
}
