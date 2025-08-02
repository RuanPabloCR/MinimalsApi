using Microsoft.EntityFrameworkCore;
using MinimalsApi.Dominio.Entidades;

namespace MinimalsApi.Infraestrutura
{
    public class AppDbContext : DbContext
    {
        public DbSet<Admin> Admins { get; set; } = default!;
        public DbSet<Veiculo> Veiculos { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    Id = 1,
                    Email = "administrador@teste.com",
                    Password = "123456",
                    Perfil = "Adm"
                }
            );
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

    }
}
