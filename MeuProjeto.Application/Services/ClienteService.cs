using MeuProjeto.Application.DTOs;
<<<<<<< HEAD
using MeuProjeto.Domain.Interfaces;
=======
using MeuProjeto.Domain.Entities;
using MeuProjeto.Domain.Interfaces; // ou o namespace correto onde está o seu IClienteRepository
>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f

public class ClienteService
{
    private readonly IClienteRepository clienteRepository;

    public ClienteService(IClienteRepository _clienteRepository)
    {
<<<<<<< HEAD
        clienteRepository = _clienteRepository;
    }

    public async Task CadastrarUsuario(ClienteDto dto)
    {
        if (string.IsNullOrEmpty(dto.Senha) || dto.Senha.Length < 4)
        {
            throw new ArgumentException("Email e Senha são obrigatórios.");
=======
        private readonly IClienteRepository _clienteRepository;
        public ClienteService(IClienteRepository clienteRepository)
        {
                _clienteRepository = clienteRepository;
>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f
        }

        var usuarioExistente = await clienteRepository.ObterPorEmail(dto.Email);
        if (usuarioExistente != null)
        {
<<<<<<< HEAD
            throw new ArgumentException("Email já cadastrado.");
        }
    }
}
=======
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
            await _clienteRepository.AdicionarAsync(New_Usuario);
        }
    }

>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f
