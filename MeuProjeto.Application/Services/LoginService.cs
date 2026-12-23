using MeuProjeto.Application.DTOs;
<<<<<<< HEAD
using MeuProjeto.Application.Services;
using MeuProjeto.Domain.Interfaces;

public class LoginService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly TokenService _token;

=======
using MeuProjeto.Domain.Interfaces; // ou o namespace correto onde está o seu IClienteRepository
namespace MeuProjeto.Application.Services;
    public class LoginService
    {
       private readonly IClienteRepository _clienteRepository;
       private readonly TokenService _Token;
>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f
    public LoginService(IClienteRepository clienteRepository, TokenService token)
    {
        _clienteRepository = clienteRepository;
        _token = token;
    }

    public async Task<ClienteDto> AutenticarUsuario(LoginDto dto)
    {
        // Implemente a autenticação aqui e retorne o ClienteDto
        throw new NotImplementedException();
    }
}