namespace Core.V1.Financeiro.Conta.Models
{
    public class ContaSaldoModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int IdTipoConta { get; set; }
        public string BancoDescricao { get; set; } = string.Empty;
        public string BancoCor { get; set; } = string.Empty;
        public bool ComputaSaldo { get; set; }
        public decimal SaldoInicial { get; set; }
        public decimal Saldo { get; set; }
    }

    public class ContaSaldosResponse
    {
        public IEnumerable<ContaSaldoModel> Contas { get; set; } = [];
        public decimal TotalUnificado { get; set; }
    }
}
