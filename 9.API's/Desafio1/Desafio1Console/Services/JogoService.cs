using System.Net.Http.Json;
using System.Text.Json;
using Desafio1Console.Models;

namespace Desafio1Console.Services;

public class JogoService
{
    private readonly HttpClient _http;

    private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    };

    public JogoService(HttpClient http)
    {
        _http = http;
    }

    // 1. GET /api/jogos
    public List<Jogo> ListarJogos()
    {
        var jogos = _http.GetFromJsonAsync<List<Jogo>>("/api/jogos", _jsonOptions).Result;
        if (jogos == null)
        {
            return new List<Jogo>();
        }
        else
        {
            return jogos;
        }
    }

    // 2. GET /api/jogos/{id}
    public List<Jogo> JogoPeloId(int id)
    {
        var response = _http.GetAsync($"/api/jogos/{id}").Result;

        if (!response.IsSuccessStatusCode)
        {
            return new List<Jogo>();
        }

        var jogos = response.Content.ReadFromJsonAsync<List<Jogo>>(_jsonOptions).Result;
        if (jogos == null)
        {
            return new List<Jogo>();
        }
        else
        {
            return jogos;
        }
    }

    // 3. POST /api/jogos
    public bool AdicionarNovoJogo(Jogo jogo)
    {
        var response = _http.PostAsJsonAsync("/api/jogos", jogo).Result;
        return response.IsSuccessStatusCode;
    }

    // 4. PUT /api/jogos/{id}
    public bool AtualizarJogo(int id, Jogo jogo)
    {
        var response = _http.PutAsJsonAsync($"/api/jogos/{id}", jogo).Result;
        return response.IsSuccessStatusCode;
    }

    // 5. DELETE /api/jogos/{id}
    public bool DeletarJogo(int id)
    {
        var response = _http.DeleteAsync($"/api/jogos/{id}").Result;
        return response.IsSuccessStatusCode;
    }

    // 6. POST /api/jogos/{id}/alugar
    public bool AlugarJogo(int id)
    {
        var response = _http.PostAsJsonAsync($"/api/jogos/{id}/alugar", true).Result;
        return response.IsSuccessStatusCode;
    }

    // 7. POST /api/jogos/{id}/devolver
    public bool DevolverJogo(int id)
    {
        var response = _http.PostAsJsonAsync($"/api/jogos/{id}/devolver", false).Result;
        return response.IsSuccessStatusCode;
    }
}
