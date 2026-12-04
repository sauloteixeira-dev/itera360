namespace Dominio;

public class Alugueis
{
    public int AlugueisId { get; set; }
    public DateTime DataAluguel { get; set; }
    public DateTime? DataDevolucaoAluguel { get; set; }
   


    //chave FK com clientesId
    public int ClienteId { get; set; }
    public Clientes Clientes { get; set; }
    //chave FK JOGOSId
    public int JogosId { get; set; }
    public Jogos Jogos { get; set; }
}