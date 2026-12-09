namespace Dominio;

public class DadosSistema
{
    public List<Clientes> Clientes { get; set; } = new();

    public List<ItensEsportivos> Itens { get; set; } = new();

    public List<Emprestimo> Emprestimos { get; set; } = new();
}
//CADASTRAR CLIENTES E CRIAR A LISTA DE DADOS CONJUNTA