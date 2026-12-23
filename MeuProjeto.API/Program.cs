<<<<<<< HEAD
using Microsoft.AspNetCore.OpenApi;
=======
using MeuProjeto.Domain.Interfaces;
using MeuProjeto.Infrastructure.Data;
using MeuProjeto.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
>>>>>>> 5e72bbf70c813bda8ab77ede0ac4c4a2d8e2609f
var builder = WebApplication.CreateBuilder(args);

// Configuração do Swagger tradicional
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthorization();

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

builder.Services.AddScoped<IClienteRepository, ClienteRepository>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Ativa o Swagger UI no navegador
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Servir wwwroot/Index.html ao acessar a raiz e os demais arquivos estáticos.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseCors("PermitirTudo");

app.UseAuthorization();

// Mapeia os seus endpoints (ClientesController, etc.)
app.MapControllers();

app.Run();
