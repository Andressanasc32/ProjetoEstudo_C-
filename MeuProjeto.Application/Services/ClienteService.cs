using MeuProjeto.Application.DTOs;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Domain.Interfaces;

namespace MeuProjeto.Application.Services;

public class ClienteService
{
    private readonly IClienteRepository _clienteRepository;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public async Task CadastrarUsuario(ClienteDto dto)
    {
        if (dto == null)
        {
            throw new ArgumentException("Dados do usuário são obrigatórios.");
        }

        if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrEmpty(dto.Senha) || dto.Senha.Length < 4)
        {
            throw new ArgumentException("Email e Senha (mínimo 4 caracteres) são obrigatórios.");
        }

        var usuarioExistente = await _clienteRepository.ObterPorEmailAsync(dto.Email);
        if (usuarioExistente != null)
        {
            throw new ArgumentException("Email já cadastrado.");
        }

        var novoUsuario = new Usuarios(dto.Nome, dto.Email, dto.Senha);
        await _clienteRepository.AdicionarAsync(novoUsuario);
    }
}