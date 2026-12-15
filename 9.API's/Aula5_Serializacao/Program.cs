using System.IO;
using System.Xml.Schema;
using Dominio;
using Newtonsoft.Json;

class Program
{
    static void Main(string[] args)
    {
        //Caminho do Arquivo JSON
        string caminho = "Files/Clientes.json";
        try
        {
            if (File.Exists(caminho)) //esse qrquivo existe?
            {
                //se sim
                //LEIA
                var jsonCliente = File.ReadAllText(caminho); //Leia todo arquivo

                var cliente = JsonConvert.DeserializeObject<Cliente>(jsonCliente); //Convertendo de .JSON para .CS
                if (cliente == null)
                {
                    Console.WriteLine("O arquivo está vazio ou inválido!");
                }
                Console.WriteLine("Dados lidos do arquivo JSON");
                Console.WriteLine($"Nome: {cliente.Nome}");
                Console.WriteLine($"Idade: {cliente.Idade}");
            }
            else
            //SE NÃO EXISTIR
            {
                var novoCliente = new Cliente() //CRIE O ARQUIVO
                {
                    Nome = "Saulo",
                    Idade = 33,
                    Email = "saulo@gmail.com",
                };
                Directory.CreateDirectory(Path.GetDirectoryName(caminho));
                var jsonNovoCliente = JsonConvert.SerializeObject(novoCliente, Formatting.Indented); //CRIA O ARQUIVO JSON ORGANIZADO
                File.WriteAllText(caminho, jsonNovoCliente);
                Console.WriteLine("Arquivo criado com Sucesso!");
            }
        }
        catch (JsonException ex)
        {
            Console.WriteLine($"Erro no formato do JSON: {ex.Message}");
        }
        catch (UnauthorizedAccessException ex) // sem permissão na pasta/arquivo
        {
            Console.WriteLine($"Sem permissão para acessar o arquivo: {ex.Message}");
        }
        catch (IOException ex) // arquivo em uso, disco, caminho
        {
            Console.WriteLine($"Erro ao ler/gravar o arquivo: {ex.Message}");
        }
        catch (Exception ex) // qualquer outro erro inesperado
        {
            Console.WriteLine($"Erro inesperado: {ex.Message}");
        }
    }
    /*UTILIZE TRY CATCH*/
    //desafio na aula
}
