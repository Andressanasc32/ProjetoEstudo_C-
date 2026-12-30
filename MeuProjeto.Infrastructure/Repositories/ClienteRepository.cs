using MeuProjeto.Domain.Interfaces;
using MeuProjeto.Domain.Entities;
using MeuProjeto.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
namespace MeuProjeto.Infrastructure.Repositories;

public class ClienteRepository : IClienteRepository
    {
          private readonly AppDbContext _context;
          
          public ClienteRepository(AppDbContext context)
          {
            _context = context;
           }

         public async Task AdicionarAsync(Usuarios usuarios)
         {
           await _context.Usuarios.AddAsync(usuarios);
           await _context.SaveChangesAsync();
         }
        public async Task<Usuarios> ObterPorIdAsync(int id)
        {
          return await _context.Usuarios.FindAsync(id);

        }

        public async Task<Usuarios> ObterPorEmailAsync(string email)
        {
          return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }
    }

