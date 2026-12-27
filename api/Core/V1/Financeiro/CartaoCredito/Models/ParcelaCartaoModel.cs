namespace Core.V1.Financeiro.CartaoCredito.Models
{
    public class ParcelaCartaoModel
    {
        public int Id { get; set; }
        public int IdCompra { get; set; }
        public int IdFatura { get; set; }
        public int NumeroParcela { get; set; }
        public int TotalParcelas { get; set; }
        public decimal Valor { get; set; }
        public int UsuarioId { get; set; }
    }
}
