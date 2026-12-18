public class Message
{
    public string role { get; set; }
    public string content { get; set; }

    public Message(string role, string content)
    {
        this.role = role;
        this.content = content;
    }
}
