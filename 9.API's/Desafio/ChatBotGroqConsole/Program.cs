using System;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {

        string apiKey = ""; //digite sua api aqui



        Console.WriteLine();
        Console.WriteLine("========== Bem vindo ao ChatGroq ==========");
        Console.WriteLine("Escolha o tipo de assistente:");
        Console.WriteLine("1 - Português (geral)");
        Console.WriteLine("2 - Programação");
        Console.WriteLine("3 - Inglês");
        Console.WriteLine("4 - Organização Pessoal");
        Console.WriteLine("5 - Videogames\n");
        
        string opcao = Console.ReadLine();

        string instrucao;

        if (opcao == "1")
        {
            instrucao = "Você é um assistente amigável que responde perguntas gerais em português, com clareza e objetividade.";
        }
        else if (opcao == "2")
        {
            instrucao = "Você é um assistente técnico para iniciantes, que explica conceitos de programação de forma simples e com exemplos. Responda em português.";
        }
        else if (opcao == "3")
        {
            instrucao = "Você é um assistente que ajuda no aprendizado de inglês, com foco em vocabulário, frases básicas e gramática. Explique em português.";
        }
        else if (opcao == "4")
        {
            instrucao = "Você é um assistente que ajuda a planejar tarefas do dia a dia, criar listas de afazeres e organizar horários. Responda em português.";
        }
        else if (opcao == "5")
        {
            instrucao = "Você é um assistente que informa sobre jogos, consoles, lançamentos e recomendações de videogames. Responda em português.";
        }
        else
        {
            Console.WriteLine("Opção inválida. Encerrando.");
            return;
        }

        GroqService servico = new GroqService(apiKey.Trim());
        List<Message> historico = new List<Message>();
        historico.Add(new Message("system", instrucao));

        Console.WriteLine();
        Console.WriteLine("Digite sua pergunta (ou \"sair\" para encerrar).");

        while (true)
        {
            Console.Write("\nVocê: ");
            string entrada = Console.ReadLine();

            if (entrada == null || entrada.Trim().ToLower() == "sair")
            {
                break;
            }
            else if (entrada.Trim() == "")
            {
                continue;
            }

            historico.Add(new Message("user", entrada));

            try
            {
                string resposta = await servico.EnviarAsync(historico);
                Console.WriteLine("IA: " + resposta);
                historico.Add(new Message("assistant", resposta));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                historico.RemoveAt(historico.Count - 1);
            }
        }
    }
}