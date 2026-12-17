using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class GroqService
{
    private const string Url = "https://api.groq.com/openai/v1/chat/completions";
    private const string Modelo = "openai/gpt-oss-20b";
    private readonly HttpClient _http = new();

    public GroqService(string apiKey)
    {
        _http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string> EnviarPerguntaAsync(List<Message> historico)
    {
        var requisicao = new ChatRequest { Model = Modelo, Messages = historico };
        string json = JsonConvert.SerializeObject(requisicao);
        using var corpo = new StringContent(json, Encoding.UTF8, "application/json");

        using HttpResponseMessage resposta = await _http.PostAsync(Url, corpo);
        string texto = await resposta.Content.ReadAsStringAsync();

        if (!resposta.IsSuccessStatusCode)
            throw new HttpRequestException($"Erro {(int)resposta.StatusCode}: {texto}");

        var dados = JsonConvert.DeserializeObject<ChatResponse>(texto);
        if (dados == null || dados.Choices.Count == 0)
            throw new HttpRequestException("A API respondeu sem nenhuma mensagem.");

        string? conteudo = dados.Choices[0].Message?.Content;
        if (string.IsNullOrWhiteSpace(conteudo))
            throw new HttpRequestException("Resposta vazia (limite de tokens atingido?).");

        return conteudo;
    }
}
