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
        
        [Required(ErrorMessage = "O campo Senha é obrigatório")]
        [MinLength(4, ErrorMessage = "O campo Senha deve ter no mínimo 4 caracteres")]
>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f
        public string Senha { get; set; }= string.Empty; 
    }
}
