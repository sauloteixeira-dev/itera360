// ============================================================================
//  Program.cs = PONTO DE ENTRADA da API. É o primeiro código que roda.
//  Ele tem 2 fases:
//    1) builder  -> REGISTRAR serviços (o que a aplicação vai usar)
//    2) app      -> CONFIGURAR o pipeline (como cada requisição é tratada) e RODAR
// ============================================================================

using Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------------------------------------------------------
// FASE 1: REGISTRO DE SERVIÇOS (injeção de dependência)
// ---------------------------------------------------------------------------

// Registra o AppDbContext usando SQL Server.
// GetConnectionString("DefaultConnection") busca o texto que está no appsettings.json,
// dentro de "ConnectionStrings" -> "DefaultConnection".
// Depois disso, qualquer controller que pedir AppDbContext no construtor recebe um pronto.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();           // habilita os Controllers
builder.Services.AddEndpointsApiExplorer();  // necessário para o Swagger listar os endpoints
builder.Services.AddSwaggerGen();            // gera a página de testes /swagger

var app = builder.Build();

// ---------------------------------------------------------------------------
// Aplica as migrations pendentes ao iniciar a API.
// Se você já rodou "dotnet ef database update", isso não faz nada.
// Se esqueceu, ele cria o banco e as tabelas sozinho.
// (CreateScope é necessário porque o DbContext vive "por requisição"
//  e aqui ainda não estamos dentro de uma requisição.)
// ---------------------------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

// ---------------------------------------------------------------------------
// FASE 2: PIPELINE (middlewares) -> por onde passa cada requisição
// ---------------------------------------------------------------------------

// Swagger só em ambiente de desenvolvimento (definido no launchSettings.json).
// Acesse: http://localhost:5043/swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers(); // liga as rotas definidas nos [Route]/[HttpGet]... dos controllers

app.Run(); // inicia o servidor e fica escutando requisições
