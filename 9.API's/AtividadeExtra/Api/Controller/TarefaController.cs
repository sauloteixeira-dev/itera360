using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]

public class TarefaController : Controller
{
    private readonly List<Usuario> _Usuarios;
    private readonly List<Tarefa> _Tarefas;

    public TarefaController()
    {
        _Usuarios = new List<Usuario>();
        _Tarefas = new List<Tarefa>();

        // Usuários para testes
        _Usuarios.Add(new Usuario
        {
            IdUsuario = 1,
            NomeUsuario = "Saulo",
            EmailUsuario = "sauloaa@gmail.com"
        });

        _Usuarios.Add(new Usuario
        {
            IdUsuario = 2,
            NomeUsuario = "João",
            EmailUsuario = ""
        });

        // Tarefas para testes
        _Tarefas.Add(new Tarefa
        {
            IdTarefa = 1,
            TituloTarefa = "Estudar C#",
            UsuarioId = 1
        });

        _Tarefas.Add(new Tarefa
        {
            IdTarefa = 2,
            TituloTarefa = "Fazer exercícios",
            UsuarioId = 1
        });
    }

    //mostrar todas tarefas
    [HttpGet]
    public IActionResult MostrarTarefas()
    {
        return Ok(_Tarefas);
    }

    //Criar uma Tarefa
    [HttpPost]
    public IActionResult Post([FromBody] Tarefa Tar)
    {
        var Usuario = _Usuarios.FirstOrDefault(u => u.IdUsuario == Tar.UsuarioId);

        if (Usuario == null)
        {
            return NotFound("Usuário não encontrado.");
        }

        Tar.IdTarefa = _Tarefas.Count() + 1;
        Tar.Usuario = Usuario;

        _Tarefas.Add(Tar);

        return Ok(new { IdTarefa = Tar.IdTarefa });
    }

    [HttpPut("tarefas/{idTarefa}/concluir")]
    public IActionResult ConcluirTarefa([FromRoute] int idTarefa)
    {
        var Tarefa = _Tarefas.FirstOrDefault(t => t.IdTarefa == idTarefa);

        if (Tarefa == null)
        {
            return NotFound();
        }

        Tarefa.ConcluidaTarefa = true;

        return Ok(Tarefa);
    }
    // Listar tarefas de um usuário específico
    [HttpGet("usuario/{usuarioId}")]
    public IActionResult ListarTarefasPorUsuario([FromRoute] int usuarioId)
    {
        var Tarefas = _Tarefas
            .Where(t => t.UsuarioId == usuarioId)
            .ToList();

        return Ok(Tarefas);
    }
}