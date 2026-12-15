// ============================================================================
//  ENTIDADE Tarefa -> vira a tabela "Tarefas" no banco.
//  Cada tarefa pertence a UM usuário (lado "1" da relação 1:N).
// ============================================================================

using System.Text.Json.Serialization;

namespace Api.Dominio
{
    public class Tarefa
    {
        // Chave primária, gerada automaticamente pelo banco (IDENTITY).
        public int Id { get; set; }

        // nvarchar(150) NOT NULL -> obrigatório.
        public string Titulo { get; set; }

        // nvarchar(500) NULL -> opcional (pode vir vazio).
        public string Descricao { get; set; }

        // bool em C# vira "bit" no SQL Server (0 = false, 1 = true).
        // false = pendente | true = concluída.
        public bool Concluida { get; set; }

        // DateTime vira "datetime2" no SQL Server. Guarda data e hora da criação.
        public DateTime CriadaEm { get; set; }

        // CHAVE ESTRANGEIRA (FK).
        // Guarda o Id do usuário dono da tarefa. É ESTA coluna que liga as duas tabelas.
        // O EF entende pelo nome: "Usuario" + "Id" = FK para a entidade Usuario.
        public int UsuarioId { get; set; }

        // PROPRIEDADE DE NAVEGAÇÃO (não vira coluna).
        // Permite fazer tarefa.Usuario.Nome no C# sem escrever JOIN.
        // [JsonIgnore] pelo mesmo motivo da classe Usuario: evitar loop no JSON.
        [JsonIgnore]
        public Usuario Usuario { get; set; }
    }
}
