using DataAcess;
using Dominio;
using Microsoft.EntityFrameworkCore;


public class JogosRepositorios
{
    private readonly Contexto _contexto;
    public JogosRepositorios(Contexto contexto)
    {
        _contexto = contexto;
    }

    //Chamadas no Banco de dados

    public void CadastrarNovoJogo(string nome, string genero, string plataforma)
    {
        var novoJogo = new Jogos
        {
            NomeJogo = nome,
            GeneroJogo = genero,
            PlataformaJogo = plataforma,
            DisponibilidadeJogo = true

        };

        _contexto.Jogos.Add(novoJogo);
        _contexto.SaveChanges();
        Console.WriteLine($"Jogo cadastrado com Sucesso!");
    }

    public void EditarJogoExistente(int idGame, string novoNome, string novoGenero, string novoPlataforma)
    {
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idGame);
        if (jogo != null)
        {
            Console.WriteLine("----------------------------");
            if (novoNome != string.Empty)
            {
                jogo.NomeJogo = novoNome;
                Console.WriteLine($"Nome Alterado com Sucesso!");
            }
            if (novoGenero != string.Empty)
            {
                jogo.GeneroJogo = novoGenero;
                Console.WriteLine($"Genero Alterado com Sucesso!");

            }
            if (novoPlataforma != string.Empty)
            {
                jogo.PlataformaJogo = novoPlataforma;
                Console.WriteLine($"Plataforma Alterada com Sucesso! ");

            }
            _contexto.SaveChanges();
        }
        else
        {
            Console.WriteLine("Jogo não encontrado!");
        }
    }

    //removerJogo
    public void ExcluirJogo(int idGame)
    {
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idGame);
        if (jogo == default)
        {
            Console.WriteLine("Jogo não encontrado!");
            return;
        }
        _contexto.Jogos.Remove(jogo);

        Console.WriteLine($"Jogo removido com Sucesso!");
        _contexto.SaveChanges();

    }

    //buscar pelo ID
    public int BuscaPeloId(int idgame)
    {
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idgame);
        if (jogo == default)
        {
            Console.WriteLine("Jogo não encontrado");
            return 1;
        }
        else
        {
            return 2;
        }
    }
    #region Relatorios
    public void OsDezMaisAlugados()
    {


        var jogosMaisAlugados = _contexto.Alugueis.Take(10)
        .GroupBy(a => new { a.JogosId, a.Jogos.NomeJogo })
        .Select(grupo => new
        {
            JogoId = grupo.Key.JogosId,
            NomeDoJogo = grupo.Key.NomeJogo,
            TotalAlugueis = grupo.Count()
        })
        .OrderByDescending(x => x.TotalAlugueis)
        .ToList();

        Console.WriteLine("--- 10 Jogos Mais Alugados\n");
        int posicao = 1;
        foreach (var jogos in jogosMaisAlugados)
        {
            Console.WriteLine($"{posicao}. Nome: {jogos.NomeDoJogo} - {jogos.TotalAlugueis}");
            posicao++;
        }
        Console.WriteLine("");
    }


    public void MostrarJogosDisponiveisParaAluguel()
    {
        var jogosCadastrados = _contexto.Jogos
        .Where(j => j.DisponibilidadeJogo == true)
        .ToList();

        Console.WriteLine("Jogos Disponíveis para Aluguel: \n");
        foreach (var jogos in jogosCadastrados)
        {
            string status = jogos.DisponibilidadeJogo ? "Disponível" : "Alugado";
            Console.WriteLine($"Id: {jogos.JogoId} - Nome: {jogos.NomeJogo} - Genero: {jogos.GeneroJogo} - Plataforma: {jogos.PlataformaJogo} - Disponibilidade: {status}");
        }
        Console.WriteLine("");
    }

    public void TodosJogos()
    {
        var todosJogosCadastrados = _contexto.Jogos.ToList();

        if (todosJogosCadastrados.Count == 0)
        {
            Console.WriteLine("Não existem jogos cadastrados!");
            return;
        }

        Console.WriteLine("Lista de todos os jogos cadastrados:");
        foreach (var jogo in todosJogosCadastrados)
        {
            string status = jogo.DisponibilidadeJogo ? "Disponível" : "Alugado";
            Console.WriteLine($"Id: {jogo.JogoId} - Nome: {jogo.NomeJogo} - Status: {status}");
        }
        Console.WriteLine();
    }






    #endregion






}