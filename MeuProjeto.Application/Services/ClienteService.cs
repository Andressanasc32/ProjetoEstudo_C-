using MeuProjeto.Application.DTOs;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Domain.Interfaces;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task CadastrarUsuario(ClienteDto dto)
    {
        if (string.IsNullOrEmpty(dto.Senha) || dto.Senha.Length < 4)
        {
            throw new ArgumentException("Email e Senha são obrigatórios.");
        }

        var usuarioExistente = await _clienteRepository.ObterPorEmail(dto.Email);
        if (usuarioExistente != null)
        
            throw new ArgumentException("Email já cadastrado.");
        }
        var New_Usuario = new Usuarios(dto.Nome, dto.Email, dto.Senha);
        await _clienteRepository.AdicionarAsync(New_Usuario);
    }
}
