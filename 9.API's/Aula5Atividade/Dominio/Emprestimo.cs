namespace Dominio;

using Newtonsoft.Json;
using System.IO;

public class Emprestimo
{
    public int IdEmprestimo { get; set; }

    public int IdItem { get; set; }

    public int IdCliente { get; set; }
    public string NomeCliente { get; set; }

    public string DataEmprestimo { get; set; }

    public string DataDevolucao { get; set; }

    public bool Alugado { get; set; }




    public void AdicionarEmprestimo(int idItem, int idCliente, string nome, string dataEmprestimo, string dataDevolucao)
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
            NomeCliente = nome,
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
    public void BuscarEmprestimoPorId(int id)
    {
        string caminho = "Files/Emprestimos.json";

        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo de empréstimos não encontrado!");
            return;
        }

        string json = File.ReadAllText(caminho);

        var todosEmprestimos = JsonConvert.DeserializeObject<List<Emprestimo>>(json);

        if (todosEmprestimos == null || todosEmprestimos.Count == 0)
        {
            Console.WriteLine("Nenhum empréstimo cadastrado!");
            return;
        }

        var emprestimo = todosEmprestimos.FirstOrDefault(x => x.IdEmprestimo == id);

        if (emprestimo == null)
        {
            Console.WriteLine("Empréstimo não encontrado!");
            return;
        }

        Console.WriteLine($"ID do Empréstimo: {emprestimo.IdEmprestimo}");
        Console.WriteLine($"ID do Usuário: {emprestimo.IdCliente}");
        Console.WriteLine($"Data empréstimo: {emprestimo.DataEmprestimo}");
        Console.WriteLine($"Data Devolução: {emprestimo.DataDevolucao}");

        string status = emprestimo.Alugado ? "Alugado" : "Disponível";
        Console.WriteLine($"Disponibilidade: {status}");

    }

    public int QuantosEmp()
    {
        string caminho = "Files/Emprestimos.json";
        string json = File.ReadAllText(caminho);
        var todosEmp = JsonConvert.DeserializeObject<List<Emprestimo>>(json);

        int Qtd = todosEmp.Count();

        return Qtd;
    }

    public void EditarEmp(int id, string truefalse)
    {
        string caminho = "Files/Emprestimos.json";

        // Verifica se o arquivo existe
        List<Emprestimo> todosEmp = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            todosEmp = JsonConvert.DeserializeObject<List<Emprestimo>>(json) ?? new List<Emprestimo>();
        }

        var EncontrarId = todosEmp.FirstOrDefault(x => x.IdEmprestimo == id);

        if (EncontrarId == null)
        {
            Console.WriteLine("ID não encontrado!");
            return;
        }
        else
        {
            if (truefalse == "A")
            {
                EncontrarId.Alugado = true;
            }
            else if (truefalse == "D")
            {
                EncontrarId.Alugado = false;
            }
            else
            {
                Console.WriteLine("Opção inválida! Digite A ou D.");
                return;
            }
        }

        // Salvar alterações no JSON
        string jsonAtualizado = JsonConvert.SerializeObject(todosEmp, Formatting.Indented);

        File.WriteAllText(caminho, jsonAtualizado);

        Console.WriteLine("Item Atualizado com sucesso!\n");
    }


}
