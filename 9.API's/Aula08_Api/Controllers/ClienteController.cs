using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
//exemplo: URL https://api.itera360.com.br/cliente/[ClienteID]

public class ClienteController : Controller
{
    private readonly List<Cliente> _clientes;

    //Clientes para testes
    public ClienteController()
    {
        _clientes = new List<Cliente>();
        _clientes.Add(new Cliente { Id = 1, Nome = "Saulo", Email = "sauloaa@gmail.com" });
        _clientes.Add(new Cliente { Id = 2, Nome = "João", Email = "" });
        _clientes.Add(new Cliente { Id = 3, Nome = "Pedro", Email = "" });

    }
    [HttpGet("{ClienteID}")]//indicar onde vai entrar o metodo
    public IActionResult Get([FromRoute] int ClienteID)//Listar clientes pelo Id
    {
        var cliente = _clientes.FirstOrDefault(c => c.Id == ClienteID);

        if (cliente == null)
        {
            return NotFound();//erro 404
        }
        else
        {
            return Ok(cliente);//code 200
        }

    }

    [HttpGet]
    public IActionResult ListarClientes()//Mostrar todos Clientes
    {
        return Ok(_clientes);
    }
    [HttpPost]
    public IActionResult Post([FromBody] Cliente cliente)//Adicionar novo cliente com Id Incremental
    {
        cliente.Id = _clientes.Count() + 1;
        _clientes.Add(cliente);
        return Ok(new { Id = cliente.Id });
    }

    [HttpPut("({clientID})")]//ATUALIZAR OS DADOS DO CLIENTE
    public IActionResult Put([FromRoute] int clientID, [FromBody] Cliente cliente)
    {
        var clienteExistente = _clientes.FirstOrDefault(c => c.Id == clientID);
        if (clienteExistente == null)
        {
            return NotFound();//404
        }
        clienteExistente.Nome = cliente.Nome;
        clienteExistente.Email = cliente.Email;
        return NoContent();//nada 204
    }
    [HttpDelete("({clienteID})")]//Deletar pelo ID do cliente
    public IActionResult Delete([FromRoute] int clienteID)
    {
        var cliente = _clientes.FirstOrDefault(c => c.Id == clienteID);

        if (cliente == null)
        {
            return NotFound();
        }
        _clientes.Remove(cliente);
        return NoContent();
    }



}