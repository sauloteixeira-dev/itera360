# Gerenciamento de Cartório

O objetivo deste desafio é desenvolver uma API em .NET Core para gerenciar o atendimento de um cartório, permitindo o registro de solicitantes e o controle da fila de atendimento com priorização por tipo de documento e idade. O exercício reforça o uso de práticas de desenvolvimento de APIs com .NET Core e EF Core, além do consumo da API por uma aplicação console simples.

## Parte 1: Desenvolvimento da Web API

### 1. Criação do Projeto Web API

**Objetivo:** Criar um projeto Web API em .NET Core para gerenciar os atendimentos do cartório.

**Dicas:**

- Utilize o comando `dotnet new webapi -n GerenciamentoCartorio` para criar o projeto.

### 2. Estruturação do Projeto

**Domínio:**

Defina a classe de domínio `Atendimento` com as seguintes propriedades:

- `Id` (int): Identificador único do atendimento.
- `NomeSolicitante` (string): Nome completo da pessoa que solicita o serviço.
- `DataNascimento` (DateTime): Data de nascimento do solicitante, utilizada para o cálculo de prioridade por idade.
- `TipoDocumento` (enum): Tipo de documento solicitado. Sugestão de valores: `CertidaoNascimento`, `CertidaoCasamento`, `CertidaoObito`, `RG`, `CPF`, `Procuracao`, `EscrituraPublica`, `ReconhecimentoDeFirma`.
- `Ativo` (bool): Indica se o atendimento está em aberto (aguardando ou em andamento) ou já foi finalizado.

**DataAccess:**

Configure o Entity Framework Core para acesso ao banco de dados e mapeamento da entidade `Atendimento`.

**Pacotes e suas versões:**

- Dapper - 2.1.35
- Microsoft.Data.SqlClient - 5.2.2
- Microsoft.EntityFrameworkCore - 6.0.0
- Microsoft.EntityFrameworkCore.Design - 6.0.0
- Microsoft.EntityFrameworkCore.Relational - 6.0.0
- Microsoft.EntityFrameworkCore.SqlServer - 6.0.0
- Microsoft.EntityFrameworkCore.Tools - 6.0.0
- Newtonsoft.Json - 13.0.3
- Swashbuckle.AspNetCore - 6.5.0

**Dicas:**

- Implemente o `DbContext` com um `DbSet<Atendimento>`.
- Faça o mapeamento da entidade.
- Crie um repositório para a entidade `Atendimento` com métodos para acesso aos dados.

**Exemplo de Context:**

```csharp
using Microsoft.EntityFrameworkCore;

namespace DataAccess
{
    /// <summary>
    /// Classe de contexto genérico para acessar o banco de dados.
    /// </summary>
    public class GenericContext : DbContext
    {
        // Substitua GenericEntity pelos DbSets específicos da aplicação
        public DbSet<GenericEntity1> Entities1 { get; set; }
        public DbSet<GenericEntity2> Entities2 { get; set; }

        /// <summary>
        /// Configura a string de conexão diretamente no contexto.
        /// </summary>
        /// <param name="optionsBuilder">Construtor de opções do contexto.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Defina a string de conexão diretamente aqui
                var connectionString = "Server=SEU_SERVIDOR;Database=SUA_BASE;User Id=SEU_USUARIO;Password=SUA_SENHA;";
                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        /// <summary>
        /// Configurações adicionais do modelo.
        /// </summary>
        /// <param name="modelBuilder">Construtor de modelos.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aplicar configurações específicas das entidades
            modelBuilder.ApplyConfiguration(new GenericEntity1Configuration());
            modelBuilder.ApplyConfiguration(new GenericEntity2Configuration());
        }
    }
}
```

**Exemplo de Configuration:**

```csharp
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio;

namespace DataAccess;

/// <summary>
/// Configuração para a entidade <typeparamref name="TEntity"/> na base de dados.
/// </summary>
public class EntityConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> 
{
    public void Configure(EntityTypeBuilder<TEntity> builder)
    {
        // Nome da Tabela
        builder.ToTable("NomeDaTabela");

        // Configuração de Propriedades - Exemplo genérico
        builder.HasKey(entity => entity.Id); // Substitua "Id" pelo identificador real da entidade.

        builder.Property(entity => entity.NomePropriedade1)
               .HasColumnName("NomePropriedade1")
               .IsRequired(); // Adicione validações conforme necessário.

        builder.Property(entity => entity.NomePropriedade2)
               .HasColumnName("NomePropriedade2")
               .HasMaxLength(100); // Ajuste o tamanho máximo conforme necessário.

        builder.Property(entity => entity.NomePropriedade3)
               .HasColumnName("NomePropriedade3")
               .HasPrecision(18, 2); // Use para propriedades decimais.

        builder.Property(entity => entity.NomePropriedade4)
               .HasColumnName("NomePropriedade4")
               .IsRequired(false); // Configuração opcional.

        // Relacionamentos (Exemplo)
        builder.HasOne(entity => entity.Relacionamento)
               .WithMany()
               .HasForeignKey("ChaveEstrangeira")
               .OnDelete(DeleteBehavior.Restrict); // Ajuste o comportamento do delete.
    }
}
```

**Exemplo de Repositório:**

```csharp
using System.Collections.Generic;
using System.Linq;

namespace DataAccess
{
    /// <summary>
    /// Classe genérica de repositório para gerenciar entidades.
    /// </summary>
    /// <typeparam name="TEntity">Tipo da entidade gerenciada pelo repositório.</typeparam>
    public class GenericRepository<TEntity> : IGenericRepository<TEntity>
    {
        private readonly GenericContext _context;

        public GenericRepository(GenericContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtém uma entidade pelo ID.
        /// </summary>
        /// <param name="id">ID da entidade.</param>
        /// <returns>A entidade encontrada ou nulo.</returns>
        public TEntity ObterPorId(int id)
        {
            return _context.DbSet.Find(id);
        }

        /// <summary>
        /// Obtém todas as entidades.
        /// </summary>
        /// <returns>Lista de todas as entidades.</returns>
        public IEnumerable<TEntity> ObterTodas()
        {
            return _context.DbSet.ToList();
        }

        /// <summary>
        /// Adiciona uma nova entidade ao repositório.
        /// </summary>
        /// <param name="entity">Entidade a ser adicionada.</param>
        public void Adicionar(TEntity entity)
        {
            _context.DbSet.Add(entity);
            _context.SaveChanges();
        }

        /// <summary>
        /// Atualiza os dados de uma entidade existente.
        /// </summary>
        /// <param name="entity">Entidade com os dados atualizados.</param>
        public void Atualizar(TEntity entity)
        {
            _context.DbSet.Update(entity);
            _context.SaveChanges();
        }

        /// <summary>
        /// Remove uma entidade pelo ID.
        /// </summary>
        /// <param name="id">ID da entidade a ser removida.</param>
        public void Deletar(int id)
        {
            var entity = ObterPorId(id);
            if (entity != null)
            {
                _context.DbSet.Remove(entity);
                _context.SaveChanges();
            }
        }
    }
}
```

### 3. Implementação dos Endpoints e Regras de Negócio

**Endpoints CRUD:** Implemente os seguintes endpoints para operações de CRUD da entidade `Atendimento`:

- `GET /api/atendimentos`: Listar todos os atendimentos.
- `GET /api/atendimentos/{id}`: Obter detalhes de um atendimento específico.
- `POST /api/atendimentos`: Adicionar um novo atendimento.
- `PUT /api/atendimentos/{id}`: Atualizar os dados de um atendimento.
- `DELETE /api/atendimentos/{id}`: Remover o registro de um atendimento.

**Endpoints Específicos:**

- `POST /api/atendimentos/{id}/iniciar`: Registrar que o atendimento está em andamento.
- `POST /api/atendimentos/{id}/finalizar`: Registrar a conclusão do atendimento (`Ativo = false`).
- `GET /api/atendimentos/fila`: Listar os atendimentos pendentes (`Ativo = true`) já ordenados pela regra de prioridade.

**Regra de Priorização:**

Implemente a lógica de priorização da fila de atendimento considerando os seguintes critérios:

- **Idade:** solicitantes com 60 anos ou mais (idade calculada a partir de `DataNascimento`) têm prioridade no atendimento.
- **Tipo de documento:** solicitações do tipo `CertidaoObito` são consideradas urgentes e têm prioridade sobre os demais tipos de documento, independentemente da idade.
- **Ordem dentro do grupo:** dentro de cada grupo (prioritário e não prioritário), os atendimentos devem ser ordenados por ordem de chegada (`Id` ou data/hora de cadastro).

Sugestão: implemente um método auxiliar, como `bool EhPrioritario()`, que calcule a prioridade combinando idade e tipo de documento, e utilize esse método para ordenar a fila no endpoint `GET /api/atendimentos/fila`.

**Exemplo:**

```csharp
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace ApiTemplate.Controllers;

/// <summary>
/// Controlador genérico para gerenciar entidades.
/// </summary>
[Route("Api/[controller]")]
[ApiController]
public class GenericController<TEntity> : Controller
{
    public GenericController()
    {

    }

    /// <summary>
    /// Adiciona uma nova entidade.
    /// </summary>
    /// <param name="entity">Entidade a ser adicionada.</param>
    /// <returns>ID da nova entidade.</returns>
    [HttpPost]
    public IActionResult AdicionarEntidade([FromBody] TEntity entity)
    {
        // Implemente lógica para atribuir ID único
        // Exemplo: entity.Id = _entities.Count + 1;
        _entities.Add(entity);
        return Ok(new { Message = "Entidade adicionada com sucesso.", entity });
    }

    /// <summary>
    /// Atualiza uma entidade existente.
    /// </summary>
    /// <param name="id">ID da entidade a ser atualizada.</param>
    /// <param name="entityAtualizada">Dados atualizados da entidade.</param>
    /// <returns>Confirmação da atualização.</returns>
    [HttpPut("{id}")]
    public IActionResult AtualizarEntidade([FromRoute] int id, [FromBody] TEntity entityAtualizada)
    {
        var entityExistente = _entities.FirstOrDefault(e => e.Equals(id));
        if (entityExistente == null)
        {
            return NotFound(new { Message = "Entidade não encontrada." });
        }
        // Atualize as propriedades relevantes
        // Exemplo: entityExistente.Nome = entityAtualizada.Nome;
        return Ok(new { Message = "Entidade atualizada com sucesso.", entityExistente });
    }

    /// <summary>
    /// Exclui uma entidade existente.
    /// </summary>
    /// <param name="id">ID da entidade a ser excluída.</param>
    /// <returns>Confirmação da exclusão.</returns>
    [HttpDelete("{id}")]
    public IActionResult DeletarEntidade([FromRoute] int id)
    {
        var entity = _entities.FirstOrDefault(e => e.Equals(id));
        if (entity == null)
        {
            return NotFound();
        }
        _entities.Remove(entity);
        return NoContent();
    }

    /// <summary>
    /// Consulta uma entidade específica.
    /// </summary>
    /// <param name="id">ID da entidade.</param>
    /// <returns>Dados da entidade.</returns>
    [HttpGet("{id}")]
    public IActionResult ConsultarEntidade([FromRoute] int id)
    {
        var entity = _entities.FirstOrDefault(e => e.Equals(id));
        if (entity == null)
        {
            return NotFound();
        }
        return Ok(entity);
    }

    /// <summary>
    /// Lista todas as entidades.
    /// </summary>
    /// <returns>Lista de entidades.</returns>
    [HttpGet]
    public IActionResult ListarEntidades()
    {
        return Ok(_entities);
    }
}
```

### 4. Testando a API

**Objetivo:** Utilizar a ferramenta Swagger para validar os endpoints e garantir que as operações estão funcionando corretamente, incluindo a verificação de que a fila de atendimento (`GET /api/atendimentos/fila`) respeita a regra de priorização.

## Parte 2: Desenvolvimento da Aplicação Console

### 1. Criação do Projeto da Aplicação Console

**Objetivo:** Criar uma aplicação console que consuma os endpoints da API.

**Dicas:**

- Utilize o comando `dotnet new console -n GerenciamentoCartorioConsole` para criar o projeto.
- Utilize a classe `HttpClient` para realizar as requisições à API.

### 2. Estruturação do Projeto Console

**Serviços:**

Implemente uma classe `AtendimentoService` com métodos para interagir com os endpoints da API, como listar atendimentos, adicionar, iniciar atendimento, finalizar atendimento, consultar a fila por prioridade, etc.

**Interface do Usuário (Console):**

Crie menus simples no console para o usuário realizar as operações desejadas, como:

- Listar Atendimentos
- Adicionar Atendimento
- Iniciar Atendimento
- Finalizar Atendimento
- Ver Fila por Prioridade
- Sair

## Parte 3: Testes e Validações

**Objetivo:** Garantir que a API e a aplicação console estão funcionando corretamente.

**Dicas:**

- Valide os endpoints diretamente no Swagger antes de integrá-los à aplicação console.
- Teste o fluxo completo de interação no console, desde o cadastro de um atendimento até sua finalização.
- Teste cenários distintos de priorização: solicitante idoso com documento comum, solicitante jovem com `CertidaoObito`, e solicitante jovem com documento comum, verificando se a ordem da fila está correta em cada caso.
