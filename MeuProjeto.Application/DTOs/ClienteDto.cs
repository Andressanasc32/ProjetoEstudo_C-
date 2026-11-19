using System;
using System.Collections.Generic;
using System.Text;

namespace MeuProjeto.Application.DTOs
{
    internal class ClienteDto
    {
        public string Nome { get; set; }.string.Empty; // Inicializado para evitar o erro de nulo
        public string Email { get; set; }string.Empty; 
        public string Senha { get; set; }.string.Empty;
    }
}
