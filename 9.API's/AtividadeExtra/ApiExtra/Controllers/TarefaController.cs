using Api.Data;
using Api.Dominio;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class TarefaController : Controller
{
    private readonly Context _context;

    public TarefaController(Context context)
    {
        _context = context;
    }

    // 1. Buscar tarefa pelo ID
    [HttpGet("{tarefaId}")]
    public IActionResult ListarTarefaPeloId([FromRoute] int tarefaId)
    {
        var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == tarefaId);
        return (tarefa == null) ? NotFound("Tarefa não encontrada!") : Ok(tarefa);
    }

    // 2. Listar todas as tarefas
    [HttpGet]
    public IActionResult ListarTarefas()
    {
        var todasTarefas = _context.Tarefas.ToList();
        return Ok(todasTarefas);
    }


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
    /*
    Teste no Swagger (POST):
    {
      "id": 0,
      "titulo": "Minha primeira tarefa",
      "descricao": "Descrição da tarefa",
      "concluida": false,
      "criadaEm": "2026-12-16T01:00:00.000Z",
      "usuarioId": 1
    }
    */


    [HttpPut("{tarefaId}")]
    public IActionResult AtualizarTarefa([FromRoute] int tarefaId, [FromBody] Tarefa tarefa)
    {
        var tarefaExiste = _context.Tarefas.FirstOrDefault(t => t.Id == tarefaId);
        if (tarefaExiste == null)
        {
            return NotFound("Tarefa não encontrada!");
        }

        tarefaExiste.Titulo = tarefa.Titulo;
        tarefaExiste.Descricao = tarefa.Descricao;
        tarefaExiste.Concluida = tarefa.Concluida;

        _context.Tarefas.Update(tarefaExiste);
        _context.SaveChanges();

        return NoContent();
    }


    [HttpDelete("{tarefaId}")]
    public IActionResult ExcluirTarefa([FromRoute] int tarefaId)
    {
        var tarefa = _context.Tarefas.FirstOrDefault(t => t.Id == tarefaId);
        if (tarefa == null)
        {
            return NotFound("Tarefa não encontrada!");
        }

        _context.Tarefas.Remove(tarefa);
        _context.SaveChanges();

        return NoContent();
    }

    // POST: api/Tarefa/usuario/1
    [HttpPost("usuario/{usuarioId}")]
    public IActionResult AdicionarTarefaParaUsuario([FromRoute] int usuarioId, [FromBody] Tarefa tarefa)
    {

        var usuarioExiste = _context.Usuarios.Any(u => u.Id == usuarioId);
        if (!usuarioExiste)
        {
            return NotFound("Usuário não encontrado!");
        }

        tarefa.Id = 0;
        tarefa.UsuarioId = usuarioId;
        tarefa.CriadaEm = DateTime.Now;

        _context.Tarefas.Add(tarefa);
        _context.SaveChanges();

        return Ok(new { Id = tarefa.Id, UsuarioId = tarefa.UsuarioId });
    }


    // GET: api/Tarefa/usuario/1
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
