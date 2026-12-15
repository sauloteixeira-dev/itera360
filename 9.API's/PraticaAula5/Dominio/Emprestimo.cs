namespace Dominio;

public class Emprestimo
{
    public int IdEmprestimo { get; set; }

    public int IdItemEsportivo { get; set; }

    public string idUsuario { get; set; }

    public DateOnly DataEmprestimo { get; set; }

    public DateOnly DataDevolucao { get; set; }

    public bool Devolvido { get; set; }
}
