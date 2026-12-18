using System.Collections.Generic;

public class ChatRequest
{
    public string model { get; set; } = "";
    public List<Message> messages { get; set; } = new List<Message>();
    public double temperature { get; set; }
    public int max_tokens { get; set; }
}
