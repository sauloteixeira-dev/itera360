using System.ComponentModel;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
//exemplo: URL https://api.itera360.com.br/Usuario/[UsuarioID]

public class UsuarioController : Controller
{
    private readonly List<Usuario> _Usuarios;
    private readonly List<Tarefa> _Tarefas;

    //Usuarios para testes

    public UsuarioController()
    {
        _Usuarios = new List<Usuario>();
        _Tarefas = new List<Tarefa>();

        // Usuários para testes
        _Usuarios.Add(new Usuario { IdUsuario = 1, NomeUsuario = "Saulo", EmailUsuario = "sauloaa@gmail.com" });
        _Usuarios.Add(new Usuario { IdUsuario = 2, NomeUsuario = "João", EmailUsuario = "" });
        _Usuarios.Add(new Usuario { IdUsuario = 3, NomeUsuario = "Pedro", EmailUsuario = "" });


        // Tarefas para testes
        _Tarefas.Add(new Tarefa { IdTarefa = 1, TituloTarefa = "Estudar C#", UsuarioId = 1 });
        _Tarefas.Add(new Tarefa { IdTarefa = 2, TituloTarefa = "Fazer exercícios", UsuarioId = 1 });
        _Tarefas.Add(new Tarefa { IdTarefa = 3, TituloTarefa = "Estudar Java", UsuarioId = 2 });
        _Tarefas.Add(new Tarefa
        {
            IdTarefa = 2,
            TituloTarefa = "Fazer exercícios",
            DescricaoTarefa = "Resolver exercícios de programação",
            ConcluidaTarefa = true,
            CriadaEmTarefa = DateTime.Now,
            UsuarioId = 1
        });
    }
    //-----------------------------------------------------------------------------------------------------------------------

    //listar todos usuários:
    [HttpGet]
    public IActionResult ListarUsuarios()//Mostrar todos Usuarios
    {
        return Ok(_Usuarios);
    }

    //-----------------------------------------------------------------------------------------------------------------------
    //Adicionar Novo Usuário
    [HttpPost]
    public IActionResult Post([FromBody] Usuario Usuario)
    {
        Usuario.IdUsuario = _Usuarios.Count() + 1;

        Usuario.Tarefa ??= new List<Tarefa>();

        _Usuarios.Add(Usuario);

        return Ok(new { IdUsuario = Usuario.IdUsuario });
    }

    //-----------------------------------------------------------------------------------------------------------------------


    [HttpGet("{UsuarioID}/tarefas")]
    public IActionResult Get([FromRoute] int UsuarioID)//Listar Usuarios pelo Id
    {
        var Usuario = _Usuarios.FirstOrDefault(c => c.IdUsuario == UsuarioID);


        if (Usuario == null)
        {
            return NotFound();//erro 404
        }

        var Tarefas = _Tarefas.Where(t => t.UsuarioId == UsuarioID).ToList();

        return Ok(Tarefas);//code 200
    }



}