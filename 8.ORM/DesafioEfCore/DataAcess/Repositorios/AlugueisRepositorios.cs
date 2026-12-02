using System.Diagnostics;
using DataAcess;
using Dominio;
using Microsoft.EntityFrameworkCore;


public class AlugueisRepositorios
{
    private readonly Contexto _contexto;
    public AlugueisRepositorios(Contexto contexto)
    {
        _contexto = contexto;
    }

    //Chamadas no Banco de dados

    public void RegistrarNovoAluguel(int idCliente, int idJogo, DateTime dataAluguel, DateTime DataDevolucao)
    {
        // Busca o jogo pelo ID
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idJogo);

        // Verifica se o jogo existe e está disponível
        if (jogo == null)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }

        if (!jogo.DisponibilidadeJogo)
        {
            Console.WriteLine("Este jogo não está disponível para aluguel!");
            return;
        }

        // Altera a disponibilidade para false
        jogo.DisponibilidadeJogo = false;

        // Cria o novo aluguel
        var novoAluguel = new Alugueis
        {
            ClienteId = idCliente,
            JogosId = idJogo,
            DataAluguel = dataAluguel,
            DataDevolucaoAluguel = DataDevolucao
        };

        // Adiciona o aluguel
        _contexto.Alugueis.Add(novoAluguel);

        // Salva as alterações no banco
        _contexto.SaveChanges();

        Console.WriteLine("Aluguel cadastrado com sucesso!");
    }

    public void RegistrarDevolucao(int idAluguel)
    {
        // Busca o aluguel pelo ID
        var aluguel = _contexto.Alugueis.FirstOrDefault(a => a.AlugueisId == idAluguel);

        if (aluguel == null)
        {
            Console.WriteLine("Aluguel não encontrado!");
            return;
        }

        // Verifica se o aluguel já foi devolvido
        if (aluguel.DataDevolucaoAluguel != null)
        {
            Console.WriteLine("Este aluguel já foi devolvido!");
            return;
        }

        // Busca o jogo relacionado ao aluguel
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == aluguel.JogosId);

        if (jogo == null)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }

        // Atualiza a disponibilidade do jogo
        jogo.DisponibilidadeJogo = true;

        aluguel.DataDevolucaoAluguel = DateTime.Now;

        _contexto.SaveChanges();

        Console.WriteLine("Jogo devolvido com sucesso!");
    }


    public void MostrarJogosAlugados()
    {
        var jogosAlugados = _contexto.Alugueis
            .Include(a => a.Jogos)
            .Where(a => a.DataDevolucaoAluguel == null)
            .ToList();

        if (jogosAlugados.Count == 0)
        {
            Console.WriteLine("Não existem jogos alugados!");
            return;
        }

        foreach (var aluguel in jogosAlugados)
        {
            Console.WriteLine(
                $"Id Aluguel: {aluguel.AlugueisId} - " +
                $"Id Jogo: {aluguel.JogosId} - " +
                $"Nome: {aluguel.Jogos.NomeJogo} - " +
                $"Disponível: {aluguel.Jogos.DisponibilidadeJogo}"
            );
        }
    }
}