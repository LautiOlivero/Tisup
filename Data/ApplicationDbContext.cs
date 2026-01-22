using Microsoft.EntityFrameworkCore;
using Tisup.Models;

namespace Tisup.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<Estado> Estados { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Estado>().HasData(
                new Estado { Id = 1, Nombre = "Abierto" },
                new Estado { Id = 2, Nombre = "En Proceso" },
                new Estado { Id = 3, Nombre = "Cerrado" }
            );
        }
    }
}