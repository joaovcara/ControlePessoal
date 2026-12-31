namespace Core.V1.Financeiro.CartaoCredito.Models
{
    public class CobrancaRecorrenteCartaoModel
    {
        public int Id { get; set; }
        public int IdCartao { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string? DescricaoCategoria { get; set; }
        public string? CorCategoria { get; set; }
        public string? IconeCategoria { get; set; }
        public decimal Valor { get; set; }
        public int DiaCobranca { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public bool Ativo { get; set; } = true;
        public DateTime? CompetenciaValor { get; set; }
        public int UsuarioId { get; set; }
    }

    public class CobrancaRecorrenteReajusteRequest
    {
        public decimal Valor { get; set; }
        public DateTime Competencia { get; set; }
        public int UsuarioId { get; set; }
    }

    public class CobrancaRecorrenteDesativarRequest
    {
        public bool RemoverMesVigente { get; set; }
    }

    public class CobrancaRecorrenteLancamentoModel
    {
        public int IdCompra { get; set; }
        public int IdParcela { get; set; }
        public int IdFatura { get; set; }
        public DateTime Competencia { get; set; }
        public DateTime DataCompra { get; set; }
        public decimal Valor { get; set; }
        public DateTime DataFechamentoFatura { get; set; }
    }
}
