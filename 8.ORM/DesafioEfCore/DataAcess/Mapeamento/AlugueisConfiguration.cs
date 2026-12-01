using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio;

namespace DataAcess;

public class AlugueisConfiguration : IEntityTypeConfiguration<Alugueis>
{
    public void Configure(EntityTypeBuilder<Alugueis> builder)
    {
        //Tabela Chave Primária

        builder.ToTable("Alugueis");
        builder.HasKey(a => a.AlugueisId);

        //Propriedades
        //Id Aluguel
        builder.Property(a => a.AlugueisId).HasColumnName("Alugueis Id");
        //Data Aluguel
        builder.Property(a => a.DataAluguel).HasColumnName("Data Aluguel");
        //Data Devolução
        builder.Property(a => a.DataDevolucaoAluguel).HasColumnName("Data Devolução");


        //Relacionamento Alugueis com Clientes
        builder.HasOne(a => a.Clientes).WithMany(c => c.Alugueis).HasForeignKey(a => a.ClienteId);

        //Relacionamento Alugueis com Jogos
        builder.HasOne(a => a.Jogos).WithMany(j => j.Alugueis).HasForeignKey(a => a.JogosId);


    }
}

