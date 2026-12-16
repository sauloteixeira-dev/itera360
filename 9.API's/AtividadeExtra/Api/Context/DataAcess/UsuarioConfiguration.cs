using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Api.Dominio;

namespace DataAcess
{
    public class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("Usuários");
            builder.HasKey(u => u.Id);

            builder.Property(u => u.Id).HasColumnName("Id");
            builder.Property(u => u.Nome).HasColumnName("Nome");
            builder.Property(u => u.Email).HasColumnName("Email");

            builder.HasMany(u => u.Tarefas)
            .WithOne(t => t.Usuario)
            .HasForeignKey(t => t.UsuarioId);
            
        }
    }
}