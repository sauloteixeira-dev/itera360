using System.Collections.Generic;
using Newtonsoft.Json;

public class ChatRequest
{
    [JsonProperty("model")]
    public string Model { get; set; } = "";

    [JsonProperty("messages")]
    public List<Message> Messages { get; set; } = new();

    [JsonProperty("temperature")]
    public double Temperature { get; set; } = 0.5;

    // Limite da resposta. Nos modelos gpt-oss o raciocínio também consome esse limite.
    [JsonProperty("max_completion_tokens")]
    public int MaxTokens { get; set; } = 2048;
}
