using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using MeuProjeto.Domain.Entities;


namespace MeuProjeto.Application.Services
{
    public class TokenService
    {
        private readonly string _chaveSecreta;

        public TokenService(IConfiguration configuration)
        {
            // Pega a chave secreta guardada de forma segura no appsettings.json
            _chaveSecreta = configuration["JwtSettings:SecretKey"]!;
        }

        public string GerarToken(Usuarios usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_chaveSecreta);

            // Definimos as informações que vão "viajar" dentro do token
            var claims = new ClaimsIdentity(new[]
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Email, usuario.Email)
            });

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = claims,
                Expires = DateTime.UtcNow.AddHours(2), // O token expira em 2 horas
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token); // Retorna a string gigante do token JWT
        }
    }
}
