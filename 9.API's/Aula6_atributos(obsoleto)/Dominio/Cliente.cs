public class Cliente
{
    public int Id { get; set; }
    public string Nome { get; set; }
    public string Email { get; set; }
    public string Telefone { get; set; }
    public List<Pedido> Pedidos { get; set; }

    public Cliente()
    {
        Pedidos = new List<Pedido>();
    }
    [Obsolete("Esse Método é obsoleto -- deve escrever algo aqui!")]
    public void AdicionarPedido(Pedido pedido)
    {
        Pedidos.Add(pedido);
    }
}