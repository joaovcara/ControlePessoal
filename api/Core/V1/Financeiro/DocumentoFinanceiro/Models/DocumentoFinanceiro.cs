using System.ComponentModel.DataAnnotations.Schema;

namespace Core.V1.Financeiro.DocumentoFinanceiro.Models
{
    [Table("DocumentoFinanceiro")]
    public class DocumentoFinanceiroModel
    {
        /// <summary>
        /// Obtém ou define o id
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Obtém ou define a data de cadastro
        /// </summary>
        public DateTime DataDocumento { get; set; }

        /// <summary>
        /// Obtém ou define o número do documento
        /// </summary>
        public string NumeroDocumento { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define a descrição
        /// </summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define o Id da Categoria
        /// </summary>
        public int IdCategoria { get; set; }

        /// <summary>
        /// Obtém ou define a descrição da categoria
        /// </summary>
        public string? DescricaoCategoria { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define a cor da categoria
        /// </summary>
        public string? CorCategoria { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define o icone da categoria
        /// </summary>
        public string? IconeCategoria { get; set; } = string.Empty;

        /// <summary>
        /// Obtém ou define o valor
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Obtém ou define a data de vencimento
        /// </summary>
        public DateTime DataVencimento { get; set; }

        /// <summary>
        /// Obtém ou define a data de pagamento
        /// </summary>
        public DateTime? DataPagamento { get; set; }

        /// <summary>
        /// Obtém ou define o Id do usuário
        /// </summary>
        public int UsuarioId { get; set; }

        /// <summary>
        /// Obtém ou define o Id da despesa fixa de origem
        /// </summary>
        public int? IdDespesaFixa { get; set; }

        /// <summary>
        /// Obtém ou define a competência da projeção
        /// </summary>
        public DateTime? Competencia { get; set; }

        /// <summary>
        /// Obtém ou define se a projeção foi ajustada no mês
        /// </summary>
        public bool AjustadoManualmente { get; set; }

        /// <summary>
        /// Obtém ou define o Id da conta usada na baixa
        /// </summary>
        public int? IdConta { get; set; }

        /// <summary>
        /// Obtém ou define a descrição da conta usada na baixa
        /// </summary>
        public string? DescricaoConta { get; set; }

        /// <summary>
        /// Obtém ou define o identificador do lançamento parcelado
        /// </summary>
        public Guid? IdParcelamento { get; set; }

        /// <summary>
        /// Obtém ou define o número da parcela
        /// </summary>
        public int? NumeroParcela { get; set; }

        /// <summary>
        /// Obtém ou define o total de parcelas do lançamento
        /// </summary>
        public int? TotalParcelas { get; set; }

        /// <summary>
        /// Obtém ou define a quantidade de parcelas informada no cadastro
        /// </summary>
        public int? QuantidadeParcelas { get; set; }
    }
}
