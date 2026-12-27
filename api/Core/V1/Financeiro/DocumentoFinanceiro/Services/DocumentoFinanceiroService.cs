using Core.V1.Cadastros.DespesaFixa.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Services;
using Core.V1.Financeiro.DocumentoFinanceiro.Models;

namespace Core.V1.Financeiro.DocumentoFinanceiro.Services
{
    public class DocumentoFinanceiroService : IDocumentoFinanceiroService
    {
        private readonly IDocumentoFinanceiroRepository _documentoFinanceiroRepository;
        private readonly IDespesaFixaRepository _despesaFixaRepository;

        public DocumentoFinanceiroService(
            IDocumentoFinanceiroRepository documentoFinanceiro,
            IDespesaFixaRepository despesaFixaRepository)
        {
            _documentoFinanceiroRepository = documentoFinanceiro;
            _despesaFixaRepository = despesaFixaRepository;
        }

        public async Task<int> AddAsync(DocumentoFinanceiroModel documentoFinanceiro)
        {            
            return await _documentoFinanceiroRepository.AddAsync(documentoFinanceiro);
        }
        
        public async Task<int> UpdateAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            var existente = await _documentoFinanceiroRepository.GetByIdAsync(id, documentoFinanceiro.UsuarioId);

            documentoFinanceiro.IdDespesaFixa = existente.IdDespesaFixa;
            documentoFinanceiro.Competencia = existente.Competencia;
            documentoFinanceiro.AjustadoManualmente = existente.IdDespesaFixa.HasValue || existente.AjustadoManualmente;

            return await _documentoFinanceiroRepository.UpdateAsync(id, documentoFinanceiro);
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            var documento = await _documentoFinanceiroRepository.GetByIdAsync(id, usuarioId);

            if (documento.IdDespesaFixa.HasValue && documento.Competencia.HasValue)
            {
                await _despesaFixaRepository.RegistrarCompetenciaPuladaAsync(
                    documento.IdDespesaFixa.Value,
                    documento.Competencia.Value,
                    usuarioId);
            }

            return await _documentoFinanceiroRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<DocumentoFinanceiroModel>> GetAllAsync(int usuarioId, string tipoReceitaDespesa, DateTime? competencia = null)
        {
            if (string.Equals(tipoReceitaDespesa, "Despesa", StringComparison.OrdinalIgnoreCase))
            {
                var competenciaGeracao = NormalizarCompetencia(competencia ?? DateTime.Today);
                var competenciaAtual = NormalizarCompetencia(DateTime.Today);

                if (competenciaGeracao >= competenciaAtual)
                    await GerarProjecoesAsync(usuarioId, competenciaGeracao);
                else if (!competencia.HasValue)
                    await GerarProjecoesAsync(usuarioId, competenciaAtual);
            }

            return await _documentoFinanceiroRepository.GetAllAsync(usuarioId, tipoReceitaDespesa, competencia.HasValue ? NormalizarCompetencia(competencia.Value) : null);
        }

        public async Task<DocumentoFinanceiroModel> GetByIdAsync(int id, int usuarioId)
        {
            return await _documentoFinanceiroRepository.GetByIdAsync(id, usuarioId);
        }

        public Task<int> PagamentoAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            return _documentoFinanceiroRepository.PagamentoAsync(id, documentoFinanceiro);
        }

        public async Task GerarProjecoesAsync(int usuarioId, DateTime competencia)
        {
            var competenciaNormalizada = NormalizarCompetencia(competencia);
            var competenciaAtual = NormalizarCompetencia(DateTime.Today);

            if (competenciaNormalizada < competenciaAtual)
                return;

            var despesasFixas = await _despesaFixaRepository.GetVigentesAsync(usuarioId, competenciaNormalizada);

            foreach (var despesaFixa in despesasFixas)
            {
                if (await _despesaFixaRepository.CompetenciaFoiPuladaAsync(despesaFixa.Id, competenciaNormalizada))
                    continue;

                if (await _documentoFinanceiroRepository.ExisteProjecaoAsync(usuarioId, despesaFixa.Id, competenciaNormalizada))
                    continue;

                var dia = Math.Min(despesaFixa.DiaVencimento, DateTime.DaysInMonth(competenciaNormalizada.Year, competenciaNormalizada.Month));

                var projecao = new DocumentoFinanceiroModel
                {
                    DataDocumento = DateTime.Today,
                    NumeroDocumento = $"FIXA-{despesaFixa.Id}-{competenciaNormalizada:yyyyMM}",
                    Descricao = despesaFixa.Descricao,
                    IdCategoria = despesaFixa.IdCategoria,
                    Valor = despesaFixa.Valor,
                    DataVencimento = new DateTime(competenciaNormalizada.Year, competenciaNormalizada.Month, dia),
                    DataPagamento = null,
                    UsuarioId = usuarioId,
                    IdDespesaFixa = despesaFixa.Id,
                    Competencia = competenciaNormalizada,
                    AjustadoManualmente = false
                };

                await _documentoFinanceiroRepository.AddAsync(projecao);
            }
        }

        private static DateTime NormalizarCompetencia(DateTime data)
        {
            return new DateTime(data.Year, data.Month, 1);
        }
    }
}
