// ============================================================================
//  ENTIDADE (classe de domínio) = representa uma TABELA no banco.
//  Cada propriedade vira uma COLUNA. Cada objeto Usuario vira uma LINHA.
//  O EF Core lê esta classe e cria a tabela "Usuarios" na migration.
// ============================================================================

// "using" importa um namespace para usar o que tem dentro dele.
// Aqui precisamos do atributo [JsonIgnore], que fica em System.Text.Json.Serialization.
using System.Text.Json.Serialization;

// namespace = "pasta lógica" da classe. Convenção: NomeDoProjeto.NomeDaPasta
namespace Api.Dominio
{
    public class Usuario
    {
        // Chave primária (PK).
        // O EF Core entende sozinho: propriedade chamada "Id" (ou "UsuarioId") = chave primária.
        // Como é int, o SQL Server gera o número automaticamente (IDENTITY 1, 2, 3...).
        public int Id { get; set; }

        // Vira coluna nvarchar(100) NOT NULL (o tamanho e o NOT NULL são definidos no AppDbContext).
        public string Nome { get; set; }

        // Vira coluna nvarchar(150) NOT NULL, com índice único (não repete).
        public string Email { get; set; }

        // PROPRIEDADE DE NAVEGAÇÃO (não vira coluna!).
        // Representa o lado "N" da relação 1:N -> um usuário tem VÁRIAS tarefas.
        // No banco, quem guarda a ligação é a coluna UsuarioId lá na tabela Tarefas.
        //
        // "= new List<Tarefa>()" inicia a lista vazia, para nunca dar NullReferenceException.
        //
        // [JsonIgnore] = não manda essa lista no JSON da API.
        // Sem isso daria um LOOP infinito: Usuario -> Tarefas -> Usuario -> Tarefas...
        // (para ver as tarefas existe o endpoint GET /usuarios/{id}/tarefas)
        [JsonIgnore]
        public List<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    }
}
