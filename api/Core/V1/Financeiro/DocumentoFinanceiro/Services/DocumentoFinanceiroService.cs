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
            if (documentoFinanceiro.QuantidadeParcelas.GetValueOrDefault() <= 1)
                return await _documentoFinanceiroRepository.AddAsync(documentoFinanceiro);

            var quantidadeParcelas = documentoFinanceiro.QuantidadeParcelas!.Value;
            if (quantidadeParcelas > 60)
                throw new InvalidOperationException("Informe no máximo 60 parcelas.");

            if (documentoFinanceiro.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            if (string.IsNullOrWhiteSpace(documentoFinanceiro.Descricao))
                throw new InvalidOperationException("Informe a descrição do documento.");

            var idParcelamento = Guid.NewGuid();
            var valorParcela = Math.Round(documentoFinanceiro.Valor / quantidadeParcelas, 2, MidpointRounding.AwayFromZero);
            var parcelas = new List<DocumentoFinanceiroModel>();

            for (var numeroParcela = 1; numeroParcela <= quantidadeParcelas; numeroParcela++)
            {
                var valorAtual = numeroParcela == quantidadeParcelas
                    ? documentoFinanceiro.Valor - (valorParcela * (quantidadeParcelas - 1))
                    : valorParcela;

                parcelas.Add(new DocumentoFinanceiroModel
                {
                    DataDocumento = documentoFinanceiro.DataDocumento,
                    NumeroDocumento = MontarNumeroDocumento(documentoFinanceiro.NumeroDocumento, numeroParcela, quantidadeParcelas),
                    Descricao = $"{documentoFinanceiro.Descricao.Trim()} {numeroParcela}/{quantidadeParcelas}",
                    IdCategoria = documentoFinanceiro.IdCategoria,
                    Valor = valorAtual,
                    DataVencimento = CalcularVencimentoParcela(documentoFinanceiro.DataVencimento, numeroParcela),
                    DataPagamento = null,
                    UsuarioId = documentoFinanceiro.UsuarioId,
                    IdParcelamento = idParcelamento,
                    NumeroParcela = numeroParcela,
                    TotalParcelas = quantidadeParcelas
                });
            }

            await _documentoFinanceiroRepository.AddParceladoAsync(parcelas);
            return quantidadeParcelas;
        }
        
        public async Task<int> UpdateAsync(int id, DocumentoFinanceiroModel documentoFinanceiro)
        {
            var existente = await _documentoFinanceiroRepository.GetByIdAsync(id, documentoFinanceiro.UsuarioId);

            documentoFinanceiro.IdDespesaFixa = existente.IdDespesaFixa;
            documentoFinanceiro.Competencia = existente.Competencia;
            documentoFinanceiro.AjustadoManualmente = existente.IdDespesaFixa.HasValue || existente.AjustadoManualmente;
            documentoFinanceiro.DataPagamento = existente.DataPagamento;
            documentoFinanceiro.IdConta = existente.IdConta;
            documentoFinanceiro.IdParcelamento = existente.IdParcelamento;
            documentoFinanceiro.NumeroParcela = existente.NumeroParcela;
            documentoFinanceiro.TotalParcelas = existente.TotalParcelas;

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

        public async Task<int> DeleteAsync(int id, int usuarioId, bool excluirPendentes = false)
        {
            var documento = await _documentoFinanceiroRepository.GetByIdAsync(id, usuarioId);

            if (documento.IdDespesaFixa.HasValue && documento.Competencia.HasValue)
            {
                await _despesaFixaRepository.RegistrarCompetenciaPuladaAsync(
                    documento.IdDespesaFixa.Value,
                    documento.Competencia.Value,
                    usuarioId);
            }

            if (excluirPendentes && documento.IdParcelamento.HasValue)
            {
                var pendentes = (await _documentoFinanceiroRepository.GetPendentesPorParcelamentoAsync(
                    documento.IdParcelamento.Value,
                    usuarioId)).ToList();

                if (documento.DataPagamento.HasValue && pendentes.All(item => item.Id != documento.Id))
                    pendentes.Add(documento);

                var excluidos = 0;
                foreach (var pendente in pendentes)
                    excluidos += await _documentoFinanceiroRepository.DeleteAsync(pendente.Id);

                return excluidos;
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

        private static DateTime CalcularVencimentoParcela(DateTime primeiroVencimento, int numeroParcela)
        {
            var dataBase = primeiroVencimento.AddMonths(numeroParcela - 1);
            var dia = Math.Min(primeiroVencimento.Day, DateTime.DaysInMonth(dataBase.Year, dataBase.Month));
            return new DateTime(dataBase.Year, dataBase.Month, dia);
        }

        private static string MontarNumeroDocumento(string numeroDocumento, int numeroParcela, int totalParcelas)
        {
            var sufixo = $"{numeroParcela}/{totalParcelas}";
            return string.IsNullOrWhiteSpace(numeroDocumento)
                ? sufixo
                : $"{numeroDocumento.Trim()}-{sufixo}";
        }
    }
}
