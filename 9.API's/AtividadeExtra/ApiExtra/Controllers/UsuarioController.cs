using Api.Data;
using Api.Dominio;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Migrations.Operations;

[Route("api/[controller]")]
[ApiController]

public class UsuarioController : Controller
{
    private readonly Context _UsuarioContext;

    public UsuarioController(Context usuarioContext)
    {
        _UsuarioContext = usuarioContext;
    }

    [HttpGet("{UsuarioID}")]
    public IActionResult ListarUsuariosPeloId([FromRoute] int UsuarioID)
    {
        var usuario = _UsuarioContext.Usuarios.FirstOrDefault(u => u.Id == UsuarioID);
        return (usuario == null) ? NotFound() : Ok(usuario);
    }

    [HttpGet]
    public IActionResult ListarUsuarios()
    {
        var todosUsuarios = _UsuarioContext.Usuarios.ToList();
        return Ok(todosUsuarios);
    }

    [HttpPost]
    public IActionResult AdicionarNovoUsuario([FromBody] Usuario usuario)
    {
        usuario.Id = 0;
        _UsuarioContext.Add(usuario);
        _UsuarioContext.SaveChanges();//SALVAR NO BANCO
        return Ok(new { Id = usuario.Id });

    }/*
    {
    Adicionar copie o codigo:

  "id": 0,
  "nome": "NovoNome",
  "email": "novoEmail@novoemail",
  "tarefas": [
    {
      "id": 0,
      "titulo": "Estudar EF Core",
      "descricao": "Testando o POST na API",
      "concluida": false,
      "criadaEm": "2026-12-16T00:50:00.000Z",
      "usuarioId": 0
    }
  ]
}
    */

    [HttpPut("{usuarioId}")] // Sem os parênteses ao redor das chaves
    public IActionResult AtualizarUsuario([FromRoute] int usuarioId, [FromBody] Usuario usuario)
    {
        var UsuarioExiste = _UsuarioContext.Usuarios.FirstOrDefault(u => u.Id == usuarioId);
        if (UsuarioExiste == null)
        {
            return NotFound("Usuário não encontrado!");
        }

        UsuarioExiste.Nome = usuario.Nome;
        UsuarioExiste.Email = usuario.Email;

        _UsuarioContext.Usuarios.Update(UsuarioExiste); // Garante que o EF gere o UPDATE
        _UsuarioContext.SaveChanges();

        return NoContent();
    }
    /*
    Testes no Swagger copiar:

    {"id": 0,
  "nome": "Atualize aqui",
  "email": "NovoEmail@emailnovo.com",
  "tarefas": [] }

    */


    [HttpDelete("({usuarioId})")]
    public IActionResult ExcluirUsuario([FromRoute] int usuarioId)
    {
        var usuario = _UsuarioContext.Usuarios.FirstOrDefault(u => u.Id == usuarioId);
        if (usuario == null)
        {
            return NotFound("Usuário não encontrado!");
        }
        _UsuarioContext.Remove(usuario);
        _UsuarioContext.SaveChanges();
        return NoContent();
    }

}