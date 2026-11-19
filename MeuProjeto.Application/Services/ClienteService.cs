using MeuProjeto.Application.DTOs;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Application.Services;
    public class ClienteService
    {
        private readonly IClienteRepository _clienteRepository;
        public ClienteRepository(IClienteRepository _clienteRepository)
        {
                IClienteRepository = _clienteRepository;
        }

        public async Task CadastrarUsuario(ClienteDto dto)
        {
            if(string.IsNullOrEmpty(dto.Senha) || (dto.Senha.Length < 4))
           {
            throw new ArgumentException("Email e Senha são obrigatórios.");
           }

            var UsuarioExistente =await _clienteRepository.ObterPorEmail(dto.Email);
            if(UsuarioExistente != null)
            {
                throw new ArgumentException("Email já cadastrado.");
            }

            var New_Usuario = new Usuarios(dto.Nome,dto.Email,dto.Senha);
            _clienteRepository.AdicionarUsuarioAsync(New_Usuario);
    }
    }

