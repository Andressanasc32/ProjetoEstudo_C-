using Microsoft.AspNetCore.OpenApi;
var builder = WebApplication.CreateBuilder(args);

// Adiciona suporte aos seus controllers
builder.Services.AddControllers();
builder.Services.AddOpenApi();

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

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ATIVAR ARQUIVOS ESTÁTICOS (Para servir o seu index.html da pasta wwwroot)
app.UseStaticFiles();

app.UseHttpsRedirection();

app.UseCors("PermitirTudo");

app.UseAuthorization();

// Mapeia os seus endpoints (ClientesController, etc.)
app.MapControllers();

app.Run();
