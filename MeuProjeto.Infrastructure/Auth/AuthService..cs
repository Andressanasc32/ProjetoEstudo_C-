using BCrypt.Net;


namespace MeuProjeto.Infrastructure.Auth
{
    public class AuthService
    {
        public string HashPassword(string password)
        {
            // O método HashPassword gera a string criptografada com segurança
            var senhaCriptografada = BCrypt.Net.BCrypt.HashPassword(password);
            return senhaCriptografada;
        }
        public bool VerifyPassword(string senhaform, string senhaCriptografadabanco)
        {
            return BCrypt.Net.BCrypt.Verify(senhaform, senhaCriptografadabanco);
        }
    
    }
}
