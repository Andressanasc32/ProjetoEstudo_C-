using System;
using System.Collections.Generic;
using System.Text;

namespace MeuProjeto.Application.DTOs
{
    public class ClienteDto
    {
        public string Nome { get; set; }= String.Empty; // Inicializado para evitar o erro de nulo
        public string Email { get; set; }= String.Empty; 
        public string Senha { get; set; }= String.Empty;
    }
}
