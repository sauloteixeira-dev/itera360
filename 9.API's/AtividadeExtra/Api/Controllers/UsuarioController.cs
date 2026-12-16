
using Api.Data;
using Api.Dominio;
using Microsoft.AspNetCore.Mvc;

[Route("usuarios")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly Context _UsuarioContext;

    public UsuarioController(Context usuarioContext)
    {
        _UsuarioContext = usuarioContext;
    }

    // GET /usuarios
    [HttpGet]
    public IActionResult ListarUsuarios()
    {
        var todosUsuarios = _UsuarioContext.Usuarios.ToList();
        return Ok(todosUsuarios);
    }

    // POST /usuarios
    [HttpPost]
    public IActionResult AdicionarNovoUsuario([FromBody] Usuario usuario)
    {
        usuario.Id = 0;//esse irá subir de acordo com o haskey 

        _UsuarioContext.Usuarios.Add(usuario);
        _UsuarioContext.SaveChanges();

        return Ok(new { Id = usuario.Id });
    }

    // GET /usuarios/{id}/tarefas
    [HttpGet("{id}/tarefas")]
    public IActionResult ListarTarefasDoUsuario([FromRoute] int id)
    {
        var usuarioExiste = _UsuarioContext.Usuarios.Any(u => u.Id == id);

        if (!usuarioExiste)
        {
            return NotFound("Usuário não encontrado!");
        }

        var tarefas = _UsuarioContext.Tarefas
            .Where(t => t.UsuarioId == id)
            .ToList();

        return Ok(tarefas);
    }
}
