using MeuProjeto.Application.DTOs;
<<<<<<< HEAD
using MeuProjeto.Application.Services;
using MeuProjeto.Domain.Interfaces;

public class LoginService
{
    private readonly IClienteRepository _clienteRepository;
    private readonly TokenService _token;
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