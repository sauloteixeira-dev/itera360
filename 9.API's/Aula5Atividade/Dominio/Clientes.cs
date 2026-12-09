namespace Dominio;

using Newtonsoft.Json;

public class Clientes
{
    public int IdCliente { get; set; }
    public string NomeCliente { get; set; }


    public void AdicionarCliente(string nome)
    {
        string caminho = "Files/Dados.json";

        DadosSistema dados = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            dados = JsonConvert.DeserializeObject<DadosSistema>(json)
                    ?? new DadosSistema();
        }

        int novoId = dados.Clientes.Count > 0
            ? dados.Clientes.Max(x => x.IdCliente) + 1
            : 1;

        var cliente = new Clientes
        {
            IdCliente = novoId,
            NomeCliente = nome
        };

        dados.Clientes.Add(cliente);

        Directory.CreateDirectory("Files");

        string jsonAtualizado = JsonConvert.SerializeObject(
            dados, Formatting.Indented);

        File.WriteAllText(caminho, jsonAtualizado);

        Console.WriteLine("Cliente cadastrado com sucesso!");
    }
}