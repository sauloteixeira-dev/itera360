namespace ConsoleApp.Models;

public class Tarefa
{
    public int Id { get; set; }
    public string Titulo { get; set; } = "";
    public string Descricao { get; set; } = "";
    public bool Concluida { get; set; }
    public DateTime CriadaEm { get; set; }
    public int UsuarioId { get; set; }
}
