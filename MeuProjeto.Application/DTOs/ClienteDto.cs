using System.ComponentModel.DataAnnotations;

namespace MeuProjeto.Application.DTOs
{
    public class ClienteDto
    {
        [Required(ErrorMessage = "O campo Nome é obrigatório")]
        public string Nome { get; set; } = string.Empty; // Inicializado para evitar o erro de nulo

        [Required(ErrorMessage = "O campo Email é obrigatório")]
        [EmailAddress(ErrorMessage = "O campo Email deve ser um endereço de email válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Senha é obrigatório")]
        [MinLength(4, ErrorMessage = "A senha precisa ter pelo menos 4 caracteres")] // mesma regra do ClienteService
        public string Senha { get; set; } = string.Empty;
    }
}
