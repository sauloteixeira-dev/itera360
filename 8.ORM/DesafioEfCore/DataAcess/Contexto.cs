using Microsoft.EntityFrameworkCore;
using Dominio;

namespace DataAcess;

public class Contexto : DbContext
{
    public DbSet<Alugueis> Alugueis { get; set; }
    public DbSet<Clientes> Clientes { get; set; }
    public DbSet<Jogos> Jogos { get; set; }


    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=DESKTOP-58UEHOH\\SQLEXPRESS;Database=DesafioEfCore_SauloT;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new AlugueisConfiguration());
        modelBuilder.ApplyConfiguration(new JogosConfigurations());
        modelBuilder.ApplyConfiguration(new ClientesConfigurations());
    }
}