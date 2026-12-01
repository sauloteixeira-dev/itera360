using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio;

namespace DataAcess;

public class ClientesConfigurations : IEntityTypeConfiguration<Clientes>
{
    public void Configure(EntityTypeBuilder<Clientes> builder)
    {
        //Tabela Chave Primária

        builder.ToTable("Clientes");
        builder.HasKey(c => c.ClientesId);

        //Propriedades
        //Id cliente
        builder.Property(c => c.ClientesId).HasColumnName("Cliente Id");
        //Nome Cliente
        builder.Property(c => c.NomeClientes).HasColumnName("Nome Cliente");
        //Email
        builder.Property(c => c.EmailClientes).HasColumnName("Email Cliente");
        //Telefone
        builder.Property(c => c.TelefoneClientes).HasColumnName("Telefone Cliente");






    }
}

