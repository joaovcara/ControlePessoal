using System.ComponentModel.DataAnnotations;

namespace Core.V1.Cadastros.Usuario.Models
{
    public class ChangePasswordRequest
    {
        [Required]
        public string SenhaAtual { get; set; } = string.Empty;

        [Required]
        public string NovaSenha { get; set; } = string.Empty;

        [Required]
        public string ConfirmacaoSenha { get; set; } = string.Empty;
    }
}
