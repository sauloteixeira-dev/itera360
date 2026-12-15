public class Usuario
{
    public int IdUsuario { get; set; }
    public string NomeUsuario { get; set; }
    public string EmailUsuario { get; set; }
    public List<Tarefa> Tarefa { get; set; } = new List<Tarefa>();

}