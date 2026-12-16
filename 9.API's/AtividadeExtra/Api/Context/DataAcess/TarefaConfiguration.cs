using Api.Dominio;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAcess
{
    public class TarefaConfiguration : IEntityTypeConfiguration<Tarefa>
    {
        public void Configure(EntityTypeBuilder<Tarefa> builder)
        {
            builder.ToTable("Tarefas");
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Id).HasColumnName("Id");
            builder.Property(t => t.Titulo).HasColumnName("Titulo");
            builder.Property(t => t.Descricao).HasColumnName("Descricao");
            builder.Property(t => t.Concluida).HasColumnName("Concluida");
            builder.Property(t => t.CriadaEm).HasColumnName("CriadaEm");
            builder.Property(t => t.UsuarioId).HasColumnName("UsuarioId");

            builder.HasOne(t => t.Usuario)
                   .WithMany(u => u.Tarefas)
                   .HasForeignKey(t => t.UsuarioId);
        }

    }
}
