namespace Dominio;

using Newtonsoft.Json;
using System.IO;
using Newtonsoft.Json.Linq;

public class ItensEsportivos
{
    public int IdItem { get; set; }
    public string NomeItem { get; set; }
    public bool Disponivel { get; set; }

    public void AdicionarItens(string nome)
    {

    }

    public void MostrarTodosItens()
    {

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
        string caminho = "Files/Dados.json";
        string json = File.ReadAllText(caminho);
        JObject dados = JObject.Parse(json);
        JArray todosClientes = (JArray)dados["Clientes"];

        int Qtd = todosClientes.Count();

        return Qtd;
    }








}