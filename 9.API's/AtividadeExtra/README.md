# Exercício 1 — Gerenciador de Tarefas (API + Console + EF Core)

```
Exercicio1/
├── Api/        -> ASP.NET Core Web API + EF Core + SQL Server
└── Console/    -> app console que consome a API via HTTP (projeto ConsumirApi)
```

> O projeto do console se chama `ConsumirApi` (e não `Console`) de propósito:
> um namespace chamado `Console` conflita com `System.Console` e quebra o `Console.WriteLine`.

## Como rodar

1. Confira a connection string em `Api/appsettings.json` (`Server=` = nome do seu SQL Server).
2. Dentro de `Api/`:
   ```
   dotnet ef migrations add CriacaoInicial
   dotnet ef database update
   ```
   (Visual Studio: `Add-Migration CriacaoInicial` e `Update-Database` no Package Manager Console)
3. Rode a API (perfil **http**, porta 5043). Teste em `http://localhost:5043/swagger`.
4. Com a API rodando, rode o `Console`.

## Roteiro para replicar um exercício parecido

Siga nesta ordem. Cada passo depende do anterior.

| # | O que fazer | Arquivo de exemplo |
|---|-------------|--------------------|
| 1 | Criar as **entidades** (uma classe por tabela). Coloque `Id`, as colunas, a **FK** (`XxxId`) e as propriedades de navegação. | `Api/Dominio/*.cs` |
| 2 | Instalar os pacotes do EF: `SqlServer`, `Design`, `Tools` (mesma versão). | `Api/Api.csproj` |
| 3 | Criar o **DbContext**: um `DbSet<>` por tabela e, no `OnModelCreating`, os tamanhos, os obrigatórios, o relacionamento (`HasOne/WithMany/HasForeignKey`) e o seed (`HasData`). | `Api/Data/AppDbContext.cs` |
| 4 | Colocar a **connection string** no `appsettings.json` e registrar `AddDbContext` no `Program.cs`. | `Api/appsettings.json`, `Api/Program.cs` |
| 5 | Rodar as **migrations** (`migrations add` + `database update`). | — |
| 6 | Criar os **DTOs** de entrada (só o que o cliente pode mandar). | `Api/Dtos/*.cs` |
| 7 | Criar os **controllers**: `[Route("recurso")]` + um método por endpoint (`[HttpGet]`, `[HttpPost]`, `[HttpPut("{id}/acao")]`...). | `Api/Controllers/*.cs` |
| 8 | Testar tudo no **Swagger** antes de partir para o console. | — |
| 9 | No console: criar os **modelos** (iguais ao JSON), um **ApiService** com um método por endpoint e o **menu** no `Program.cs`. | `Console/` |

### Erros clássicos
- **Guardar dados em `List<>` dentro do controller**: o controller é recriado a cada requisição, então o que o POST salva some no GET seguinte. Os dados têm que ir para o banco.
- **Loop no JSON** (Usuario → Tarefas → Usuario...): use `[JsonIgnore]` na navegação ou devolva DTOs.
- **Esquecer o `SaveChangesAsync()`**: `Add` e as alterações só vão para o banco depois dele.
- **Porta errada no console**: `BaseAddress` tem que ser a mesma do `launchSettings.json` da API.

### Códigos HTTP usados
| Código | Quando |
|--------|--------|
| 200 OK | consulta ou atualização bem-sucedida |
| 201 Created | POST criou o registro |
| 400 Bad Request | DTO inválido (campo obrigatório faltando...) |
| 404 Not Found | id não existe |
| 409 Conflict | email já cadastrado |
