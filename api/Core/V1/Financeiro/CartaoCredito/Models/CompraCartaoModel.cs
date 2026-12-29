namespace Core.V1.Financeiro.CartaoCredito.Models
{
    public class CompraCartaoModel
    {
        public int Id { get; set; }
        public int IdCartao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string? DescricaoCategoria { get; set; }
        public DateTime DataCompra { get; set; }
        public decimal ValorTotal { get; set; }
        public int QuantidadeParcelas { get; set; } = 1;
        public int UsuarioId { get; set; }
        public bool Parcelado { get; set; }
        public int? IdCobrancaRecorrente { get; set; }
        public DateTime? Competencia { get; set; }
    }
}
