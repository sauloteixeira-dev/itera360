using System.Collections.Generic;

public class ChatResponse
{
    public string id { get; set; } = "";
    public List<Choice> choices { get; set; } = new List<Choice>();
    public Usage usage { get; set; }
}

public class Choice
{
    public Message message { get; set; }
}

public class Usage
{
    public int prompt_tokens { get; set; }
    public int completion_tokens { get; set; }
    public int total_tokens { get; set; }
}
