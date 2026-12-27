namespace Core.V1.Financeiro.FluxoCaixa.Models
{
    public class FluxoCaixaModel
    {
        public decimal SaldoAnterior { get; set; }
        public decimal Entradas { get; set; }
        public decimal Saidas { get; set; }
        public decimal SaldoFinal { get; set; }
        public IEnumerable<MovimentacaoContaModel> Movimentos { get; set; } = [];
    }
}
