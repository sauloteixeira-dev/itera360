namespace Dominio;

public class Clientes
{
    public int ClientesId { get; set; }
    public string NomeClientes { get; set; }
    public string EmailClientes { get; set; }
    public string TelefoneClientes { get; set; }


    // public int AlugueisId { get; set; }
    // public Alugueis Alugueis { get; set; }
    public ICollection<Alugueis> Alugueis { get; set; } = new List<Alugueis>();
}