namespace Core.V1.Financeiro.FluxoCaixa.Models
{
    public class AjusteContaRequest
    {
        public int IdConta { get; set; }
        public DateTime Data { get; set; }
        public decimal Valor { get; set; }
        public string Tipo { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
    }
}
