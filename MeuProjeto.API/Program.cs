using MeuProjeto.Infrastructure.Data;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.EntityFrameworkCore;
var builder = WebApplication.CreateBuilder(args);

// Configuração do Swagger tradicional
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuração do CORS (para a página HTML conversar com a API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("PermitirTudo", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Ativa o Swagger UI no navegador
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ATIVAR ARQUIVOS ESTÁTICOS (Para servir o seu index.html da pasta wwwroot)
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors("PermitirTudo");

app.UseAuthorization();

// Mapeia os seus endpoints (ClientesController, etc.)
app.MapControllers();

app.Run();
