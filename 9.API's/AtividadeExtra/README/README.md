# Modelo de Projeto C# --- API + SQL Server + Console

Guia para criar uma solução com .NET 10, ASP.NET Core Web API com
Controllers, Entity Framework Core, SQL Server, Swagger e Console
Application.

**Premissa:** o computador já está preparado. Este guia contém somente
os comandos e arquivos necessários para criar o projeto. Não instala
ferramentas globalmente.

## 1. Criar a pasta e a solução


CRIAR NOVA PASTA : NOME_DA_PASTA
```

## 2. Criar a API

Na pasta `NOME_DA_PASTA`:

``` powershell
dotnet new webapi --use-controllers -f net10.0 -o API
```

Entrar na pasta da API:

``` powershell
cd API
```

Instalar os pacotes NuGet usados pela API:

dotnet add package Microsoft.EntityFrameworkCore --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Relational --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.0
dotnet add package Microsoft.EntityFrameworkCore.Tools --version 10.0.0
dotnet add package Swashbuckle.AspNetCore --version 11.0.1
dotnet add package System.Security.Cryptography.Pkcs --version 10.0.13


API/
│
├── bin/
│
├── Context/
│   ├── DataAccess/
│   │   └── NomeConfiguration.cs
│   │
│   └── Context.cs
│
├── Controllers/
│   └── NomeController.cs
│
├── Dominio/
│   ├── Nome1.cs
│   └── Nome2.cs
│
├── Migrations/
│
├── obj/
│
├── Properties/
│
├── NomeDaApi.csproj
├── appsettings.json
└── Program.csAPI.csproj
```

### Configurar o Swagger

No `Program.cs` da API, registrar os serviços:
var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<Api.Data.Context>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();


## 3. Criar o Console

Voltar para a pasta da solução:

``` powershell
cd ..
```

Criar o projeto:

``` powershell
dotnet new console -f net10.0 -o NomeDoConsoleApp
```

Entrar na pasta:

``` powershell
cd NomeDoConsoleApp
```

Criar as pastas:

``` powershell
mkdir Models
mkdir Services
```

Estrutura do NomeDoConsoleApp:

``` text
NomeDoConsoleApp/
├── Models/
│   ├── nome1.cs
│   └── nome2.cs...
├── Services/
│   └── ApiService.cs
├── Program.cs
└── NomeDoConsoleApp.csproj
```

O NomeDoConsoleApp não precisa de pacotes NuGet adicionais para consumir a API
usando `HttpClient` e `System.Net.Http.Json`, disponíveis no .NET.

## 4. Adicionar os projetos à solução

Voltar à pasta raiz:

``` powershell
cd ..
```

## 5. Instalar o Entity Framework CLI localmente

Instalar a ferramenta local:

``` powershell
dotnet tool install dotnet-ef --version 10.0.0
```

## 6. Configurar o banco de dados



{
  "ConnectionStrings": {
    "ConexaoPadrao": "Server=localhost;Database=SistemaTarefasDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}

Ajuste `Server` conforme o nome da instância SQL Server instalada no
computador.

## 7. Criar e aplicar a migração

Execute os comandos na raiz da solução (`SistemaTarefas`).

Criar a migração inicial:

``` powershell
dotnet ef migrations add InitialCreate 
```

Aplicar a migração ao banco:

``` powershell
dotnet ef database update
```

## 8. Estrutura final

``` text
SistemaTarefas/
├── .config/
│   └── dotnet-tools.json
├── API/
│   ├── Controllers/
│   ├── Models/
│   ├── Data/
│   ├── Services/
│   ├── Migrations/
│   ├── Program.cs
│   ├── appsettings.json
│   └── API.csproj
├── Console/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   └── Console.csproj
└── SistemaTarefas.slnx
```



## 9. Executar os projetos

entrar na pasta API :  dotnet run
entrar na pasta do Console: dotnet run





## 11. Fluxo resumido para novos projetos

1.  Criar a pasta e a solução.
2.  Criar a API com `webapi --use-controllers`.
3.  Instalar os pacotes NuGet da API.
4.  Criar as pastas `Controllers`, `Models`, `Data` e `Services`.
5.  Configurar Swagger.
6.  Criar o Console.
7.  Criar as pastas `Models` e `Services` do Console.
8.  Adicionar API e Console à solução.
9.  Criar o manifesto local e instalar `dotnet-ef` localmente.
10. Criar o banco e configurar a conexão.
11. Criar o `AppDbContext` e as entidades.
12. Criar e aplicar as migrações.
13. Implementar e testar os endpoints no Swagger.
14. Criar os Models e o `ApiService` no Console.
15. Implementar o menu e testar o consumo da API.

------------------------------------------------------------------------


