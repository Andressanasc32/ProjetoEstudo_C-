using MeuProjeto.Application.DTOs;
using MeuProjeto.Domain.Interfaces; // ou o namespace correto onde está o seu IClienteRepository
namespace MeuProjeto.Application.Services;
    public class LoginService
    {
       private readonly IClienteRepository _clienteRepository;
       private readonly TokenService _Token;
    public LoginService(IClienteRepository clienteRepository, TokenService token)
    {
        _clienteRepository = clienteRepository;
        _Token = token;
    }
    public async Task<ClienteDto> AutenticarUsuario(LoginDto dto)
    {
       if(string.IsNullOrEmpty(dto.Email) || string.IsNullOrEmpty(dto.Senha))
        {
            throw new ArgumentException("Email e Senha são obrigatórios.");
        }

       var UsuarioExistente = await _clienteRepository.ObterPorEmail(dto.Email);
       if (UsuarioExistente == null || UsuarioExistente.Senha != dto.Senha)
        {
            throw new ArgumentException("Email ou Senha inválidos.");
        }
        return new ClienteDto
        {
            Nome = UsuarioExistente.Nome,
            Email = UsuarioExistente.Email,
            Senha = UsuarioExistente.Senha
        };
    }

}

