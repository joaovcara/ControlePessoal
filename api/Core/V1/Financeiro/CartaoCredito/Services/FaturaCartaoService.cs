using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Core.V1.Financeiro.CartaoCredito.Repositories;
using Core.V1.Financeiro.Conta.Interfaces.Repositories;

namespace Core.V1.Financeiro.CartaoCredito.Services
{
    public class FaturaCartaoService : IFaturaCartaoService
    {
        private readonly IFaturaCartaoRepository _faturaCartaoRepository;
        private readonly ICartaoCreditoRepository _cartaoCreditoRepository;
        private readonly IContaRepository _contaRepository;
        private readonly ICobrancaRecorrenteCartaoService _cobrancaRecorrenteService;

        public FaturaCartaoService(
            IFaturaCartaoRepository faturaCartaoRepository,
            ICartaoCreditoRepository cartaoCreditoRepository,
            IContaRepository contaRepository,
            ICobrancaRecorrenteCartaoService cobrancaRecorrenteService)
        {
            _faturaCartaoRepository = faturaCartaoRepository;
            _cartaoCreditoRepository = cartaoCreditoRepository;
            _contaRepository = contaRepository;
            _cobrancaRecorrenteService = cobrancaRecorrenteService;
        }

        public async Task<FaturaCartaoModel> GetAsync(int idCartao, int usuarioId, DateTime competencia)
        {
            var cartao = await _cartaoCreditoRepository.GetByIdAsync(idCartao, usuarioId);
            var competenciaNormalizada = CartaoCiclo.NormalizarCompetencia(competencia);
            var datas = CartaoCiclo.CalcularDatasDaCompetencia(competenciaNormalizada, cartao.DiaFechamento, cartao.DiaVencimento);

            var fatura = await _faturaCartaoRepository.GarantirFaturaAsync(
                idCartao,
                usuarioId,
                competenciaNormalizada,
                datas.DataFechamento,
                datas.DataVencimento);

            await _cobrancaRecorrenteService.GerarParaFaturaAsync(idCartao, usuarioId, competenciaNormalizada);

            fatura.Itens = await _faturaCartaoRepository.GetItensAsync(fatura.Id, usuarioId);
            fatura.ValorTotal = await _faturaCartaoRepository.GetValorTotalAsync(fatura.Id, usuarioId);
            fatura.LimiteUsado = await _cartaoCreditoRepository.GetLimiteUsadoAsync(idCartao, usuarioId);
            fatura.LimiteDisponivel = cartao.Limite - fatura.LimiteUsado;
            fatura.Limite = cartao.Limite;
            fatura.IdContaPagamento = cartao.IdContaPagamento;
            fatura.DescricaoCartao = cartao.Descricao;
            fatura.Status = FaturaCartaoRepository.CalcularStatus(fatura.DataPagamento, fatura.DataFechamento, DateTime.Today);
            return fatura;
        }

        public async Task PagarAsync(int id, FaturaPagamentoRequest pagamento)
        {
            var fatura = await _faturaCartaoRepository.GetByIdAsync(id, pagamento.UsuarioId);
            if (fatura.DataPagamento.HasValue)
                throw new InvalidOperationException("Esta fatura já foi paga.");

            if (pagamento.IdConta <= 0)
                throw new InvalidOperationException("Selecione a conta para pagar a fatura.");

            var conta = await _contaRepository.GetByIdAsync(pagamento.IdConta);
            if (conta.UsuarioId != pagamento.UsuarioId)
                throw new InvalidOperationException("Conta inválida para o usuário autenticado.");

            var valor = await _faturaCartaoRepository.GetValorTotalAsync(id, pagamento.UsuarioId);
            if (valor <= 0)
                throw new InvalidOperationException("Não há valor para pagar nesta fatura.");

            var dataPagamento = pagamento.DataPagamento == default ? DateTime.Today : pagamento.DataPagamento;
            var descricao = $"Fatura {fatura.DescricaoCartao} {fatura.Competencia:MM/yyyy}";

            await _faturaCartaoRepository.PagarAsync(id, pagamento.UsuarioId, dataPagamento, pagamento.IdConta, valor, descricao);
        }

        public async Task ReabrirAsync(int id, int usuarioId)
        {
            var fatura = await _faturaCartaoRepository.GetByIdAsync(id, usuarioId);
            if (!fatura.DataPagamento.HasValue)
                throw new InvalidOperationException("Esta fatura ainda não foi paga.");

            await _faturaCartaoRepository.ReabrirAsync(id, usuarioId);
        }

        public async Task<FaturaCartaoDashboardModel> GetDashboardAsync(int usuarioId, DateTime competencia)
        {
            var competenciaNormalizada = CartaoCiclo.NormalizarCompetencia(competencia);
            var cartoes = await _cartaoCreditoRepository.GetAllAsync(usuarioId);

            foreach (var cartao in cartoes)
            {
                var datas = CartaoCiclo.CalcularDatasDaCompetencia(competenciaNormalizada, cartao.DiaFechamento, cartao.DiaVencimento);
                await _faturaCartaoRepository.GarantirFaturaAsync(
                    cartao.Id,
                    usuarioId,
                    competenciaNormalizada,
                    datas.DataFechamento,
                    datas.DataVencimento);

                await _cobrancaRecorrenteService.GerarParaFaturaAsync(cartao.Id, usuarioId, competenciaNormalizada);
            }

            var faturas = (await _faturaCartaoRepository.GetResumoPorCompetenciaAsync(usuarioId, competenciaNormalizada)).ToList();

            return new FaturaCartaoDashboardModel
            {
                TotalFaturas = faturas.Sum(fatura => fatura.ValorTotal),
                Faturas = faturas,
                FaturasAbertas = faturas.Where(fatura => !fatura.DataPagamento.HasValue).ToList()
            };
        }
    }
}
