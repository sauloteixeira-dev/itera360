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

    public void RegistrarNovoAluguel(int idCliente, int idJogo, DateTime DataDevolucao)
    {

        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idJogo);


        if (jogo == null)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }

        if (jogo.DisponibilidadeJogo == false)
        {
            Console.WriteLine("Este jogo não está disponível para aluguel!");
            return;
        }

        var novoAluguel = new Alugueis
        {
            ClienteId = idCliente,
            JogosId = idJogo,
            DataAluguel = DateTime.Now,
            DataDevolucaoAluguel = DataDevolucao
        };

        jogo.DisponibilidadeJogo = false;


        _contexto.Alugueis.Add(novoAluguel);


        _contexto.SaveChanges();

        Console.WriteLine("Aluguel cadastrado com sucesso!");
    }



    public void MostrarJogosAlugados()
    {
        var jogosAlugados = _contexto.Alugueis
            .Include(a => a.Jogos)
            .Include(a => a.Clientes)
            .Where(a => !a.Jogos.DisponibilidadeJogo)
            .GroupBy(a => a.JogosId)
            .Select(g => g.OrderByDescending(a => a.AlugueisId).First())
            .ToList();

        if (jogosAlugados.Count == 0)
        {
            Console.WriteLine("Não existem jogos alugados!");
            return;
        }

        Console.WriteLine("Lista de jogos Alugados:");
        foreach (var aluguel in jogosAlugados)
        {
            Console.WriteLine($"Id Aluguel: {aluguel.AlugueisId} - Id Jogo: {aluguel.JogosId} - Nome: {aluguel.Jogos.NomeJogo} - Alugado em: {aluguel.DataAluguel:dd/MM/yyyy} - Previsão Devolução: {aluguel.DataDevolucaoAluguel:dd/MM/yyyy}");
        }
        Console.WriteLine("");
    }

    public void RegistrarDevolucao(int idAluguel)
    {
        var aluguel = _contexto.Alugueis
            .Include(a => a.Jogos)
            .FirstOrDefault(a => a.AlugueisId == idAluguel);

        if (aluguel == null)
        {
            Console.WriteLine("Aluguel não encontrado!");
            return;
        }

        if (aluguel.Jogos == null)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }

        if (aluguel.Jogos.DisponibilidadeJogo)
        {
            Console.WriteLine("Este jogo já foi devolvido e está disponível!");
            return;
        }

        
        var ultimoAluguelDoJogo = _contexto.Alugueis
            .Where(a => a.JogosId == aluguel.JogosId)
            .OrderByDescending(a => a.AlugueisId)
            .FirstOrDefault();

        if (ultimoAluguelDoJogo != null && ultimoAluguelDoJogo.AlugueisId != idAluguel)
        {
            Console.WriteLine("Este é um registro de aluguel antigo que já foi encerrado!");
            return;
        }

        aluguel.Jogos.DisponibilidadeJogo = true;
        aluguel.DataDevolucaoAluguel = DateTime.Now;

        _contexto.SaveChanges();

        Console.WriteLine("Jogo devolvido com sucesso!");
    }





    public int MostrarQuantidadeDeAlugueisDisponíveis()
    {
        var AlugueisDisponiveis = _contexto.Alugueis.Include(a => a.Jogos).Count();

        if (AlugueisDisponiveis > 0)
        {
            return AlugueisDisponiveis;
        }
        else
        {
            return 0;
        }
    }

    #region Relatórios


    public void MostrarJogosAlugadosAtrasados()
    {
        int dias = 365;
        var dataLimite = DateTime.Now.AddDays(-dias);

        var jogosAlugados = _contexto.Alugueis
            .Include(a => a.Jogos)
            .Where(a => a.Jogos.DisponibilidadeJogo == false && a.DataAluguel <= dataLimite)
            .OrderBy(a => a.DataAluguel)
            .ToList();

        if (jogosAlugados.Count == 0)
        {
            Console.WriteLine("Não existem jogos alugados atrasados!");
            return;
        }

        Console.WriteLine("Lista de jogos Alugados Atrasados:");
        foreach (var aluguel in jogosAlugados)
        {

            Console.WriteLine($"Id Aluguel: {aluguel.AlugueisId} - Id Jogo: {aluguel.JogosId} - Nome: {aluguel.Jogos.NomeJogo} - Alugado em: {aluguel.DataAluguel:dd/MM/yyyy}");
        }
        Console.WriteLine("");
    }




    #endregion
}