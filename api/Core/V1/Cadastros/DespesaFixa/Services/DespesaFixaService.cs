using Core.V1.Cadastros.DespesaFixa.Interfaces.Repositories;
using Core.V1.Cadastros.DespesaFixa.Interfaces.Services;
using Core.V1.Cadastros.DespesaFixa.Models;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Services;

namespace Core.V1.Cadastros.DespesaFixa.Services
{
    public class DespesaFixaService : IDespesaFixaService
    {
        private readonly IDespesaFixaRepository _despesaFixaRepository;
        private readonly IDocumentoFinanceiroRepository _documentoFinanceiroRepository;
        private readonly IDocumentoFinanceiroService _documentoFinanceiroService;

        public DespesaFixaService(
            IDespesaFixaRepository despesaFixaRepository,
            IDocumentoFinanceiroRepository documentoFinanceiroRepository,
            IDocumentoFinanceiroService documentoFinanceiroService)
        {
            _despesaFixaRepository = despesaFixaRepository;
            _documentoFinanceiroRepository = documentoFinanceiroRepository;
            _documentoFinanceiroService = documentoFinanceiroService;
        }

        public async Task<int> AddAsync(DespesaFixaModel despesaFixa)
        {
            Validar(despesaFixa);
            despesaFixa.DataInicio = NormalizarCompetencia(despesaFixa.DataInicio);
            despesaFixa.DataFim = despesaFixa.DataFim.HasValue ? NormalizarCompetencia(despesaFixa.DataFim.Value) : null;
            despesaFixa.Ativo = true;

            var id = await _despesaFixaRepository.AddAsync(despesaFixa);
            await GerarCompetenciasAbertasAsync(despesaFixa.UsuarioId);
            return id;
        }

        public async Task<int> UpdateAsync(int id, DespesaFixaModel despesaFixa)
        {
            Validar(despesaFixa);

            var existente = await _despesaFixaRepository.GetByIdAsync(id, despesaFixa.UsuarioId);
            despesaFixa.DataInicio = NormalizarCompetencia(despesaFixa.DataInicio);
            despesaFixa.DataFim = despesaFixa.Ativo
                ? null
                : (despesaFixa.DataFim.HasValue ? NormalizarCompetencia(despesaFixa.DataFim.Value) : existente.DataFim);

            var resultado = await _despesaFixaRepository.UpdateAsync(id, despesaFixa);

            if (despesaFixa.Ativo)
            {
                var competenciaAtual = NormalizarCompetencia(DateTime.Today);
                await _documentoFinanceiroRepository.AtualizarProjecoesNaoAjustadasAsync(
                    despesaFixa.UsuarioId,
                    id,
                    despesaFixa.Descricao,
                    despesaFixa.IdCategoria,
                    despesaFixa.Valor,
                    despesaFixa.DiaVencimento,
                    competenciaAtual);

                await GerarCompetenciasAbertasAsync(despesaFixa.UsuarioId);
            }

            return resultado;
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            await _despesaFixaRepository.GetByIdAsync(id, usuarioId);

            if (await _despesaFixaRepository.ExisteLancamentoAsync(id, usuarioId))
                throw new InvalidOperationException("Não é possível excluir uma despesa fixa que já possui lançamentos. Desative o cadastro.");

            await _despesaFixaRepository.RemoverCompetenciasPuladasAsync(id, usuarioId);
            return await _despesaFixaRepository.DeleteAsync(id, usuarioId);
        }

        public async Task<DespesaFixaModel> GetByIdAsync(int id, int usuarioId)
        {
            return await _despesaFixaRepository.GetByIdAsync(id, usuarioId);
        }

        public async Task<IEnumerable<DespesaFixaModel>> GetAllAsync(int usuarioId)
        {
            return await _despesaFixaRepository.GetAllAsync(usuarioId);
        }

        public async Task DesativarAsync(int id, int usuarioId, bool removerMesVigente)
        {
            var despesaFixa = await _despesaFixaRepository.GetByIdAsync(id, usuarioId);
            var competenciaAtual = NormalizarCompetencia(DateTime.Today);

            despesaFixa.Ativo = false;
            despesaFixa.DataFim = removerMesVigente
                ? competenciaAtual.AddMonths(-1)
                : competenciaAtual;

            if (despesaFixa.DataFim < despesaFixa.DataInicio)
                despesaFixa.DataFim = despesaFixa.DataInicio.AddMonths(-1);

            await _despesaFixaRepository.UpdateAsync(id, despesaFixa);

            var competenciaExclusao = removerMesVigente ? competenciaAtual : competenciaAtual.AddMonths(1);
            await _documentoFinanceiroRepository.ExcluirProjecoesPendentesAsync(usuarioId, id, competenciaExclusao);
        }

        public async Task ReativarAsync(int id, int usuarioId)
        {
            var despesaFixa = await _despesaFixaRepository.GetByIdAsync(id, usuarioId);
            despesaFixa.Ativo = true;
            despesaFixa.DataFim = null;

            if (NormalizarCompetencia(despesaFixa.DataInicio) > NormalizarCompetencia(DateTime.Today))
                despesaFixa.DataInicio = NormalizarCompetencia(DateTime.Today);

            await _despesaFixaRepository.UpdateAsync(id, despesaFixa);
            await GerarCompetenciasAbertasAsync(usuarioId);
        }

        private async Task GerarCompetenciasAbertasAsync(int usuarioId)
        {
            await _documentoFinanceiroService.GerarProjecoesAsync(usuarioId, DateTime.Today);
        }

        private static void Validar(DespesaFixaModel despesaFixa)
        {
            if (string.IsNullOrWhiteSpace(despesaFixa.Descricao))
                throw new InvalidOperationException("Informe a descrição da despesa fixa.");

            if (despesaFixa.IdCategoria <= 0)
                throw new InvalidOperationException("Informe a categoria da despesa fixa.");

            if (despesaFixa.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            if (despesaFixa.DiaVencimento < 1 || despesaFixa.DiaVencimento > 31)
                throw new InvalidOperationException("O dia de vencimento deve estar entre 1 e 31.");
        }

        private static DateTime NormalizarCompetencia(DateTime data)
        {
            return new DateTime(data.Year, data.Month, 1);
        }
    }
}
