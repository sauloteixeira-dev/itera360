namespace Dominio;

using Newtonsoft.Json;
using System.IO;
using System.Security.Cryptography.X509Certificates;

public class ItensEsportivos
{
    public int IdItem { get; set; }
    public string NomeItem { get; set; }
    public bool Disponivel { get; set; }

    public void AdicionarItens(string nome)
    {
        string caminho = "Files/Itens.json";

        // Verifica se o arquivo existe
        List<ItensEsportivos> todosItens = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(json) ?? new List<ItensEsportivos>();
        }

        // Gera o próximo ID
        int novoId = todosItens.Count > 0 ? todosItens.Max(x => x.IdItem) + 1 : 1;

        // Cria o novo item
        var item = new ItensEsportivos
        {
            IdItem = novoId,
            NomeItem = nome,
            Disponivel = true
        };

        todosItens.Add(item);

        // Serializa a lista inteira
        string jsonNovo = JsonConvert.SerializeObject(todosItens, Formatting.Indented);

        File.WriteAllText(caminho, jsonNovo);

        Console.WriteLine("Item cadastrado com sucesso!");
    }

    public void MostrarTodosItens()
    {
        string caminho = "Files/Itens.json";
        if (!File.Exists(caminho))
        {
            Console.WriteLine("Nenhum item Cadastrado!");
        }
        string json = File.ReadAllText(caminho);

        var todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(json);
        if (todosItens == null || todosItens.Count == 0)
        {
            Console.WriteLine("Nenhum item cadastrado.");
            return;
        }

        foreach (var item in todosItens)
        {
            Console.WriteLine("-------------------------");
            Console.WriteLine($"ID: {item.IdItem}");
            Console.WriteLine($"Nome: {item.NomeItem}");
            Console.WriteLine($"Disponível: {(item.Disponivel ? "Sim" : "Não")}");
        }
        Console.WriteLine("-------------------------");
    }

    public void ExcluirItem(int id)
    {
        string caminho = "Files/Itens.json";

        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo não encontrado!");
            return;
        }

        string json = File.ReadAllText(caminho);

        var todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(json);

        if (todosItens == null)
        {
            Console.WriteLine("Nenhum item encontrado!");
            return;
        }

        var item = todosItens.FirstOrDefault(x => x.IdItem == id);

        if (item == null)
        {
            Console.WriteLine("ID não encontrado!");
            return;
        }

        todosItens.Remove(item);

        string jsonAtualizado = JsonConvert.SerializeObject(todosItens, Formatting.Indented);

        File.WriteAllText(caminho, jsonAtualizado);

        Console.WriteLine("Item excluído com sucesso!");
    }

    public void EditarItem(int id, string novoNome, string truefalse)
    {
        string caminho = "Files/Itens.json";

        // Verifica se o arquivo existe
        List<ItensEsportivos> todosItens = new();

        if (File.Exists(caminho))
        {
            string json = File.ReadAllText(caminho);

            todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(json) ?? new List<ItensEsportivos>();
        }

        var EncontrarId = todosItens.FirstOrDefault(x => x.IdItem == id);

        if (EncontrarId == null)
        {
            Console.WriteLine("ID não encontrado!");
            return;
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(novoNome))
            {
                EncontrarId.NomeItem = novoNome;
            }

            if (!string.IsNullOrWhiteSpace(truefalse))
            {
                if (truefalse == "s")
                {
                    EncontrarId.Disponivel = true;
                }
                else if (truefalse == "n")
                {
                    EncontrarId.Disponivel = false;
                }
                else
                {
                    Console.WriteLine("Opção inválida! Digite S ou N.");
                    return;
                }
            }

            // Salvar alterações no JSON
            string jsonAtualizado = JsonConvert.SerializeObject(todosItens, Formatting.Indented);

            File.WriteAllText(caminho, jsonAtualizado);

            Console.WriteLine("Item Atualizado com sucesso!");
        }


    }

    public int QuantosItens()
    {
        string caminho = "Files/Itens.json";
        string json = File.ReadAllText(caminho);
        var todosItens = JsonConvert.DeserializeObject<List<ItensEsportivos>>(json);

        int Qtd = todosItens.Count();

        return Qtd;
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

        Console.WriteLine("-------------------------");
        Console.WriteLine($"ID do Empréstimo: {emprestimo.IdEmprestimo}");
        Console.WriteLine($"ID do Usuário: {emprestimo.IdCliente}");
        Console.WriteLine($"Data empréstimo: {emprestimo.DataEmprestimo}");
        Console.WriteLine($"Data Devolução: {emprestimo.DataDevolucao}");
        string status = emprestimo.Alugado ? "Alugado" : "Disponível";
        Console.WriteLine($"ID do Usuário: {status}");
        Console.WriteLine("-------------------------");
    }






}