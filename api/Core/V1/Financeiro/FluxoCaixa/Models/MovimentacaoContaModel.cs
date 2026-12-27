namespace Core.V1.Financeiro.FluxoCaixa.Models
{
    public class MovimentacaoContaModel
    {
        public int Id { get; set; }
        public int IdConta { get; set; }
        public string? DescricaoConta { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int? IdDocumentoFinanceiro { get; set; }
        public int? IdTransferenciaConta { get; set; }
        public int UsuarioId { get; set; }
        public bool Entrada { get; set; }
    }
}
