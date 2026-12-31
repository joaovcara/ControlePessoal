namespace Core.V1.Financeiro.CartaoCredito.Models
{
    public class FaturaCartaoModel
    {
        public int Id { get; set; }
        public int IdCartao { get; set; }
        public string DescricaoCartao { get; set; } = string.Empty;
        public DateTime Competencia { get; set; }
        public DateTime DataFechamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public int? IdConta { get; set; }
        public string? DescricaoConta { get; set; }
        public decimal ValorPago { get; set; }
        public decimal SaldoAberto { get; set; }
        public int UsuarioId { get; set; }
        public decimal ValorTotal { get; set; }
        public string Status { get; set; } = "Aberta";
        public decimal Limite { get; set; }
        public decimal LimiteUsado { get; set; }
        public decimal LimiteDisponivel { get; set; }
        public int? IdContaPagamento { get; set; }
        public IEnumerable<FaturaCartaoItemModel> Itens { get; set; } = [];
        public IEnumerable<FaturaCartaoPagamentoModel> Pagamentos { get; set; } = [];
    }

    public class FaturaCartaoItemModel
    {
        public int IdParcela { get; set; }
        public int IdCompra { get; set; }
        public DateTime DataCompra { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string? DescricaoCategoria { get; set; }
        public string? CorCategoria { get; set; }
        public string? IconeCategoria { get; set; }
        public int NumeroParcela { get; set; }
        public int TotalParcelas { get; set; }
        public decimal Valor { get; set; }
        public decimal ValorTotalCompra { get; set; }
        public int QuantidadeParcelas { get; set; }
        public int? IdCobrancaRecorrente { get; set; }
    }

    public class FaturaCartaoPagamentoModel
    {
        public int Id { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public int IdConta { get; set; }
        public string DescricaoConta { get; set; } = string.Empty;
    }

    public class FaturaPagamentoRequest
    {
        public DateTime DataPagamento { get; set; }
        public int IdConta { get; set; }
        public decimal Valor { get; set; }
        public int UsuarioId { get; set; }
    }

    public class FaturaCartaoResumoModel
    {
        public int Id { get; set; }
        public int IdCartao { get; set; }
        public string DescricaoCartao { get; set; } = string.Empty;
        public DateTime Competencia { get; set; }
        public DateTime DataFechamento { get; set; }
        public DateTime DataVencimento { get; set; }
        public DateTime? DataPagamento { get; set; }
        public decimal ValorTotal { get; set; }
        public decimal ValorPago { get; set; }
        public decimal SaldoAberto { get; set; }
        public string Status { get; set; } = "Aberta";
    }

    public class FaturaCartaoDashboardModel
    {
        public decimal TotalFaturas { get; set; }
        public IEnumerable<FaturaCartaoResumoModel> Faturas { get; set; } = [];
        public IEnumerable<FaturaCartaoResumoModel> FaturasAbertas { get; set; } = [];
    }
}
