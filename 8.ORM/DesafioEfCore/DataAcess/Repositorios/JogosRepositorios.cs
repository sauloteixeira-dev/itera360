using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

using DataAcess;
using Dominio;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Headers;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.EntityFrameworkCore.Storage;

public class JogosRepositorios
{
    private readonly Contexto _contexto;
    public JogosRepositorios(Contexto contexto)
    {
        _contexto = contexto;
    }

    //Chamadas no Banco de dados

    public void CadastrarNovoJogo(string nome, string genero, string plataforma, string disponibilidade)
    {
        var novoJogo = new Jogos
        {
            NomeJogo = nome,
            GeneroJogo = genero,
            PlataformaJogo = plataforma,
            DisponibilidadeJogo = disponibilidade

        };
        _contexto.Jogos.Add(novoJogo);
        _contexto.SaveChanges();
        Console.WriteLine($"Jogo cadastrado com Sucesso!");
    }

    public void EditarJogoExistente(int idGame, string novoNome, string novoGenero, string novoPlataforma, string novaDisp)
    {
        var jogo = _contexto.Jogos.FirstOrDefault(j => j.JogoId == idGame);
        if (jogo != null)
        {
            Console.WriteLine("----------------------------");
            if (novoNome != string.Empty)
            {
                jogo.NomeJogo = novoNome;
                Console.WriteLine($"Nome Alterado com Sucesso!");
                _contexto.SaveChanges();
            }
            if (novoGenero != string.Empty)
            {
                jogo.GeneroJogo = novoGenero;
                Console.WriteLine($"Genero Alterado com Sucesso!");
                _contexto.SaveChanges();
            }
            if (novoPlataforma != string.Empty)
            {
                jogo.PlataformaJogo = novoPlataforma;
                Console.WriteLine($"Plataforma Alterada com Sucesso! ");
                _contexto.SaveChanges();
            }
            if (novaDisp != string.Empty)
            {
                jogo.DisponibilidadeJogo = novaDisp;
                Console.WriteLine($"Disponibilidade Alterada com Sucesso! ");
                _contexto.SaveChanges();
            }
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
            Console.WriteLine("Jogo encontrado: ");
            Console.WriteLine($"Id: {jogo.JogoId} - Nome: {jogo.NomeJogo} - Genero: {jogo.GeneroJogo} - Plataforma: {jogo.PlataformaJogo} - Disponibilidade: {jogo.DisponibilidadeJogo}");
            return 2;
        }
    }

    //criar função para mostrar todos os jogos e inserir quando o usuário quiser excluir os jogos ... mostrando ID NOME ETC!


    //Continuar a partir de Cadastro de clientes!
}