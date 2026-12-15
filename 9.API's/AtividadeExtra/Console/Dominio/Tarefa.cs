// ============================================================================
//  MODELO Tarefa do lado do Console -> recebe o JSON da API.
//  Exemplo de JSON que vira este objeto:
//  { "id": 1, "titulo": "Estudar C#", "descricao": "...", "concluida": false,
//    "criadaEm": "2026-12-01T00:00:00", "usuarioId": 1 }
// ============================================================================

namespace ConsumirApi.Dominio
{
    public class Tarefa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public bool Concluida { get; set; }      // true = concluída, false = pendente
        public DateTime CriadaEm { get; set; }   // a data em texto no JSON vira DateTime
        public int UsuarioId { get; set; }       // id do usuário dono da tarefa
    }
}
