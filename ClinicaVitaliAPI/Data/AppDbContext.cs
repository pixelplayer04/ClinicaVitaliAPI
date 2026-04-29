using Microsoft.EntityFrameworkCore;
using ClinicaVitaliAPI.Models;

namespace ClinicaVitaliAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones) { }

        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<CitaMedica> CitasMedicas { get; set; }
        public DbSet<HistorialClinico> HistorialesClinicos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // acá le digo a EF que la cedula del paciente debe ser única
            modelBuilder.Entity<Paciente>()
                .HasIndex(p => p.cedula)
                .IsUnique();

            modelBuilder.Entity<Medico>()
                .HasIndex(m => m.cedulaProfesional)
                .IsUnique();
        }
    }
}