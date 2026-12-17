using System.Collections.Generic;
using Newtonsoft.Json;

public class ChatResponse
{
    [JsonProperty("id")]
    public string Id { get; set; } = "";

    [JsonProperty("choices")]
    public List<Choice> Choices { get; set; } = new();

    [JsonProperty("usage")]
    public Usage? Usage { get; set; }
}

public class Choice
{
    [JsonProperty("message")]
    public Message? Message { get; set; }
}

public class Usage
{
    [JsonProperty("total_tokens")]
    public int TotalTokens { get; set; }
}
