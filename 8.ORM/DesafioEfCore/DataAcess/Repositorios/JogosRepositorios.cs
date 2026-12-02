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

    public void MostrarTodosJogosCadastrados()
    {
        var jogosCadastrados = _contexto.Jogos.ToList();
        Console.WriteLine("Jogos Cadastrados: \n");
        foreach (var jogos in jogosCadastrados)
        {
            Console.WriteLine($"Id: {jogos.JogoId} - Nome: {jogos.NomeJogo} - Genero: {jogos.GeneroJogo} - Plataforma: {jogos.PlataformaJogo} - Disponibilidade: {jogos.DisponibilidadeJogo}");
        }
    }
}