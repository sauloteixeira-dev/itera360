// ============================================================================
//  DTO = Data Transfer Object ("objeto de transferência de dados").
//  É uma classe só com os campos que o CLIENTE pode mandar para a API.
//
//  Por que não receber a entidade Usuario direto no POST?
//   - O cliente poderia mandar um "Id" e bagunçar a chave primária.
//   - A entidade tem coisas internas (lista de Tarefas) que o cliente não deve mexer.
//  Então: DTO na ENTRADA, e a API monta a entidade com segurança.
// ============================================================================

// DataAnnotations = atributos de validação ([Required], [MaxLength], [EmailAddress]...)
using System.ComponentModel.DataAnnotations;

namespace Api.Dtos
{
    public class CriarUsuarioDto
    {
        // [Required] -> se vier vazio, a API responde 400 (Bad Request) AUTOMATICAMENTE,
        // antes mesmo de entrar no método do controller (graças ao [ApiController]).
        [Required(ErrorMessage = "Nome é obrigatório.")]
        [MaxLength(100)] // mesmo tamanho da coluna no banco
        public string Nome { get; set; }

        [Required(ErrorMessage = "Email é obrigatório.")]
        [EmailAddress(ErrorMessage = "Email inválido.")] // verifica se tem formato de email
        [MaxLength(150)]
        public string Email { get; set; }

        // Repare: NÃO tem Id aqui. Quem gera o Id é o banco.
    }
}
