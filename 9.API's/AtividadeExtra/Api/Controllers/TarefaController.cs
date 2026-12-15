// ============================================================================
//  Controller de Tarefas -> endpoints que começam com /tarefas
//  (mesma estrutura do UsuarioController; veja os comentários de lá também)
// ============================================================================

using Api.Data;
using Api.Dominio;
using Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("tarefas")] // endereço base: http://localhost:5043/tarefas
    public class TarefaController : ControllerBase
    {
        private readonly AppDbContext _context;

        // O ASP.NET injeta o AppDbContext automaticamente (registrado no Program.cs).
        public TarefaController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------------------------------------------------------
        // GET /tarefas  -> retorna todas as tarefas
        // --------------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> ListarTarefas()
        {
            var tarefas = await _context.Tarefas
                .AsNoTracking()      // só leitura
                .OrderBy(t => t.Id)
                .ToListAsync();      // SELECT * FROM Tarefas ORDER BY Id

            return Ok(tarefas);      // 200 OK
        }

        // --------------------------------------------------------------------
        // POST /tarefas  -> cria uma nova tarefa
        // Corpo esperado: { "titulo": "Estudar", "descricao": "EF Core", "usuarioId": 1 }
        // --------------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> CriarTarefa([FromBody] CriarTarefaDto dto)
        {
            // Não deixa criar tarefa para um usuário que não existe.
            // (Sem essa checagem, o banco daria erro de FK e a API devolveria 500.)
            bool usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == dto.UsuarioId);
            if (!usuarioExiste)
            {
                return NotFound("Usuário não encontrado."); // 404
            }

            // Monta a entidade. Os campos de controle são definidos AQUI, não pelo cliente.
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                Concluida = false,         // toda tarefa nasce pendente
                CriadaEm = DateTime.Now,   // data/hora do momento da criação
                UsuarioId = dto.UsuarioId  // liga a tarefa ao usuário (FK)
            };

            _context.Tarefas.Add(tarefa);        // prepara o INSERT
            await _context.SaveChangesAsync();   // executa o INSERT no banco

            return Created($"/tarefas/{tarefa.Id}", tarefa); // 201 Created
        }

        // --------------------------------------------------------------------
        // PUT /tarefas/{id}/concluir  -> marca uma tarefa como concluída
        // Ex.: PUT /tarefas/3/concluir   (não precisa de corpo)
        // PUT = verbo HTTP usado para ATUALIZAR um recurso existente.
        // --------------------------------------------------------------------
        [HttpPut("{id}/concluir")]
        public async Task<IActionResult> ConcluirTarefa([FromRoute] int id)
        {
            // Aqui NÃO usamos AsNoTracking, porque vamos ALTERAR o objeto.
            // O EF "vigia" a entidade e percebe sozinho o que mudou.
            // FirstOrDefaultAsync -> devolve o primeiro que achar, ou null se não achar.
            var tarefa = await _context.Tarefas.FirstOrDefaultAsync(t => t.Id == id);
            if (tarefa == null)
            {
                return NotFound("Tarefa não encontrada."); // 404
            }

            tarefa.Concluida = true;             // altera só em memória...
            await _context.SaveChangesAsync();   // ...e aqui o EF gera: UPDATE Tarefas SET Concluida = 1 WHERE Id = @id

            return Ok(tarefa); // 200 OK com a tarefa atualizada
        }

        // --------------------------------------------------------------------
        // GET /tarefas/usuario/{usuarioId}  -> tarefas de um usuário específico
        // Ex.: GET /tarefas/usuario/1
        // (Mesmo resultado de GET /usuarios/1/tarefas; o enunciado pede os dois.)
        // --------------------------------------------------------------------
        [HttpGet("usuario/{usuarioId}")]
        public async Task<IActionResult> ListarTarefasPorUsuario([FromRoute] int usuarioId)
        {
            bool usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == usuarioId);
            if (!usuarioExiste)
            {
                return NotFound("Usuário não encontrado.");
            }

            var tarefas = await _context.Tarefas
                .AsNoTracking()
                .Where(t => t.UsuarioId == usuarioId)
                .OrderBy(t => t.Id)
                .ToListAsync();

            return Ok(tarefas);
        }
    }
}
