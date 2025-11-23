
using desafio2.Models;
using Microsoft.EntityFrameworkCore;

namespace ColegioSanJose.Data
{
    public class ColegioContext : DbContext
    {
        public ColegioContext(DbContextOptions<ColegioContext> options) : base(options) { }

        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Materia> Materias { get; set; }
        public DbSet<Expediente> Expedientes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Materia>()
                .HasIndex(m => m.Codigo)
                .IsUnique();

            modelBuilder.Entity<Expediente>()
                .HasIndex(e => new { e.IdAlumno, e.IdMateria })
                .IsUnique();

            modelBuilder.Entity<Expediente>()
                .HasOne(e => e.Alumno)
                .WithMany(a => a.Expedientes)
                .HasForeignKey(e => e.IdAlumno);

            modelBuilder.Entity<Expediente>()
                .HasOne(e => e.Materia)
                .WithMany(m => m.Expedientes)
                .HasForeignKey(e => e.IdMateria);
        }
    }
}
