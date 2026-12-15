// ============================================================================
//  DbContext = a "ponte" entre o C# e o banco de dados.
//  - Cada DbSet<> representa uma tabela.
//  - OnModelCreating configura detalhes das tabelas (tamanho, obrigatório, FK...).
//  - É a partir DESTA classe que o "dotnet ef migrations add" gera o SQL.
// ============================================================================

using Api.Dominio;                       // para enxergar Usuario e Tarefa
using Microsoft.EntityFrameworkCore;     // DbContext, DbSet, ModelBuilder...

namespace Api.Data
{
    // Herdar de DbContext é o que transforma esta classe em um contexto do EF Core.
    public class AppDbContext : DbContext
    {
        // Construtor recebe as opções (qual banco, qual connection string).
        // Quem preenche isso é o Program.cs, no AddDbContext (injeção de dependência).
        // ": base(options)" repassa as opções para a classe pai (DbContext).
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Cada DbSet = uma tabela que podemos consultar com LINQ.
        // Ex.: _context.Usuarios.ToList()  ->  SELECT * FROM Usuarios
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Tarefa> Tarefas { get; set; }

        // Método chamado pelo EF ao montar o modelo do banco.
        // Aqui usamos a "Fluent API" (configuração por código, encadeando métodos).
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ---------------------------------------------------------------
            // Tabela Usuarios
            // ---------------------------------------------------------------
            modelBuilder.Entity<Usuario>(e =>
            {
                e.ToTable("Usuarios");                                   // nome da tabela
                e.HasKey(u => u.Id);                                     // chave primária
                e.Property(u => u.Nome).IsRequired().HasMaxLength(100);  // nvarchar(100) NOT NULL
                e.Property(u => u.Email).IsRequired().HasMaxLength(150); // nvarchar(150) NOT NULL
                e.HasIndex(u => u.Email).IsUnique();                     // índice único: email não repete
            });

            // ---------------------------------------------------------------
            // Tabela Tarefas
            // ---------------------------------------------------------------
            modelBuilder.Entity<Tarefa>(e =>
            {
                e.ToTable("Tarefas");
                e.HasKey(t => t.Id);
                e.Property(t => t.Titulo).IsRequired().HasMaxLength(150);
                e.Property(t => t.Descricao).HasMaxLength(500);          // sem IsRequired -> aceita NULL

                // Valor padrão no BANCO: se alguém inserir pelo SQL sem informar a data,
                // o próprio SQL Server preenche com a data/hora atual.
                e.Property(t => t.CriadaEm).HasDefaultValueSql("GETDATE()");

                // ---------- RELACIONAMENTO 1:N ----------
                // Lê-se: "Tarefa TEM UM Usuario, que TEM MUITAS Tarefas,
                //         ligados pela chave estrangeira UsuarioId".
                e.HasOne(t => t.Usuario)          // lado 1  (cada tarefa tem um usuário)
                 .WithMany(u => u.Tarefas)        // lado N  (um usuário tem várias tarefas)
                 .HasForeignKey(t => t.UsuarioId) // coluna que faz a ligação
                 .OnDelete(DeleteBehavior.Cascade); // apagou o usuário -> apaga as tarefas dele
            });

            // ---------------------------------------------------------------
            // SEED (dados iniciais)
            // HasData faz a migration já INSERIR esses registros no banco.
            // Regras do HasData:
            //   - É obrigatório informar o Id manualmente.
            //   - Valores precisam ser FIXOS (por isso new DateTime(...) e não DateTime.Now,
            //     senão cada migration acharia que o dado mudou).
            // ---------------------------------------------------------------
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario { Id = 1, Nome = "Saulo", Email = "saulo@email.com" },
                new Usuario { Id = 2, Nome = "João", Email = "joao@email.com" },
                new Usuario { Id = 3, Nome = "Pedro", Email = "pedro@email.com" }
            );

            modelBuilder.Entity<Tarefa>().HasData(
                new Tarefa { Id = 1, Titulo = "Estudar C#", Descricao = "Revisar POO e LINQ", Concluida = false, CriadaEm = new DateTime(2026, 12, 1), UsuarioId = 1 },
                new Tarefa { Id = 2, Titulo = "Fazer exercícios", Descricao = "Resolver exercícios de EF Core", Concluida = true, CriadaEm = new DateTime(2026, 12, 2), UsuarioId = 1 },
                new Tarefa { Id = 3, Titulo = "Estudar Java", Descricao = "Introdução à linguagem", Concluida = false, CriadaEm = new DateTime(2026, 12, 3), UsuarioId = 2 }
            );
        }
    }
}
