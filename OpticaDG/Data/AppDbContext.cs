using Microsoft.EntityFrameworkCore;
using OpticaDG.Models;

namespace OpticaDG.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Tablas
        public DbSet<Cita> Citas { get; set; }

        // Si agregas más módulos, aquí agregas DbSet<OtroModelo>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // reglas, índices, seed data opcional
        }
    }
}
