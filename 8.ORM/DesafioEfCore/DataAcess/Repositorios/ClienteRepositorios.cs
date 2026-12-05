using DataAcess;
using Dominio;
using Microsoft.EntityFrameworkCore;


public class ClienteRepositorios
{
    private readonly Contexto _contexto;
    public ClienteRepositorios(Contexto contexto)
    {
        _contexto = contexto;
    }

    //Chamadas no Banco de dados


    public void CadastrarNovoCliente(string nome, string email, string telefone)
    {
        var NovoCliente = new Clientes
        {
            NomeClientes = nome,
            EmailClientes = email,
            TelefoneClientes = telefone,


        };
        _contexto.Clientes.Add(NovoCliente);
        _contexto.SaveChanges();
        Console.WriteLine($"Cliente cadastrado com Sucesso!");
    }

    public int BuscaPeloIdCliente(int idCliente)
    {
        var cliente = _contexto.Clientes.FirstOrDefault(c => c.ClientesId == idCliente);
        if (cliente == default)
        {
            Console.WriteLine("Cliente não encontrado");
            return 1;
        }
        else
        {
            return 2;
        }
    }

    public void AtualizarCliente(int idCliente, string nome, string email, string telefone)
    {
        var novoCliente = _contexto.Clientes.FirstOrDefault(c => c.ClientesId == idCliente);
        if (novoCliente != null)
        {
            Console.WriteLine("----------------------------");
            var i = nome != string.Empty ? novoCliente.NomeClientes = nome : novoCliente.NomeClientes;

            // if (nome != string.Empty)
            // {

            //     novoCliente.NomeClientes = nome;
            //     Console.WriteLine($"Nome Alterado com Sucesso!");
            // }
            if (email != string.Empty)
            {
                novoCliente.EmailClientes = email;
                Console.WriteLine($"Email Alterado com Sucesso!");
            }
            if (telefone != string.Empty)
            {
                novoCliente.TelefoneClientes = telefone;
                Console.WriteLine($"Telefone Alterado com Sucesso! ");
            }

            _contexto.SaveChanges();
        }
        else
        {
            Console.WriteLine("Cliente não encontrado!");
        }
    }

    public void MostrarTodosClientesCadastrados()
    {
        var ClientesCadastrados = _contexto.Clientes.ToList();
        Console.WriteLine("Clientes Cadastrados: \n");
        foreach (var clientes in ClientesCadastrados)
        {

            Console.WriteLine($"Id: {clientes.ClientesId} - Nome: {clientes.NomeClientes} - Email: {clientes.EmailClientes} - Telefone: {clientes.TelefoneClientes}");
        }
    }

    public void ExcluirCliente(int idCliente)
    {
        var Cliente = _contexto.Clientes.FirstOrDefault(j => j.ClientesId == idCliente);
        if (Cliente == default)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }
        _contexto.Clientes.Remove(Cliente);

        Console.WriteLine($"Jogo removido com Sucesso!");
        _contexto.SaveChanges();
    }

    #region Relatorios
    public void ClientesQueMaisAlugam()
    {
        var ClientesMaisAlugam = _contexto.Alugueis.Take(10)
        .GroupBy(a => new { a.ClienteId, a.Clientes.NomeClientes })
        .Select(grupo => new
        {
            JogoId = grupo.Key.ClienteId,
            NomeCliente = grupo.Key.NomeClientes,
            TotalAlugueis = grupo.Count()
        })
        .OrderByDescending(x => x.TotalAlugueis)
        .ToList();

        Console.WriteLine("--- 10 Clientes Que Mais Alugam ---");
        int posicao = 1;
        foreach (var clientes in ClientesMaisAlugam)
        {

            Console.WriteLine($"{posicao}. Nome: {clientes.NomeCliente} - {clientes.TotalAlugueis}");
            posicao++;
        }
        Console.WriteLine("");
    }
    #endregion
}


