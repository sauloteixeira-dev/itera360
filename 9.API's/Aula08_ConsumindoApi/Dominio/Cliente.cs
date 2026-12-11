namespace ConsumindoApi.Dominio
{
    //Representa um cliente no dominio de negócio
    public class Cliente
    {
        //identificador unico do cliente
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
    }
}