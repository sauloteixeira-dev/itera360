namespace Dominio;
using System.IO;

public class InicializarSistema
{
    public void CriarArquivos()
    {
        // Cria a pasta Files caso não exista
        string pasta = "Files";

        if (!Directory.Exists(pasta))
        {
            Directory.CreateDirectory(pasta);
        }

        // Cria o arquivo Emprestimos.json caso não exista
        string caminhoEmp = "Files/Emprestimos.json";

        if (!File.Exists(caminhoEmp))
        {
            File.WriteAllText(caminhoEmp, "[]");
        }

        // Cria o arquivo Itens.json caso não exista
        string caminhoItens = "Files/Itens.json";

        if (!File.Exists(caminhoItens))
        {
            File.WriteAllText(caminhoItens, "[]");
        }

        Console.WriteLine("Arquivos do sistema verificados!");
    }
}