using Core.V1.Financeiro.CartaoCredito.Interfaces.Repositories;
using Core.V1.Financeiro.CartaoCredito.Interfaces.Services;
using Core.V1.Financeiro.CartaoCredito.Models;
using Core.V1.Financeiro.Conta.Interfaces.Repositories;

namespace Core.V1.Financeiro.CartaoCredito.Services
{
    public class CartaoCreditoService : ICartaoCreditoService
    {
        private readonly ICartaoCreditoRepository _cartaoCreditoRepository;
        private readonly IFaturaCartaoRepository _faturaCartaoRepository;
        private readonly IContaRepository _contaRepository;
        private readonly ICobrancaRecorrenteCartaoRepository _cobrancaRecorrenteRepository;

        public CartaoCreditoService(
            ICartaoCreditoRepository cartaoCreditoRepository,
            IFaturaCartaoRepository faturaCartaoRepository,
            IContaRepository contaRepository,
            ICobrancaRecorrenteCartaoRepository cobrancaRecorrenteRepository)
        {
            _cartaoCreditoRepository = cartaoCreditoRepository;
            _faturaCartaoRepository = faturaCartaoRepository;
            _contaRepository = contaRepository;
            _cobrancaRecorrenteRepository = cobrancaRecorrenteRepository;
        }

        public async Task<int> AddAsync(CartaoCreditoModel cartao)
        {
            await ValidarAsync(cartao);
            cartao.Ativo = true;
            return await _cartaoCreditoRepository.AddAsync(cartao);
        }

        public async Task<int> UpdateAsync(int id, CartaoCreditoModel cartao)
        {
            await _cartaoCreditoRepository.GetByIdAsync(id, cartao.UsuarioId);
            await ValidarAsync(cartao);

            var atualizados = await _cartaoCreditoRepository.UpdateAsync(id, cartao);
            if (atualizados == 0)
                throw new KeyNotFoundException("Cartão não encontrado.");

            return atualizados;
        }

        public async Task<int> DeleteAsync(int id, int usuarioId)
        {
            await _cartaoCreditoRepository.GetByIdAsync(id, usuarioId);

            if (await _cartaoCreditoRepository.PossuiComprasAsync(id, usuarioId))
                throw new InvalidOperationException("Não é possível excluir um cartão que possui compras.");

            if (await _cobrancaRecorrenteRepository.PossuiPorCartaoAsync(id, usuarioId))
                throw new InvalidOperationException("Não é possível excluir um cartão que possui cobranças recorrentes.");

            if (await _cartaoCreditoRepository.PossuiFaturasFechadasOuPagasAsync(id, usuarioId, DateTime.Today))
                throw new InvalidOperationException("Não é possível excluir um cartão que possui faturas fechadas ou pagamentos.");

            await _faturaCartaoRepository.ExcluirFaturasSemParcelasAsync(id, usuarioId);
            return await _cartaoCreditoRepository.DeleteAsync(id, usuarioId);
        }

        public async Task<CartaoCreditoModel> GetByIdAsync(int id, int usuarioId)
        {
            var cartao = await _cartaoCreditoRepository.GetByIdAsync(id, usuarioId);
            cartao.LimiteUsado = await _cartaoCreditoRepository.GetLimiteUsadoAsync(id, usuarioId);
            cartao.LimiteDisponivel = cartao.Limite - cartao.LimiteUsado;
            return cartao;
        }

        public async Task<IEnumerable<CartaoCreditoModel>> GetAllAsync(int usuarioId)
        {
            return await _cartaoCreditoRepository.GetAllAsync(usuarioId);
        }

        private async Task ValidarAsync(CartaoCreditoModel cartao)
        {
            if (string.IsNullOrWhiteSpace(cartao.Descricao))
                throw new InvalidOperationException("Informe a descrição do cartão.");

            if (cartao.Limite <= 0)
                throw new InvalidOperationException("Informe um limite maior que zero.");

            if (cartao.DiaFechamento is < 1 or > 28)
                throw new InvalidOperationException("Informe o dia de fechamento entre 1 e 28.");

            if (cartao.DiaVencimento is < 1 or > 28)
                throw new InvalidOperationException("Informe o dia de vencimento entre 1 e 28.");

            cartao.Descricao = cartao.Descricao.Trim();

            if (cartao.IdBanco is <= 0)
                cartao.IdBanco = null;

            if (cartao.IdContaPagamento is <= 0)
                cartao.IdContaPagamento = null;

            if (cartao.IdContaPagamento.HasValue)
            {
                var conta = await _contaRepository.GetByIdAsync(cartao.IdContaPagamento.Value);
                if (conta.UsuarioId != cartao.UsuarioId)
                    throw new InvalidOperationException("Conta inválida para o usuário autenticado.");
            }
        }
    }
}
