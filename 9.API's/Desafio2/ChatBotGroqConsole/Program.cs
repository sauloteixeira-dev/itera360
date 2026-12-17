using System;
using System.Collections.Generic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

string? apiKey = Environment.GetEnvironmentVariable("GROQ_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Defina a variável de ambiente GROQ_API_KEY.");
    return;
}

Console.WriteLine("Escolha o assistente:");
Console.WriteLine("1 - Português (geral)");
Console.WriteLine("2 - Programação");
Console.WriteLine("3 - Inglês");
Console.WriteLine("4 - Organização pessoal");
Console.WriteLine("5 - Videogames");
Console.Write("Opção: ");

string instrucao = Console.ReadLine()?.Trim() switch
{
    "2" => "Você é um assistente de programação para iniciantes. Explique de forma simples, com exemplos.",
    "3" => "Você ajuda no aprendizado de inglês: vocabulário, frases básicas e gramática. Explique em português.",
    "4" => "Você ajuda a organizar o dia a dia, com listas de tarefas e horários.",
    "5" => "Você informa sobre jogos, consoles, lançamentos e recomendações de videogames.",
    _ => "Você é um assistente amigável que responde em português com clareza e objetividade."
};

var historico = new List<Message> { new("system", instrucao) };
var servico = new GroqService(apiKey);

Console.WriteLine("\nDigite sua pergunta (ou \"sair\").");

while (true)
{
    Console.Write("\nVocê: ");
    string? entrada = Console.ReadLine()?.Trim();

    if (entrada == null || entrada.Equals("sair", StringComparison.OrdinalIgnoreCase))
        break;
    if (entrada.Length == 0)
        continue;

    historico.Add(new Message("user", entrada));

    try
    {
        string resposta = await servico.EnviarPerguntaAsync(historico);
        historico.Add(new Message("assistant", resposta));
        Console.WriteLine($"\nIA: {resposta}");
    }
    catch (Exception erro)
    {
        historico.RemoveAt(historico.Count - 1); // não guarda pergunta sem resposta
        Console.WriteLine($"Falha: {erro.Message}");
    }
}
