// ============================================================================
//  DTO de entrada do POST /tarefas.
//  O cliente manda só: Titulo, Descricao e UsuarioId.
//  Os campos Id, Concluida e CriadaEm são definidos pela API (no controller),
//  assim ninguém cria uma tarefa "já concluída" ou com data falsa.
// ============================================================================

using System.ComponentModel.DataAnnotations;

namespace Api.Dtos
{
    public class CriarTarefaDto
    {
        [Required(ErrorMessage = "Título é obrigatório.")]
        [MaxLength(150)]
        public string Titulo { get; set; }

        // Sem [Required] -> campo opcional.
        [MaxLength(500)]
        public string Descricao { get; set; }

        // [Range(1, ...)] -> não aceita 0 nem negativo.
        // (Se o JSON não mandar UsuarioId, o int fica 0 e cai nesta validação.)
        [Range(1, int.MaxValue, ErrorMessage = "UsuarioId inválido.")]
        public int UsuarioId { get; set; }
    }
}
