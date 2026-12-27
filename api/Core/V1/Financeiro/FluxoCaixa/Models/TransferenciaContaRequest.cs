namespace Core.V1.Financeiro.FluxoCaixa.Models
{
    public class TransferenciaContaRequest
    {
        public int IdContaOrigem { get; set; }
        public int IdContaDestino { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
    }
}
