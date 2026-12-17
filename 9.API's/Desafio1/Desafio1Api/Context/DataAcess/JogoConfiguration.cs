using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Desafio1Api.Dominio;

namespace DataAcess
{
    public class JogoConfiguration : IEntityTypeConfiguration<Jogo>
    {
        public void Configure(EntityTypeBuilder<Jogo> builder)
        {
            builder.ToTable("Jogos");
            builder.HasKey(j => j.Id);

            builder.Property(j => j.Id).HasColumnName("Id");
            builder.Property(j => j.Nome).HasColumnName("Nome");
            builder.Property(j => j.Alugado).HasColumnName("Alugado");
            
        }
    }
}