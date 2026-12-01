using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Dominio;

namespace DataAcess;

public class JogosConfigurations : IEntityTypeConfiguration<Jogos>
{
    public void Configure(EntityTypeBuilder<Jogos> builder)
    {
        //Tabela Chave Primária

        builder.ToTable("Jogos");
        builder.HasKey(j => j.JogoId); //chave primária

        //Propriedades
        //Id
        builder.Property(j => j.JogoId).HasColumnName("Jogo Id");
        //Nome Jogo
        builder.Property(j => j.NomeJogo).HasColumnName("Nome do Jogo");
        //Genero do jogo
        builder.Property(j => j.GeneroJogo).HasColumnName("Gênero do Jogo");
        //Plataforma
        builder.Property(j => j.PlataformaJogo).HasColumnName("Plataforma do Jogo");
        //Disponibilidade
        builder.Property(j => j.DisponibilidadeJogo).HasColumnName("Disponibilidade do Jogo");




    }
}

