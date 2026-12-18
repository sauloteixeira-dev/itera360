using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

public class GroqService
{
    private readonly HttpClient _httpClient;
    private const string Endpoint = "https://api.groq.com/openai/v1/chat/completions";

    public GroqService(string apiKey)
    {
        _httpClient = new HttpClient();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");
    }

    public async Task<string> EnviarAsync(List<Message> mensagens)
    {
        ChatRequest request = new ChatRequest();
        request.model = "openai/gpt-oss-20b";
        request.messages = mensagens;
        request.temperature = 0.7;
        request.max_tokens = 300;

        string json = JsonConvert.SerializeObject(request);
        StringContent corpo = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage resposta = await _httpClient.PostAsync(Endpoint, corpo);
        string texto = await resposta.Content.ReadAsStringAsync();

        if (resposta.IsSuccessStatusCode)
        {
            ChatResponse dados = JsonConvert.DeserializeObject<ChatResponse>(texto);

            if (dados != null && dados.choices.Count > 0)
            {
                return dados.choices[0].message.content;
            }
            else
            {
                throw new Exception("A API não retornou resposta.");
            }
        }
        else
        {
            throw new Exception("Erro " + (int)resposta.StatusCode + ": " + texto);
        }
    }
}