using System.ComponentModel.DataAnnotations.Schema;

namespace Core.V1.Cadastros.DespesaFixa.Models
{
    [Table("DespesaFixa")]
    public class DespesaFixaModel
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string? DescricaoCategoria { get; set; } = string.Empty;
        public string? CorCategoria { get; set; } = string.Empty;
        public string? IconeCategoria { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public int DiaVencimento { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime? DataFim { get; set; }
        public bool Ativo { get; set; } = true;
        public int UsuarioId { get; set; }
    }
}
