
using System.Net.Http.Json;
using System.Text.Json;
using ConsoleApp.Models;

namespace ConsoleApp.Services;

public class ApiService
{
    private readonly HttpClient _http;

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    public ApiService(HttpClient http)
    {
        _http = http;
    }

    // LISTAR USUÁRIOS
    public List<Usuario> ListarUsuarios()
    {
        var usuarios = _http.GetFromJsonAsync<List<Usuario>>(
            "usuarios", _jsonOptions).Result;

        if (usuarios == null)
        {
            return new List<Usuario>();
        }
        else
        {
            return usuarios;
        }
    }

    // LISTAR TAREFAS
    public List<Tarefa> ListarTarefas()
    {
        var tarefas = _http.GetFromJsonAsync<List<Tarefa>>(
            "tarefas", _jsonOptions).Result;

        if (tarefas == null)
        {
            return new List<Tarefa>();
        }
        else
        {
            return tarefas;
        }
    }

    // LISTAR TAREFAS DE UM USUÁRIO
    public List<Tarefa> ListarTarefasUsuario(int usuarioId)
    {
        var tarefas = _http.GetFromJsonAsync<List<Tarefa>>(
            $"usuarios/{usuarioId}/tarefas", _jsonOptions).Result;

        if (tarefas == null)
        {
            return new List<Tarefa>();
        }
        else
        {
            return tarefas;
        }
    }

    // CRIAR TAREFA
    public bool CriarTarefa(Tarefa tarefa)
    {
        var resposta = _http.PostAsJsonAsync("tarefas", tarefa).Result;

        if (resposta.IsSuccessStatusCode)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // CONCLUIR TAREFA
    public bool ConcluirTarefa(int id)
    {
        var resposta = _http.PutAsync(
            $"tarefas/{id}/concluir", null).Result;

        if (resposta.IsSuccessStatusCode)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
