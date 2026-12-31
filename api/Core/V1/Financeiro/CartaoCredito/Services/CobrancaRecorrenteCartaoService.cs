using Core.V1.Cadastros.Categoria.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Core.V1.Financeiro.CartaoCredito.Repositories;

namespace Core.V1.Financeiro.CartaoCredito.Services
{
    public class CobrancaRecorrenteCartaoService : ICobrancaRecorrenteCartaoService
    {
        private readonly ICobrancaRecorrenteCartaoRepository _cobrancaRepository;
        private readonly ICartaoCreditoRepository _cartaoCreditoRepository;
        private readonly IFaturaCartaoRepository _faturaCartaoRepository;
        private readonly ICompraCartaoRepository _compraCartaoRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public CobrancaRecorrenteCartaoService(
            ICobrancaRecorrenteCartaoRepository cobrancaRepository,
            ICartaoCreditoRepository cartaoCreditoRepository,
            IFaturaCartaoRepository faturaCartaoRepository,
            ICompraCartaoRepository compraCartaoRepository,
            ICategoriaRepository categoriaRepository)
        {
            _cobrancaRepository = cobrancaRepository;
            _cartaoCreditoRepository = cartaoCreditoRepository;
            _faturaCartaoRepository = faturaCartaoRepository;
            _compraCartaoRepository = compraCartaoRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<int> AddAsync(CobrancaRecorrenteCartaoModel cobranca)
        {
            await ValidarAsync(cobranca, exigirCartaoAtivo: true);
            cobranca.DataInicio = CartaoCiclo.NormalizarCompetencia(cobranca.DataInicio == default ? DateTime.Today : cobranca.DataInicio);
            cobranca.DataFim = null;
            cobranca.Ativo = true;

            var id = await _cobrancaRepository.AddAsync(cobranca);
            await _cobrancaRepository.AdicionarVigenciaAsync(id, cobranca.DataInicio, cobranca.Valor, cobranca.UsuarioId);
            await GerarCompetenciasRelacionadasAsync(cobranca.IdCartao, cobranca.UsuarioId, cobranca.DataInicio);
            return id;
        }

        public async Task UpdateAsync(int id, CobrancaRecorrenteCartaoModel cobranca)
        {
            var existente = await _cobrancaRepository.GetByIdAsync(id, cobranca.UsuarioId);
            cobranca.IdCartao = existente.IdCartao;
            cobranca.DataInicio = existente.DataInicio;
            cobranca.DataFim = existente.DataFim;
            cobranca.Ativo = existente.Ativo;
            cobranca.Valor = existente.Valor;

            await ValidarAsync(cobranca, exigirCartaoAtivo: false);
            await _cobrancaRepository.UpdateAsync(id, cobranca);
            await AtualizarLancamentosNaoPagosAsync(existente.IdCartao, id, cobranca.UsuarioId, CartaoCiclo.NormalizarCompetencia(DateTime.Today));
        }

        public async Task DeleteAsync(int id, int usuarioId)
        {
            await _cobrancaRepository.GetByIdAsync(id, usuarioId);

            if (await _cobrancaRepository.ExisteLancamentoAsync(id, usuarioId))
                throw new InvalidOperationException("Não é possível excluir uma cobrança recorrente que já possui lançamentos. Desative o cadastro.");

            await _cobrancaRepository.RemoverCompetenciasPuladasAsync(id, usuarioId);
            await _cobrancaRepository.RemoverVigenciasAsync(id, usuarioId);
            await _cobrancaRepository.DeleteAsync(id, usuarioId);
        }

        public Task<CobrancaRecorrenteCartaoModel> GetByIdAsync(int id, int usuarioId)
        {
            return _cobrancaRepository.GetByIdAsync(id, usuarioId);
        }

        public async Task<IEnumerable<CobrancaRecorrenteCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId)
        {
            await _cartaoCreditoRepository.GetByIdAsync(idCartao, usuarioId);
            return await _cobrancaRepository.GetByCartaoAsync(idCartao, usuarioId);
        }

        public async Task ReajustarAsync(int id, CobrancaRecorrenteReajusteRequest reajuste)
        {
            if (reajuste.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            var cobranca = await _cobrancaRepository.GetByIdAsync(id, reajuste.UsuarioId);
            if (!cobranca.Ativo)
                throw new InvalidOperationException("Não é possível reajustar uma cobrança recorrente inativa.");

            var competencia = CartaoCiclo.NormalizarCompetencia(reajuste.Competencia == default ? DateTime.Today : reajuste.Competencia);
            if (competencia < CartaoCiclo.NormalizarCompetencia(cobranca.DataInicio))
                throw new InvalidOperationException("A competência do reajuste não pode ser anterior ao início da cobrança.");

            if (cobranca.DataFim.HasValue && competencia > CartaoCiclo.NormalizarCompetencia(cobranca.DataFim.Value))
                throw new InvalidOperationException("A competência do reajuste está fora da vigência da cobrança.");

            await GarantirCompetenciaFaturaAbertaAsync(cobranca, competencia);

            await _cobrancaRepository.AdicionarVigenciaAsync(id, competencia, reajuste.Valor, reajuste.UsuarioId);
            await AtualizarLancamentosNaoPagosAsync(cobranca.IdCartao, id, reajuste.UsuarioId, competencia);
        }

        public async Task DesativarAsync(int id, int usuarioId, bool removerMesVigente)
        {
            var cobranca = await _cobrancaRepository.GetByIdAsync(id, usuarioId);
            var competenciaAtual = CartaoCiclo.NormalizarCompetencia(DateTime.Today);

            cobranca.Ativo = false;
            cobranca.DataFim = removerMesVigente
                ? competenciaAtual.AddMonths(-1)
                : competenciaAtual;

            if (cobranca.DataFim < cobranca.DataInicio)
                cobranca.DataFim = cobranca.DataInicio.AddMonths(-1);

            await _cobrancaRepository.UpdateAsync(id, cobranca);

            var competenciaExclusao = removerMesVigente ? competenciaAtual : competenciaAtual.AddMonths(1);
            await GarantirExclusaoNaoFiqueAbaixoDoPagoAsync(id, competenciaExclusao, usuarioId);
            await _cobrancaRepository.ExcluirLancamentosFaturaAbertaAPartirAsync(id, competenciaExclusao, usuarioId, DateTime.Today);
        }

        public async Task ReativarAsync(int id, int usuarioId)
        {
            var cobranca = await _cobrancaRepository.GetByIdAsync(id, usuarioId);
            var cartao = await _cartaoCreditoRepository.GetByIdAsync(cobranca.IdCartao, usuarioId);
            if (!cartao.Ativo)
                throw new InvalidOperationException("Não é possível reativar uma cobrança em um cartão inativo.");

            cobranca.Ativo = true;
            cobranca.DataFim = null;

            if (CartaoCiclo.NormalizarCompetencia(cobranca.DataInicio) > CartaoCiclo.NormalizarCompetencia(DateTime.Today))
                cobranca.DataInicio = CartaoCiclo.NormalizarCompetencia(DateTime.Today);

            await _cobrancaRepository.UpdateAsync(id, cobranca);
            await GerarCompetenciasRelacionadasAsync(cobranca.IdCartao, usuarioId, DateTime.Today);
        }

        public async Task GerarParaFaturaAsync(int idCartao, int usuarioId, DateTime competenciaFatura)
        {
            var cartao = await _cartaoCreditoRepository.GetByIdAsync(idCartao, usuarioId);
            if (!cartao.Ativo)
                return;

            await _cobrancaRepository.ExcluirLancamentosAntecipadosAsync(idCartao, usuarioId, DateTime.Today);

            var competencia = CartaoCiclo.NormalizarCompetencia(competenciaFatura);
            var faturaExistente = await _faturaCartaoRepository.GetByCartaoCompetenciaAsync(idCartao, usuarioId, competencia);
            if (faturaExistente != null && FaturaCartaoRepository.EstaFechada(faturaExistente.DataFechamento, DateTime.Today))
                return;

            for (var deslocamento = -1; deslocamento <= 1; deslocamento++)
            {
                var mesCobranca = competencia.AddMonths(deslocamento);
                var vigentes = await _cobrancaRepository.GetVigentesPorCartaoAsync(idCartao, usuarioId, mesCobranca);

                foreach (var cobranca in vigentes)
                {
                    var mesDaFatura = CartaoCiclo.EncontrarMesCobrancaDaFatura(
                        competencia,
                        cobranca.DiaCobranca,
                        cartao.DiaFechamento,
                        cartao.DiaVencimento);

                    if (mesDaFatura != mesCobranca)
                        continue;

                    await GerarLancamentoAsync(cartao, cobranca, mesCobranca);
                }
            }
        }

        private async Task GerarCompetenciasRelacionadasAsync(int idCartao, int usuarioId, DateTime referencia)
        {
            var competencia = CartaoCiclo.NormalizarCompetencia(referencia);
            await GerarParaFaturaAsync(idCartao, usuarioId, competencia.AddMonths(-1));
            await GerarParaFaturaAsync(idCartao, usuarioId, competencia);
            await GerarParaFaturaAsync(idCartao, usuarioId, competencia.AddMonths(1));
        }

        private async Task GerarLancamentoAsync(CartaoCreditoModel cartao, CobrancaRecorrenteCartaoModel cobranca, DateTime mesCobranca)
        {
            if (await _cobrancaRepository.CompetenciaFoiPuladaAsync(cobranca.Id, mesCobranca))
                return;

            if (await _cobrancaRepository.GetLancamentoAsync(cobranca.Id, mesCobranca, cobranca.UsuarioId) != null)
                return;

            var valor = await _cobrancaRepository.GetValorVigenteAsync(cobranca.Id, mesCobranca);
            if (valor is null or <= 0)
                return;

            var dataCompra = CartaoCiclo.CalcularDataNoMes(mesCobranca.Year, mesCobranca.Month, cobranca.DiaCobranca);
            if (dataCompra.Date > DateTime.Today)
                return;

            var ciclo = CartaoCiclo.CalcularCicloDaCompra(dataCompra, cartao.DiaFechamento, cartao.DiaVencimento);
            var fatura = await _faturaCartaoRepository.GarantirFaturaAsync(
                cartao.Id,
                cartao.UsuarioId,
                ciclo.Competencia,
                ciclo.DataFechamento,
                ciclo.DataVencimento);

            if (FaturaCartaoRepository.EstaFechada(fatura.DataFechamento, DateTime.Today))
                return;

            var compra = new CompraCartaoModel
            {
                IdCartao = cartao.Id,
                Descricao = cobranca.Descricao,
                IdCategoria = cobranca.IdCategoria,
                DataCompra = dataCompra,
                ValorTotal = valor.Value,
                QuantidadeParcelas = 1,
                UsuarioId = cobranca.UsuarioId,
                IdCobrancaRecorrente = cobranca.Id,
                Competencia = mesCobranca
            };

            var parcelas = new List<ParcelaCartaoModel>
            {
                new()
                {
                    IdFatura = fatura.Id,
                    NumeroParcela = 1,
                    TotalParcelas = 1,
                    Valor = valor.Value,
                    UsuarioId = cobranca.UsuarioId
                }
            };

            try
            {
                await _compraCartaoRepository.AddAsync(compra, parcelas);
            }
            catch (Npgsql.PostgresException ex) when (ex.SqlState == Npgsql.PostgresErrorCodes.UniqueViolation)
            {
                // Outra requisição gerou o mesmo lançamento.
            }
        }

        private async Task AtualizarLancamentosNaoPagosAsync(int idCartao, int idCobranca, int usuarioId, DateTime competenciaMinima)
        {
            var cartao = await _cartaoCreditoRepository.GetByIdAsync(idCartao, usuarioId);
            var cobranca = await _cobrancaRepository.GetByIdAsync(idCobranca, usuarioId);
            var lancamentos = await _cobrancaRepository.GetLancamentosFaturaAbertaAPartirAsync(idCobranca, competenciaMinima, usuarioId, DateTime.Today);

            foreach (var lancamento in lancamentos)
            {
                var valor = await _cobrancaRepository.GetValorVigenteAsync(idCobranca, lancamento.Competencia) ?? lancamento.Valor;
                var dataCompra = CartaoCiclo.CalcularDataNoMes(lancamento.Competencia.Year, lancamento.Competencia.Month, cobranca.DiaCobranca);
                var ciclo = CartaoCiclo.CalcularCicloDaCompra(dataCompra, cartao.DiaFechamento, cartao.DiaVencimento);
                var fatura = await _faturaCartaoRepository.GarantirFaturaAsync(
                    cartao.Id,
                    usuarioId,
                    ciclo.Competencia,
                    ciclo.DataFechamento,
                    ciclo.DataVencimento);

                if (FaturaCartaoRepository.EstaFechada(fatura.DataFechamento, DateTime.Today))
                    continue;

                var valorPago = await _faturaCartaoRepository.GetValorPagoAsync(fatura.Id, usuarioId);
                var valorTotal = await _faturaCartaoRepository.GetValorTotalAsync(fatura.Id, usuarioId);
                var novoTotal = valorTotal - lancamento.Valor + valor;
                if (novoTotal < valorPago)
                    throw new InvalidOperationException("Não é possível reduzir o total da fatura abaixo do valor já pago.");

                await _cobrancaRepository.AtualizarLancamentoAsync(
                    lancamento.IdCompra,
                    usuarioId,
                    cobranca.Descricao,
                    cobranca.IdCategoria,
                    dataCompra,
                    valor,
                    fatura.Id);
            }
        }

        private async Task GarantirExclusaoNaoFiqueAbaixoDoPagoAsync(int idCobranca, DateTime competencia, int usuarioId)
        {
            var lancamentos = await _cobrancaRepository.GetLancamentosFaturaAbertaAPartirAsync(idCobranca, competencia, usuarioId, DateTime.Today);
            foreach (var grupo in lancamentos.GroupBy(lancamento => lancamento.IdFatura))
            {
                var valorTotal = await _faturaCartaoRepository.GetValorTotalAsync(grupo.Key, usuarioId);
                var valorPago = await _faturaCartaoRepository.GetValorPagoAsync(grupo.Key, usuarioId);
                var novoTotal = valorTotal - grupo.Sum(lancamento => lancamento.Valor);
                if (novoTotal < valorPago)
                    throw new InvalidOperationException("Não é possível reduzir o total da fatura abaixo do valor já pago.");
            }
        }

        private async Task GarantirCompetenciaFaturaAbertaAsync(CobrancaRecorrenteCartaoModel cobranca, DateTime competencia)
        {
            var lancamento = await _cobrancaRepository.GetLancamentoAsync(cobranca.Id, competencia, cobranca.UsuarioId);
            if (lancamento != null && FaturaCartaoRepository.EstaFechada(lancamento.DataFechamentoFatura, DateTime.Today))
                throw new InvalidOperationException("Não é possível reajustar uma competência cuja fatura já foi fechada.");

            var cartao = await _cartaoCreditoRepository.GetByIdAsync(cobranca.IdCartao, cobranca.UsuarioId);
            var dataCompra = CartaoCiclo.CalcularDataNoMes(competencia.Year, competencia.Month, cobranca.DiaCobranca);
            var ciclo = CartaoCiclo.CalcularCicloDaCompra(dataCompra, cartao.DiaFechamento, cartao.DiaVencimento);
            var fatura = await _faturaCartaoRepository.GetByCartaoCompetenciaAsync(cartao.Id, cobranca.UsuarioId, ciclo.Competencia);

            if (fatura != null && FaturaCartaoRepository.EstaFechada(fatura.DataFechamento, DateTime.Today))
                throw new InvalidOperationException("Não é possível reajustar uma competência cuja fatura já foi fechada.");
        }

        private async Task ValidarAsync(CobrancaRecorrenteCartaoModel cobranca, bool exigirCartaoAtivo)
        {
            if (string.IsNullOrWhiteSpace(cobranca.Descricao))
                throw new InvalidOperationException("Informe a descrição da cobrança recorrente.");

            if (cobranca.Valor <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            if (cobranca.DiaCobranca is < 1 or > 28)
                throw new InvalidOperationException("Informe o dia da cobrança entre 1 e 28.");

            if (cobranca.IdCategoria <= 0)
                throw new InvalidOperationException("Selecione a categoria da cobrança.");

            cobranca.Descricao = cobranca.Descricao.Trim();

            var cartao = await _cartaoCreditoRepository.GetByIdAsync(cobranca.IdCartao, cobranca.UsuarioId);
            if (exigirCartaoAtivo && !cartao.Ativo)
                throw new InvalidOperationException("Não é possível cadastrar cobrança recorrente em um cartão inativo.");

            var categoria = await _categoriaRepository.GetByIdAsync(cobranca.IdCategoria, cobranca.UsuarioId);
            if (categoria.IdTipoReceitaDespesa != 2)
                throw new InvalidOperationException("Selecione uma categoria de despesa.");
        }
    }
}
