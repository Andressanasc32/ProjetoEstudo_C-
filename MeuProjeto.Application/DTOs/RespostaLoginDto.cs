using System;
using System.Collections.Generic;
using System.Text;

namespace MeuProjeto.Application.DTOs
{
    internal class RespostaLoginDto
    {
        public string Token { get; set; } = string.Empty;// Inicializado para evitar o erro de nulo
        public string Email { get; set; } = string.Empty; // Inicializado para evitar o erro de nulo
        public int IdUsuario { get; set; } = 0; // Inicializado para evitar o erro de nulo
    }
}
