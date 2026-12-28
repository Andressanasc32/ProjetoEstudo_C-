using System.ComponentModel.DataAnnotations;

namespace MeuProjeto.Application.DTOs
{
    public class LoginDto
    {
<<<<<<< HEAD
        public string Email { get; set; }= string.Empty; // Inicializado para evitar o erro de nulo
=======

        [Required(ErrorMessage = "O campo Email é obrigatório")]
        [EmailAddress(ErrorMessage = "O campo Email deve ser um endereço de email válido")]
        public string Email { get; set; }= string.Empty; // Inicializado para evitar o erro de nulo
  
    }
}
