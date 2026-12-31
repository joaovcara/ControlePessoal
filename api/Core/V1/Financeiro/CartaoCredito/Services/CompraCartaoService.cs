using Core.V1.Cadastros.Categoria.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Core.V1.Financeiro.CartaoCredito.Repositories;

namespace Core.V1.Financeiro.CartaoCredito.Services
{
    public class CompraCartaoService : ICompraCartaoService
    {
        private readonly ICompraCartaoRepository _compraCartaoRepository;
        private readonly ICartaoCreditoRepository _cartaoCreditoRepository;
        private readonly IFaturaCartaoRepository _faturaCartaoRepository;
        private readonly ICategoriaRepository _categoriaRepository;
        private readonly ICobrancaRecorrenteCartaoRepository _cobrancaRecorrenteRepository;

        public CompraCartaoService(
            ICompraCartaoRepository compraCartaoRepository,
            ICartaoCreditoRepository cartaoCreditoRepository,
            IFaturaCartaoRepository faturaCartaoRepository,
            ICategoriaRepository categoriaRepository,
            ICobrancaRecorrenteCartaoRepository cobrancaRecorrenteRepository)
        {
            _compraCartaoRepository = compraCartaoRepository;
            _cartaoCreditoRepository = cartaoCreditoRepository;
            _faturaCartaoRepository = faturaCartaoRepository;
            _categoriaRepository = categoriaRepository;
            _cobrancaRecorrenteRepository = cobrancaRecorrenteRepository;
        }

        public async Task<int> AddAsync(CompraCartaoModel compra)
        {
            var cartao = await ValidarCompraAsync(compra, exigirCartaoAtivo: true);
            await GarantirLimiteAsync(cartao, compra.ValorTotal, 0);

            var parcelas = await MontarParcelasAsync(cartao, compra);
            return await _compraCartaoRepository.AddAsync(compra, parcelas);
        }

        public async Task UpdateAsync(int id, CompraCartaoModel compra)
        {
            var existente = await _compraCartaoRepository.GetByIdAsync(id, compra.UsuarioId);
            compra.IdCartao = existente.IdCartao;

            if (existente.IdCobrancaRecorrente.HasValue)
                throw new InvalidOperationException("Não é possível alterar um lançamento de cobrança recorrente. Use o cadastro da recorrência.");

            if (await _compraCartaoRepository.PossuiParcelaEmFaturaFechadaAsync(id, compra.UsuarioId, DateTime.Today))
                throw new InvalidOperationException("Não é possível alterar uma compra com parcela em fatura fechada.");

            var cartao = await ValidarCompraAsync(compra, exigirCartaoAtivo: false);
            var valorAnterior = await _compraCartaoRepository.GetValorNaoPagoAsync(id, compra.UsuarioId);
            await GarantirLimiteAsync(cartao, compra.ValorTotal, valorAnterior);

            var parcelas = await MontarParcelasAsync(cartao, compra);
            await GarantirTotaisNaoAbaixoDoPagoAsync(id, compra.UsuarioId, parcelas);
            await _compraCartaoRepository.UpdateAsync(id, compra, parcelas);
        }

        public async Task DeleteAsync(int id, int usuarioId)
        {
            var compra = await _compraCartaoRepository.GetByIdAsync(id, usuarioId);

            if (await _compraCartaoRepository.PossuiParcelaEmFaturaFechadaAsync(id, usuarioId, DateTime.Today))
                throw new InvalidOperationException("Não é possível excluir uma compra com parcela em fatura fechada.");

            await GarantirTotaisNaoAbaixoDoPagoAsync(id, usuarioId, []);

            if (compra.IdCobrancaRecorrente.HasValue && compra.Competencia.HasValue)
            {
                await _cobrancaRecorrenteRepository.RegistrarCompetenciaPuladaAsync(
                    compra.IdCobrancaRecorrente.Value,
                    compra.Competencia.Value,
                    usuarioId);
            }

            await _compraCartaoRepository.DeleteAsync(id, usuarioId);
        }

        public Task<CompraCartaoModel> GetByIdAsync(int id, int usuarioId)
        {
            return _compraCartaoRepository.GetByIdAsync(id, usuarioId);
        }

        public async Task<IEnumerable<CompraCartaoModel>> GetByCartaoAsync(int idCartao, int usuarioId)
        {
            await _cartaoCreditoRepository.GetByIdAsync(idCartao, usuarioId);
            return await _compraCartaoRepository.GetByCartaoAsync(idCartao, usuarioId);
        }

        private async Task<CartaoCreditoModel> ValidarCompraAsync(CompraCartaoModel compra, bool exigirCartaoAtivo)
        {
            if (string.IsNullOrWhiteSpace(compra.Descricao))
                throw new InvalidOperationException("Informe a descrição da compra.");

            if (compra.ValorTotal <= 0)
                throw new InvalidOperationException("Informe um valor maior que zero.");

            if (compra.QuantidadeParcelas <= 0)
                compra.QuantidadeParcelas = 1;

            if (compra.QuantidadeParcelas > 60)
                throw new InvalidOperationException("Informe no máximo 60 parcelas.");

            if (compra.IdCategoria <= 0)
                throw new InvalidOperationException("Selecione a categoria da compra.");

            compra.Descricao = compra.Descricao.Trim();
            compra.DataCompra = compra.DataCompra == default ? DateTime.Today : compra.DataCompra.Date;

            var cartao = await _cartaoCreditoRepository.GetByIdAsync(compra.IdCartao, compra.UsuarioId);
            if (exigirCartaoAtivo && !cartao.Ativo)
                throw new InvalidOperationException("Não é possível lançar compras em um cartão inativo.");

            var categoria = await _categoriaRepository.GetByIdAsync(compra.IdCategoria, compra.UsuarioId);
            if (categoria.IdTipoReceitaDespesa != 2)
                throw new InvalidOperationException("Selecione uma categoria de despesa.");

            return cartao;
        }

        private async Task GarantirLimiteAsync(CartaoCreditoModel cartao, decimal valorNovo, decimal valorAnterior)
        {
            var usado = await _cartaoCreditoRepository.GetLimiteUsadoAsync(cartao.Id, cartao.UsuarioId);
            var disponivel = cartao.Limite - usado + valorAnterior;
            if (valorNovo > disponivel)
                throw new InvalidOperationException("A compra ultrapassa o limite disponível do cartão.");
        }

        private async Task GarantirTotaisNaoAbaixoDoPagoAsync(int idCompra, int usuarioId, IEnumerable<ParcelaCartaoModel> novasParcelas)
        {
            var parcelasAtuais = (await _compraCartaoRepository.GetParcelasAsync(idCompra, usuarioId)).ToList();
            var idsFaturas = parcelasAtuais.Select(parcela => parcela.IdFatura)
                .Concat(novasParcelas.Select(parcela => parcela.IdFatura))
                .Distinct();

            foreach (var idFatura in idsFaturas)
            {
                var valorAtual = await _faturaCartaoRepository.GetValorTotalAsync(idFatura, usuarioId);
                var valorPago = await _faturaCartaoRepository.GetValorPagoAsync(idFatura, usuarioId);
                var valorRemovido = parcelasAtuais.Where(parcela => parcela.IdFatura == idFatura).Sum(parcela => parcela.Valor);
                var valorIncluido = novasParcelas.Where(parcela => parcela.IdFatura == idFatura).Sum(parcela => parcela.Valor);
                var novoTotal = valorAtual - valorRemovido + valorIncluido;

                if (novoTotal < valorPago)
                    throw new InvalidOperationException("Não é possível reduzir o total da fatura abaixo do valor já pago.");
            }
        }

        private async Task<List<ParcelaCartaoModel>> MontarParcelasAsync(CartaoCreditoModel cartao, CompraCartaoModel compra)
        {
            var quantidadeParcelas = compra.QuantidadeParcelas;
            var valorParcela = Math.Round(compra.ValorTotal / quantidadeParcelas, 2, MidpointRounding.AwayFromZero);
            var ciclo = CartaoCiclo.CalcularCicloDaCompra(compra.DataCompra, cartao.DiaFechamento, cartao.DiaVencimento);
            var parcelas = new List<ParcelaCartaoModel>();

            for (var numeroParcela = 1; numeroParcela <= quantidadeParcelas; numeroParcela++)
            {
                var valorAtual = numeroParcela == quantidadeParcelas
                    ? compra.ValorTotal - (valorParcela * (quantidadeParcelas - 1))
                    : valorParcela;

                if (valorAtual <= 0)
                    throw new InvalidOperationException("O valor da parcela deve ser maior que zero.");

                var competencia = CartaoCiclo.CalcularCompetenciaParcela(ciclo.Competencia, numeroParcela);
                var datas = CartaoCiclo.CalcularDatasDaCompetencia(competencia, cartao.DiaFechamento, cartao.DiaVencimento);
                var fatura = await _faturaCartaoRepository.GarantirFaturaAsync(
                    cartao.Id,
                    cartao.UsuarioId,
                    competencia,
                    datas.DataFechamento,
                    datas.DataVencimento);

                if (FaturaCartaoRepository.EstaFechada(fatura.DataFechamento, DateTime.Today))
                    throw new InvalidOperationException("Não é possível lançar parcelas em uma fatura já fechada.");

                parcelas.Add(new ParcelaCartaoModel
                {
                    IdFatura = fatura.Id,
                    NumeroParcela = numeroParcela,
                    TotalParcelas = quantidadeParcelas,
                    Valor = valorAtual,
                    UsuarioId = compra.UsuarioId
                });
            }

            return parcelas;
        }
    }
}
