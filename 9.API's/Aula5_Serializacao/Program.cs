using Dominio;
using Newtonsoft.Json;
using System.IO;
using System.Xml.Schema;

class Program
{
    static void Main(string[] args)
    {
        //Caminho do Arquivo JSON
        string caminho = "Files/Clientes.json";
        if (File.Exists(caminho))//esse qrquivo existe?
        {
            //se sim
            //LEIA
            var jsonCliente = File.ReadAllText(caminho); //Leia todo arquivo

            var cliente = JsonConvert.DeserializeObject<Cliente>(jsonCliente); //Convertendo de .CS para .JSON

            Console.WriteLine("Dados lidos do arquivo JSON");
            Console.WriteLine($"Nome: {cliente.Nome}");
            Console.WriteLine($"Idade: {cliente.Idade}");
        }
        else
        {
            var novoCliente = new Cliente()
            {
                Nome = "Saulo",
                Idade = 33,
                Email = "saulo@gmail.com"
            };
            var jsonNovoCliente = JsonConvert.SerializeObject(novoCliente, Formatting.Indented);
            File.WriteAllText(caminho, jsonNovoCliente);
            Console.WriteLine("Arquivo criado com Sucesso!");
        }

    }
    /*UTILIZE TRY CATCH*/
    //desafio na aula
}