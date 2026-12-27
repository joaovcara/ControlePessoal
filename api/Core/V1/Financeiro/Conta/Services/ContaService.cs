using Core.V1.Financeiro.Conta.Interfaces.Repositories;
using Core.V1.Financeiro.Conta.Interfaces.Services;
using Core.V1.Financeiro.Conta.Models;
using Core.V1.Financeiro.Banco.Models;
using Core.V1.Financeiro.FluxoCaixa.Interfaces.Repositories;

namespace Core.V1.Financeiro.Conta.Services
{
    public class ContaService : IContaService
    {
        private readonly IContaRepository _contaRepository;
        private readonly IFluxoCaixaRepository _fluxoCaixaRepository;

        public ContaService(IContaRepository contaRepository, IFluxoCaixaRepository fluxoCaixaRepository)
        {
            _contaRepository = contaRepository;
            _fluxoCaixaRepository = fluxoCaixaRepository;
        }

        public async Task<int> AddAsync(ContaModel conta)
        {
            return await _contaRepository.AddAsync(conta);
        }

        public async Task<int> UpdateAsync(int id, ContaModel conta)
        {
            return await _contaRepository.UpdateAsync(id, conta);
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            var conta = await _contaRepository.GetByIdAsync(id);
            if (conta.UsuarioId != usuarioId)
                throw new KeyNotFoundException("Conta não encontrada.");

            if (await _fluxoCaixaRepository.ContaPossuiVinculoAsync(id, usuarioId))
                throw new InvalidOperationException("Não é possível excluir uma conta que já possui movimentos ou documentos vinculados.");

            return await _contaRepository.DeleteAsync(id, usuarioId);
        }

        public async Task<ContaModel> GetByIdAsync(int id)
        {
            return await _contaRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<ContaModel>> GetAllAsync(int usuarioId)
        {
            return await _contaRepository.GetAllAsync(usuarioId);
        }

        public async Task<IEnumerable<BancoModel>> GetBancosAsync()
        {
            return await _contaRepository.GetBancoAsync();
        }

        public async Task<IEnumerable<ContaModel>> GetByUsuarioIdAsync(int usuarioId)
        {
            return await _contaRepository.GetByUsuarioIdAsync(usuarioId);
        }

        public async Task<ContaSaldosResponse> GetSaldosAsync(int usuarioId)
        {
            var contas = (await _contaRepository.GetSaldosAsync(usuarioId)).ToList();
            return new ContaSaldosResponse
            {
                Contas = contas,
                TotalUnificado = contas.Where(conta => conta.ComputaSaldo).Sum(conta => conta.Saldo)
            };
        }
    }
}