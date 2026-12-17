using Desafio1Api.Dominio;
using Desafio1Api.Data;
using Microsoft.AspNetCore.Mvc;



[Route("/api/[controller]")]
[ApiController]
public class JogosController : ControllerBase
{
    private readonly Context _jogoContext;

    public JogosController(Context jogoContext)
    {
        _jogoContext = jogoContext;
    }

    [HttpGet]
    public IActionResult ListarJogos()
    {
        var todosJogos = _jogoContext.Jogos.ToList();
        return Ok(todosJogos);
    }

    [HttpGet("{id}")]
    public IActionResult DetalhesDoJogo([FromRoute] int id)
    {
        var detalhes = _jogoContext.Jogos.Where(j => j.Id == id).ToList();
        if (detalhes.Count() <= 0)
        {
            return NotFound();
        }

        return Ok(detalhes);
    }


    [HttpPost]//POST /api/jogos: Adicionar um novo jogo.
    public IActionResult AdicionarNovoJogo([FromBody] Jogo jogo)
    {
        jogo.Id = 0;
        _jogoContext.Jogos.Add(jogo);
        _jogoContext.SaveChanges();
        return Ok(new { Id = jogo.Id });
    }

    [HttpPut("{id}")] //PUT /api/jogos/{id}
    public IActionResult AtualizarJogo([FromRoute] int id, [FromBody] Jogo jogo)
    {
        var atualizarJogo = _jogoContext.Jogos.FirstOrDefault(j => j.Id == id);
        if (atualizarJogo == null)
        {
            return NotFound("Jogo não encontrado!");
        }


        atualizarJogo.Nome = jogo.Nome;
        

        _jogoContext.SaveChanges();
        return Ok();
    }

    [HttpDelete("{id}")]// /api/jogos/{id}
    public IActionResult DeletarJogo([FromRoute] int id)
    {
        var jogo = _jogoContext.Jogos.FirstOrDefault(d => d.Id == id);
        if (jogo == null)
        {
            return NotFound();
        }
        _jogoContext.Remove(jogo);
        _jogoContext.SaveChanges();
        return NoContent();
    }

    [HttpPost("{id}/alugar")] //alugado
    public IActionResult AlugarJogo([FromRoute] int id, [FromBody] bool alugado)
    {
        var aluguel = _jogoContext.Jogos.FirstOrDefault(a => a.Id == id);
        if (aluguel == null)
        {
            return NotFound("Jogo não encontrado!");
        }
        aluguel.Alugado = true;
        _jogoContext.SaveChanges();
        return NoContent();
    }

    [HttpPost("{id}/devolver")] //alugado
    public IActionResult DevolverJogo([FromRoute] int id, [FromBody] bool alugado)
    {
        var aluguel = _jogoContext.Jogos.FirstOrDefault(a => a.Id == id);
        if (aluguel == null)
        {
            return NotFound("Jogo não encontrado!");
        }
        aluguel.Alugado = false;
        _jogoContext.SaveChanges();
        return NoContent();
    }








}