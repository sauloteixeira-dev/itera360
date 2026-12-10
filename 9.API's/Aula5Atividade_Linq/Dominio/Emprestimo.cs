namespace Dominio;

using Newtonsoft.Json;

public class Emprestimo
{
    public int IdEmprestimo { get; set; }

    public DateOnly DataEmprestimo { get; set; }

    public DateOnly DataDevolucao { get; set; }

    public bool Alugado { get; set; }

    public Clientes Clientes { get; set; }
    public int IdCliente { get; set; }
    public List<Emprestimo> Emprestimos { get; set; } = new();

    public ItensEsportivos itensEsportivos { get; set; }
    public int IdItem { get; set; }

    public List<ItensEsportivos> Itens { get; set; } = new();

    public void AdicionarEmprestimo(int idItem, int idCliente, DateOnly dataEmprestimo, DateOnly dataDevolucao)
    {
        string caminho = "Files/Emprestimos.json";

        List<Emprestimo> todosEmprestimos = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            todosEmprestimos = JsonConvert.DeserializeObject<List<Emprestimo>>(json);
            todosEmprestimos = new List<Emprestimo>();
        }

        int novoId = todosEmprestimos.Count > 0 ? todosEmprestimos.Max(x => x.IdEmprestimo) + 1 : 1;

        var emprestimo = new Emprestimo
        {
            IdEmprestimo = novoId,
            IdItem = idItem,
            IdCliente = idCliente,
            DataEmprestimo = dataEmprestimo,
            DataDevolucao = dataDevolucao,
            Alugado = true
        };

        todosEmprestimos.Add(emprestimo);

        Directory.CreateDirectory("Files");

        string jsonNovo = JsonConvert.SerializeObject(
            todosEmprestimos, Formatting.Indented);

        File.WriteAllText(caminho, jsonNovo);

        Console.WriteLine("Empréstimo cadastrado com sucesso!");
    }




}