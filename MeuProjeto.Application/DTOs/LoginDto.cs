using System;
using System.Collections.Generic;
using System.Text;

namespace MeuProjeto.Application.DTOs
{
    public class LoginDto
    {
        public string Email { get; set; }= string.Empty; // Inicializado para evitar o erro de nulo
        public string Senha { get; set; }= string.Empty; 
    }
}
