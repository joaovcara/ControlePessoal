using System.ComponentModel.DataAnnotations;

namespace Core.V1.Cadastros.Usuario.Models
{
    public class PerfilUpdateRequest
    {
        [Required]
        public string Nome { get; set; } = string.Empty;

        [Required]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress(ErrorMessage = "O e-mail fornecido não é válido.")]
        public string Email { get; set; } = string.Empty;
    }
}
