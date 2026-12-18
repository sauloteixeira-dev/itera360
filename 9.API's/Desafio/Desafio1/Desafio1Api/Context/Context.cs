
using DataAcess;
using Desafio1Api.Dominio;
using Microsoft.EntityFrameworkCore;

namespace Desafio1Api.Data
{
    public class Context : DbContext
    {
        public Context() { } 

        public Context(DbContextOptions<Context> options)
          : base(options) { }

        public DbSet<Jogo> Jogos { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                   "Server=DESKTOP-58UEHOH\\SQLEXPRESS;Database=Desafio1Extra;Trusted_Connection=True;TrustServerCertificate=True;"

            );
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new JogoConfiguration());

        }


    }
}