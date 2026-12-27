using Core.V1.Cadastros.DespesaFixa.Interfaces.Repositories;
using Core.V1.Financeiro.Conta.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Repositories;
using Core.V1.Financeiro.DocumentoFinanceiro.Interfaces.Services;
using Core.V1.Financeiro.DocumentoFinanceiro.Models;
using Core.V1.Financeiro.FluxoCaixa.Interfaces.Repositories;

namespace Core.V1.Financeiro.DocumentoFinanceiro.Services
{
    public class DocumentoFinanceiroService : IDocumentoFinanceiroService
    {
        private readonly IDocumentoFinanceiroRepository _documentoFinanceiroRepository;
        private readonly IDespesaFixaRepository _despesaFixaRepository;
        private readonly IContaRepository _contaRepository;
        private readonly IFluxoCaixaRepository _fluxoCaixaRepository;

        public DocumentoFinanceiroService(
            IDocumentoFinanceiroRepository documentoFinanceiro,
            IDespesaFixaRepository despesaFixaRepository,
            IContaRepository contaRepository,
            IFluxoCaixaRepository fluxoCaixaRepository)
        {
            _documentoFinanceiroRepository = documentoFinanceiro;
            _despesaFixaRepository = despesaFixaRepository;
            _contaRepository = contaRepository;
            _fluxoCaixaRepository = fluxoCaixaRepository;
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
            documentoFinanceiro.DataPagamento = existente.DataPagamento;
            documentoFinanceiro.IdConta = existente.IdConta;

            var atualizados = await _documentoFinanceiroRepository.UpdateAsync(id, documentoFinanceiro);

            if (existente.DataPagamento.HasValue)
            {
                await _fluxoCaixaRepository.UpdateMovimentacaoDocumentoAsync(
                    id,
                    documentoFinanceiro.UsuarioId,
                    existente.DataPagamento.Value,
                    documentoFinanceiro.Valor,
                    documentoFinanceiro.Descricao);
            }

            return atualizados;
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

        public async Task<int> PagamentoAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            var existente = await _documentoFinanceiroRepository.GetByIdAsync(id, documentoFinanceiro.UsuarioId);

            if (!documentoFinanceiro.DataPagamento.HasValue)
            {
                await _documentoFinanceiroRepository.ReabrirAsync(id, documentoFinanceiro.UsuarioId);
                return 1;
            }

            if (!documentoFinanceiro.IdConta.HasValue || documentoFinanceiro.IdConta.Value <= 0)
                throw new InvalidOperationException("Selecione a conta para baixar o documento.");

            if (documentoFinanceiro.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            if (existente.DataPagamento.HasValue)
                throw new InvalidOperationException("Este documento já foi baixado.");

            var conta = await _contaRepository.GetByIdAsync(documentoFinanceiro.IdConta.Value);
            if (conta.UsuarioId != documentoFinanceiro.UsuarioId)
                throw new InvalidOperationException("Conta inválida para o usuário autenticado.");

            var tipo = await _documentoFinanceiroRepository.GetTipoReceitaDespesaAsync(id, documentoFinanceiro.UsuarioId);
            documentoFinanceiro.Descricao = existente.Descricao;

            await _documentoFinanceiroRepository.BaixarAsync(id, documentoFinanceiro, tipo);
            return 1;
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
