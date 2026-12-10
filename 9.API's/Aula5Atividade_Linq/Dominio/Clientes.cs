namespace Dominio;

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public class Clientes
{
    public int IdCliente { get; set; }
    public string NomeCliente { get; set; }

    public void AdicionarCliente(string nome)
    {
        string caminho = "Files/Dados.json";

        JObject dados;

        if (File.Exists(caminho))
        {
            dados = JObject.Parse(File.ReadAllText(caminho));
        }
        else
        {
            dados = new JObject
            {
                ["Clientes"] = new JArray(),
                ["Itens"] = new JArray(),
                ["Emprestimos"] = new JArray()
            };
        }

        JArray clientes = (JArray)dados["Clientes"];

        int novoId = clientes.Count > 0 ? clientes.Max(x => (int)x["IdCliente"]) + 1 : 1;

        Clientes cliente = new()
        {
            IdCliente = novoId,
            NomeCliente = nome
        };

        clientes.Add(JObject.FromObject(cliente));

        Directory.CreateDirectory("Files");

        File.WriteAllText(
            caminho,
            dados.ToString(Formatting.Indented)
        );

        Console.WriteLine("Cliente cadastrado com sucesso!");
    }

    public void MostrarTodosClientes()
    {
        string caminho = "Files/Dados.json";

        if (!File.Exists(caminho))
        {
            Console.WriteLine("Nenhum cliente cadastrado!");
            return;
        }

        string json = File.ReadAllText(caminho);

        JObject dados = JObject.Parse(json);

        JArray todosItens = (JArray)dados["Clientes"];

        if (todosItens == null || todosItens.Count == 0)
        {
            Console.WriteLine("Nenhum cliente cadastrado.");
            return;
        }

        foreach (var item in todosItens)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"ID: {item["IdCliente"]}");
            Console.WriteLine($"Nome: {item["NomeCliente"]}");
        }

        Console.WriteLine("-------------------------");
    }


    public int QuantosClientes()
    {
        string caminho = "Files/Dados.json";
        string json = File.ReadAllText(caminho);
        JObject dados = JObject.Parse(json);
        JArray todosClientes = (JArray)dados["Clientes"];

        int Qtd = todosClientes.Count();

        return Qtd;
    }


}