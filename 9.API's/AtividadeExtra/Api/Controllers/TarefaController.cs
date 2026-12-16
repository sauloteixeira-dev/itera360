
using Api.Data;
using Api.Dominio;
using Microsoft.AspNetCore.Mvc;

[Route("tarefas")]
[ApiController]
public class TarefaController : ControllerBase
{
    private readonly Context _context;

    public TarefaController(Context context)
    {
        _context = context;
    }

    // GET /tarefas
    [HttpGet]
    public IActionResult ListarTarefas()
    {
        var todasTarefas = _context.Tarefas.ToList();
        return Ok(todasTarefas);
    }

    // POST /tarefas
    [HttpPost]
    public IActionResult AdicionarNovaTarefa([FromBody] Tarefa tarefa)
    {
        var usuarioExiste = _context.Usuarios.Any(u => u.Id == tarefa.UsuarioId);

        if (!usuarioExiste)
        {
            return BadRequest("Usuário informado não existe!");
        }

        tarefa.Id = 0;
        tarefa.CriadaEm = DateTime.Now;

        _context.Tarefas.Add(tarefa);
        _context.SaveChanges();

        return Ok(new { Id = tarefa.Id });
    }

    // PUT /tarefas/{id}/concluir
    [HttpPut("{id}/concluir")]
    public IActionResult ConcluirTarefa([FromRoute] int id)
    {
        var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == id);

        if (tarefa == null)
        {
            return NotFound("Tarefa não encontrada!");
        }

        tarefa.Concluida = true;

        _context.SaveChanges();

        return NoContent();
    }

    // GET /tarefas/usuario/{usuarioId}
    [HttpGet("usuario/{usuarioId}")]
    public IActionResult ListarTarefasPorUsuario([FromRoute] int usuarioId)
    {
        var usuarioExiste = _context.Usuarios.Any(u => u.Id == usuarioId);

        if (!usuarioExiste)
        {
            return NotFound("Usuário não encontrado!");
        }

        var tarefasDoUsuario = _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToList();

        return Ok(tarefasDoUsuario);
    }
}
