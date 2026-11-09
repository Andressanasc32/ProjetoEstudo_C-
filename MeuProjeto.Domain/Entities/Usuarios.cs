using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MeuProjeto.Domain.Entities;

    public class Usuarios
    {
       public int IdUsuario { get; private set; }

    [Required(ErrorMessage = "O campo Nome é obrigatório")]
    [MinLength(3, ErrorMessage = "O campo Nome deve ter no mínimo 3 caracteres")]
    public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Email é obrigatório")]
        [EmailAddress(ErrorMessage = "O campo Email deve ser um endereço de email válido")]
       public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O campo Senha é obrigatório")]
        [MinLength(4, ErrorMessage = "O campo Senha deve ter no mínimo 4 caracteres")]

        public string Senha { get; set; } = string.Empty;

    // Construtor para garantir que todo cliente nasça com Nome e Email válidos
    public Usuarios(string nome, string email, string senha)
        {
            Nome = nome;
            Email = email;
            Senha = senha;
        }

    }

