// ============================================================================
//  CONTROLLER = classe que recebe as requisições HTTP e devolve respostas.
//  Cada método público com [HttpGet], [HttpPost]... vira um ENDPOINT.
//
//  Fluxo de uma requisição:
//  Cliente (Console/Swagger) -> HTTP -> Controller -> AppDbContext -> SQL Server
//                            <- JSON <-            <-               <-
// ============================================================================

using Api.Data;                       // AppDbContext
using Api.Dominio;                    // Usuario
using Api.Dtos;                       // CriarUsuarioDto
using Microsoft.AspNetCore.Mvc;       // ControllerBase, [HttpGet], Ok(), NotFound()...
using Microsoft.EntityFrameworkCore;  // métodos async do EF: ToListAsync, AnyAsync...

namespace Api.Controllers
{
    // [ApiController] liga comportamentos de API:
    //   - valida o DTO automaticamente (devolve 400 se faltar campo obrigatório)
    //   - lê o corpo JSON sozinho nos parâmetros [FromBody]
    [ApiController]

    // [Route] define o "endereço base" de todos os endpoints desta classe.
    // Aqui: http://localhost:5043/usuarios
    [Route("usuarios")]

    // ControllerBase = controller sem suporte a Views (HTML). Ideal para API.
    public class UsuarioController : ControllerBase
    {
        // Campo que guarda o contexto do banco. "readonly" = só é atribuído no construtor.
        // Convenção: campos privados começam com "_".
        private readonly AppDbContext _context;

        // INJEÇÃO DE DEPENDÊNCIA:
        // Não damos "new AppDbContext()". O ASP.NET cria e entrega pronto aqui,
        // porque registramos ele no Program.cs com builder.Services.AddDbContext.
        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        // --------------------------------------------------------------------
        // GET /usuarios  -> retorna todos os usuários
        // --------------------------------------------------------------------
        // async/await: o servidor não fica "travado" esperando o banco responder;
        // ele atende outras requisições enquanto isso.
        // Task<IActionResult>: "uma tarefa assíncrona que vai devolver uma resposta HTTP".
        [HttpGet]
        public async Task<IActionResult> ListarUsuarios()
        {
            var usuarios = await _context.Usuarios
                .AsNoTracking()          // só leitura: o EF não precisa "vigiar" mudanças (mais rápido)
                .OrderBy(u => u.Id)      // ORDER BY Id
                .ToListAsync();          // executa o SELECT de verdade no banco

            return Ok(usuarios);         // 200 OK + lista em JSON
        }

        // --------------------------------------------------------------------
        // POST /usuarios  -> cria um novo usuário
        // Corpo esperado (JSON): { "nome": "Ana", "email": "ana@email.com" }
        // --------------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> CriarUsuario([FromBody] CriarUsuarioDto dto) // [FromBody] = vem do corpo JSON
        {
            // AnyAsync -> "existe algum registro que atenda a condição?" (true/false)
            // SQL gerado parecido com: SELECT CASE WHEN EXISTS(... WHERE Email = @email) ...
            bool emailExiste = await _context.Usuarios.AnyAsync(u => u.Email == dto.Email);
            if (emailExiste)
            {
                return Conflict("Já existe um usuário com esse email."); // 409 Conflict
            }

            // Converte o DTO (o que o cliente mandou) na ENTIDADE (o que vai pro banco).
            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email
                // Id fica 0 aqui -> o banco vai gerar
            };

            _context.Usuarios.Add(usuario);      // marca para INSERT (ainda não foi pro banco!)
            await _context.SaveChangesAsync();   // AGORA executa o INSERT. Depois disso usuario.Id já tem valor.

            // 201 Created = "criado com sucesso". Primeiro parâmetro: onde achar o recurso.
            return Created($"/usuarios/{usuario.Id}", usuario);
        }

        // --------------------------------------------------------------------
        // GET /usuarios/{id}/tarefas  -> tarefas de um usuário específico
        // Ex.: GET /usuarios/1/tarefas
        // --------------------------------------------------------------------
        // {id} na rota é um PARÂMETRO: o valor da URL cai na variável "id" do método.
        [HttpGet("{id}/tarefas")]
        public async Task<IActionResult> ListarTarefasDoUsuario([FromRoute] int id) // [FromRoute] = vem da URL
        {
            // Primeiro confere se o usuário existe, para diferenciar:
            //   usuário não existe -> 404
            //   usuário existe mas sem tarefas -> 200 com lista vazia []
            bool usuarioExiste = await _context.Usuarios.AnyAsync(u => u.Id == id);
            if (!usuarioExiste)
            {
                return NotFound("Usuário não encontrado."); // 404 Not Found
            }

            var tarefas = await _context.Tarefas
                .AsNoTracking()
                .Where(t => t.UsuarioId == id)   // WHERE UsuarioId = @id
                .OrderBy(t => t.Id)
                .ToListAsync();

            return Ok(tarefas); // 200 OK
        }
    }
}
