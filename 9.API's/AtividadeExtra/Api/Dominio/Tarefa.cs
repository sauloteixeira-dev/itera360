public class Tarefa
{
    public int IdTarefa { get; set; }
    public string TituloTarefa { get; set; }
    public string DescricaoTarefa { get; set; }
    public bool ConcluidaTarefa { get; set; }
    public DateTime CriadaEmTarefa { get; set; }
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }

}