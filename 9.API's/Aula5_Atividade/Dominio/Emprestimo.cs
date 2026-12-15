namespace Dominio;

using Newtonsoft.Json;
using System.IO;

public class Emprestimo
{
    public int IdEmprestimo { get; set; }

    public int IdItem { get; set; }
    public string NomeItem { get; set; }

    public int IdCliente { get; set; }
    public string NomeCliente { get; set; }

    public string DataEmprestimo { get; set; }

    public string DataDevolucao { get; set; }

    public bool Alugado { get; set; }





    public void AdicionarEmprestimo(int idItem, int idCliente, string nome, string dataEmprestimo, string dataDevolucao)
    {
        string caminho = "Files/Emprestimos.json";
        string caminhoItens = "Files/Itens.json";

        Directory.CreateDirectory("Files");

        List<Emprestimo> todosEmprestimos = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            todosEmprestimos = JsonConvert.DeserializeObject<List<Emprestimo>>(json)
                               ?? new List<Emprestimo>();
        }

        if (!File.Exists(caminhoItens))
        {
            Console.WriteLine("Arquivo de itens não encontrado!");
            return;
        }



        string jsonItens = File.ReadAllText(caminhoItens);

        List<ItensEsportivos> todosItens =
            JsonConvert.DeserializeObject<List<ItensEsportivos>>(jsonItens)
            ?? new List<ItensEsportivos>();

        //Verifica se há itens cadastrados
        if (todosItens.Count <= 0)
        {
            Console.WriteLine("Nenhum item cadastrado");
            return;
        }

        // Verifica se o ID do item existe
        var encontrarId = todosItens.FirstOrDefault(x => x.IdItem == idItem);

        if (encontrarId == null)
        {
            Console.WriteLine("ID do item não encontrado!");
            return;
        }

        // Verifica se o item está disponível
        if (encontrarId.Disponivel == false)
        {
            Console.WriteLine("Este item já está emprestado!");
            return;
        }

        // Gera um novo ID
        int novoId = todosEmprestimos.Count > 0
            ? todosEmprestimos.Max(x => x.IdEmprestimo) + 1
            : 1;

        // Cria o empréstimo
        var emprestimo = new Emprestimo
        {
            IdEmprestimo = novoId,
            IdItem = encontrarId.IdItem,
            NomeCliente = nome,
            IdCliente = idCliente,
            DataEmprestimo = dataEmprestimo,
            DataDevolucao = dataDevolucao,
            Alugado = true
        };

        todosEmprestimos.Add(emprestimo);

        // Atualiza a disponibilidade do item
        encontrarId.Disponivel = false;

        // Salva o empréstimo
        string jsonNovo = JsonConvert.SerializeObject(
            todosEmprestimos, Formatting.Indented);

        File.WriteAllText(caminho, jsonNovo);

        // Salva os itens atualizados
        string jsonItensNovo = JsonConvert.SerializeObject(
            todosItens, Formatting.Indented);

        File.WriteAllText(caminhoItens, jsonItensNovo);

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
        Console.WriteLine($"Usuário: {emprestimo.IdCliente}\n");
        Console.WriteLine($"Nome: {emprestimo.NomeCliente}");
        Console.WriteLine($"ID do Item: {emprestimo.IdItem}");
        Console.WriteLine($"Nome: {emprestimo.NomeItem}");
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


    public void EditarEmp(int id, string AlugadoDisponivel)
    {
        string caminho = "Files/Emprestimos.json";
        string caminhoItens = "Files/Itens.json";

        // Carrega os empréstimos
        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo de empréstimos não encontrado!");
            return;
        }

        List<Emprestimo> todosEmp = JsonConvert.DeserializeObject<List<Emprestimo>>(File.ReadAllText(caminho)) ?? new List<Emprestimo>();

        // Procura o empréstimo pelo ID
        var EncontrarId = todosEmp.FirstOrDefault(x => x.IdEmprestimo == id);

        if (EncontrarId == null)
        {
            Console.WriteLine("ID não encontrado!");
            return;
        }

        // Carrega os itens
        if (!File.Exists(caminhoItens))
        {
            Console.WriteLine("Arquivo de itens não encontrado!");
            return;
        }

        List<ItensEsportivos> todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(File.ReadAllText(caminhoItens)) ?? new List<ItensEsportivos>();

        // Procura o item relacionado ao empréstimo
        var encontrarItem = todosItens.FirstOrDefault(x => x.IdItem == EncontrarId.IdItem);

        if (encontrarItem == null)
        {
            Console.WriteLine("Item não encontrado!");
            return;
        }

        // Atualiza os status
        if (AlugadoDisponivel == "a")
        {
            EncontrarId.Alugado = true;
            encontrarItem.Disponivel = false;
        }
        else if (AlugadoDisponivel == "d")
        {
            EncontrarId.Alugado = false;
            encontrarItem.Disponivel = true;
        }
        else
        {
            Console.WriteLine("Opção inválida!");
            return;
        }

        // Salva os empréstimos
        string jsonAtualizado = JsonConvert.SerializeObject(todosEmp, Formatting.Indented);

        File.WriteAllText(caminho, jsonAtualizado);

        // Salva os itens
        string jsonItensAtualizado = JsonConvert.SerializeObject(todosItens, Formatting.Indented);

        File.WriteAllText(caminhoItens, jsonItensAtualizado);

        string status = EncontrarId.Alugado ? "Alugado" : "Disponível";




        Console.WriteLine($"Empréstimo atualizado com sucesso!");
        Console.WriteLine($"Novo status: {status}");
    }
}
