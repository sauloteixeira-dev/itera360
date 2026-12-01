namespace Dominio;

public class Jogos
{
    public int JogoId { get; set; }
    public string NomeJogo { get; set; }
    public string GeneroJogo { get; set; }
    public string PlataformaJogo { get; set; }
    public string DisponibilidadeJogo { get; set; }

    public ICollection<Alugueis> Alugueis { get; set; } = new List<Alugueis>();
}