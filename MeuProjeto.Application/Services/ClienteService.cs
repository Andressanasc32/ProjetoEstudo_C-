using MeuProjeto.Application.DTOs;
using MeuProjeto.Domain.Interfaces;

public class ClienteService
{
    private readonly IClienteRepository clienteRepository;

    public ClienteService(IClienteRepository _clienteRepository)
    {
        clienteRepository = _clienteRepository;
    }

    public async Task CadastrarUsuario(ClienteDto dto)
    {
        if (string.IsNullOrEmpty(dto.Senha) || dto.Senha.Length < 4)
        {
            throw new ArgumentException("Email e Senha são obrigatórios.");
        }

        var usuarioExistente = await clienteRepository.ObterPorEmail(dto.Email);
        if (usuarioExistente != null)
        {
            throw new ArgumentException("Email já cadastrado.");
        }
    }
}