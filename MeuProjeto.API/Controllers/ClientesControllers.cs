using Microsoft.AspNetCore.Mvc;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Domain.Interfaces;

namespace MeuProjeto.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ClientesControllers : ControllerBase
{
    private readonly IClienteRepository _clienteRepository;

    public ClientesControllers(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CadastrarUsuario([FromBody] Usuarios usuarios)
    {
        if (usuarios == null)
        {
            return BadRequest("Usuário inválido.");
        }
        if(string.IsNullOrWhiteSpace(usuarios.Email) || string.IsNullOrWhiteSpace(usuarios.Senha))
        {
            return BadRequest("E-mail e senha são obrigatórios.");
        }
        await _clienteRepository.AdicionarAsync(usuarios);
        return Ok("Usuário cadastrado com sucesso.");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<IEnumerable<Usuarios>>> ListarUsuarios(int id)
    {
        var usuario = await _clienteRepository.ObterPorIdAsync(id);
        if (usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }
        return Ok(usuario);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] Usuarios usuarios)
    {  
        var usuarioExistente = await _clienteRepository.ObterPorEmailAsync(usuarios.Email);
        if (usuarioExistente == null)
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }

        if (usuarioExistente.Senha != usuarios.Senha)
        {
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });
        }
        return Ok(new { mensagem = "Login realizado com sucesso!", nome = usuarioExistente.Nome });
    }
}
