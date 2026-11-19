
using Microsoft.EntityFrameworkCore;
using MeuProjeto.Domain.Entities;

namespace MeuProjeto.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuarios> Usuarios { get; set; }
    }

}