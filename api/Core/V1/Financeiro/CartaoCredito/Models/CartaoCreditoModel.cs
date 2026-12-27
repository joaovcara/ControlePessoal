namespace Core.V1.Financeiro.CartaoCredito.Models
{
    public class CartaoCreditoModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int? IdBanco { get; set; }
        public string BancoDescricao { get; set; } = string.Empty;
        public string BancoCor { get; set; } = string.Empty;
        public decimal Limite { get; set; }
        public int DiaFechamento { get; set; }
        public int DiaVencimento { get; set; }
        public int? IdContaPagamento { get; set; }
        public string? DescricaoContaPagamento { get; set; }
        public bool Ativo { get; set; } = true;
        public int UsuarioId { get; set; }
        public decimal LimiteUsado { get; set; }
        public decimal LimiteDisponivel { get; set; }
    }
}
