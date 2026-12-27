using Core.V1.Financeiro.Conta.Interfaces.Repositories;
using Core.V1.Financeiro.FluxoCaixa.Interfaces.Repositories;
using Core.V1.Financeiro.FluxoCaixa.Interfaces.Services;
using Core.V1.Financeiro.FluxoCaixa.Models;

namespace Core.V1.Financeiro.FluxoCaixa.Services
{
    public class FluxoCaixaService : IFluxoCaixaService
    {
        private readonly IFluxoCaixaRepository _fluxoCaixaRepository;
        private readonly IContaRepository _contaRepository;

        public FluxoCaixaService(IFluxoCaixaRepository fluxoCaixaRepository, IContaRepository contaRepository)
        {
            _fluxoCaixaRepository = fluxoCaixaRepository;
            _contaRepository = contaRepository;
        }

        public async Task<FluxoCaixaModel> GetAsync(int usuarioId, DateTime competencia, int? idConta)
        {
            if (idConta.HasValue)
                await GarantirContaDoUsuarioAsync(idConta.Value, usuarioId);

            var inicio = new DateTime(competencia.Year, competencia.Month, 1);
            var fim = inicio.AddMonths(1);

            var movimentos = (await _fluxoCaixaRepository.GetMovimentosAsync(usuarioId, inicio, fim, idConta)).ToList();
            var saldoAnterior = await _fluxoCaixaRepository.GetSaldoAnteriorAsync(usuarioId, inicio, idConta);

            var movimentosTotais = idConta.HasValue
                ? movimentos
                : movimentos.Where(movimento =>
                    movimento.Tipo != "TransferenciaEntrada" &&
                    movimento.Tipo != "TransferenciaSaida").ToList();

            var entradas = movimentosTotais.Where(movimento => movimento.Entrada).Sum(movimento => movimento.Valor);
            var saidas = movimentosTotais.Where(movimento => !movimento.Entrada).Sum(movimento => movimento.Valor);

            return new FluxoCaixaModel
            {
                SaldoAnterior = saldoAnterior,
                Entradas = entradas,
                Saidas = saidas,
                SaldoFinal = saldoAnterior + entradas - saidas,
                Movimentos = movimentos
            };
        }

        public async Task<int> AddAjusteAsync(AjusteContaRequest ajuste)
        {
            await GarantirContaDoUsuarioAsync(ajuste.IdConta, ajuste.UsuarioId);

            if (ajuste.Valor <= 0)
                throw new InvalidOperationException("Informe um valor de ajuste maior que zero.");

            if (string.IsNullOrWhiteSpace(ajuste.Descricao))
                throw new InvalidOperationException("Informe a descrição do ajuste.");

            ajuste.Tipo = NormalizarTipoAjuste(ajuste.Tipo);
            ajuste.Descricao = ajuste.Descricao.Trim();

            return await _fluxoCaixaRepository.AddAjusteAsync(ajuste);
        }

        public async Task<int> DeleteAjusteAsync(int id, int usuarioId)
        {
            var ajuste = await _fluxoCaixaRepository.GetAjusteByIdAsync(id, usuarioId);
            if (ajuste == null)
                throw new KeyNotFoundException("Ajuste não encontrado.");

            return await _fluxoCaixaRepository.DeleteAjusteAsync(id, usuarioId);
        }

        public async Task<int> AddTransferenciaAsync(TransferenciaContaRequest transferencia)
        {
            if (transferencia.IdContaOrigem == transferencia.IdContaDestino)
                throw new InvalidOperationException("A conta de origem deve ser diferente da conta de destino.");

            if (transferencia.Valor <= 0)
                throw new InvalidOperationException("Informe um valor de transferência maior que zero.");

            if (string.IsNullOrWhiteSpace(transferencia.Descricao))
                throw new InvalidOperationException("Informe a descrição da transferência.");

            await GarantirContaDoUsuarioAsync(transferencia.IdContaOrigem, transferencia.UsuarioId);
            await GarantirContaDoUsuarioAsync(transferencia.IdContaDestino, transferencia.UsuarioId);

            transferencia.Descricao = transferencia.Descricao.Trim();
            return await _fluxoCaixaRepository.AddTransferenciaAsync(transferencia);
        }

        public async Task<int> DeleteTransferenciaAsync(int id, int usuarioId)
        {
            if (!await _fluxoCaixaRepository.TransferenciaPertenceAoUsuarioAsync(id, usuarioId))
                throw new KeyNotFoundException("Transferência não encontrada.");

            return await _fluxoCaixaRepository.DeleteTransferenciaAsync(id, usuarioId);
        }

        private async Task GarantirContaDoUsuarioAsync(int idConta, int usuarioId)
        {
            var conta = await _contaRepository.GetByIdAsync(idConta);
            if (conta.UsuarioId != usuarioId)
                throw new InvalidOperationException("Conta inválida para o usuário autenticado.");
        }

        private static string NormalizarTipoAjuste(string tipo)
        {
            if (string.Equals(tipo, "Entrada", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tipo, "AjusteEntrada", StringComparison.OrdinalIgnoreCase))
                return "AjusteEntrada";

            if (string.Equals(tipo, "Saida", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tipo, "Saída", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(tipo, "AjusteSaida", StringComparison.OrdinalIgnoreCase))
                return "AjusteSaida";

            throw new InvalidOperationException("Informe se o ajuste é de entrada ou saída.");
        }
    }
}
