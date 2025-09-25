using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Padre> Padres { get; set; }
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<NivelEducativo> NivelesEducativos { get; set; }
        public DbSet<Evento> Eventos { get; set; }
        public DbSet<Asistencia> Asistencias { get; set; }
        public DbSet<RelPadreAlumno> RelPadreAlumnos { get; set; }
        public DbSet<HistorialNivel> HistorialNiveles { get; set; }
        public DbSet<BitacoraSesion> BitacoraSesiones { get; set; }
        public DbSet<BitacoraConsulta> BitacoraConsultas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar nombres de tablas
            modelBuilder.Entity<Usuario>().ToTable("usuarios");
            modelBuilder.Entity<Padre>().ToTable("padres");
            modelBuilder.Entity<Alumno>().ToTable("alumnos");
            modelBuilder.Entity<NivelEducativo>().ToTable("niveleseducativos");
            modelBuilder.Entity<Evento>().ToTable("eventos");
            modelBuilder.Entity<Asistencia>().ToTable("asistencias");
            modelBuilder.Entity<RelPadreAlumno>().ToTable("relpadresalumnos");
            modelBuilder.Entity<HistorialNivel>().ToTable("historialniveles");
            modelBuilder.Entity<BitacoraSesion>().ToTable("bitacorasesiones");
            modelBuilder.Entity<BitacoraConsulta>().ToTable("bitacoraconsultas");

            // Configurar relaciones
            modelBuilder.Entity<Alumno>()
                .HasOne(a => a.NivelActual)
                .WithMany(n => n.Alumnos)
                .HasForeignKey(a => a.IdNivelActual)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Asistencia>()
                .HasOne(a => a.Evento)
                .WithMany(e => e.Asistencias)
                .HasForeignKey(a => a.IdEvento)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Asistencia>()
                .HasOne(a => a.Padre)
                .WithMany(p => p.Asistencias)
                .HasForeignKey(a => a.IdPadre)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Asistencia>()
                .HasOne(a => a.Alumno)
                .WithMany(a => a.Asistencias)
                .HasForeignKey(a => a.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RelPadreAlumno>()
                .HasOne(r => r.Padre)
                .WithMany(p => p.RelPadreAlumnos)
                .HasForeignKey(r => r.IdPadre)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RelPadreAlumno>()
                .HasOne(r => r.Alumno)
                .WithMany(a => a.RelPadreAlumnos)
                .HasForeignKey(r => r.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HistorialNivel>()
                .HasOne(h => h.Alumno)
                .WithMany(a => a.HistorialNiveles)
                .HasForeignKey(h => h.IdAlumno)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HistorialNivel>()
                .HasOne(h => h.Nivel)
                .WithMany(n => n.HistorialNiveles)
                .HasForeignKey(h => h.IdNivel)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BitacoraSesion>()
                .HasOne(b => b.Usuario)
                .WithMany(u => u.BitacoraSesiones)
                .HasForeignKey(b => b.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<BitacoraConsulta>()
                .HasOne(b => b.Usuario)
                .WithMany(u => u.BitacoraConsultas)
                .HasForeignKey(b => b.IdUsuario)
                .OnDelete(DeleteBehavior.Cascade);

            // Configurar índices únicos
            modelBuilder.Entity<Asistencia>()
                .HasIndex(a => new { a.IdEvento, a.IdPadre, a.IdAlumno })
                .IsUnique();

            modelBuilder.Entity<RelPadreAlumno>()
                .HasIndex(r => new { r.IdPadre, r.IdAlumno })
                .IsUnique();

            modelBuilder.Entity<HistorialNivel>()
                .HasIndex(h => new { h.IdAlumno, h.IdNivel, h.AñoLectivo })
                .IsUnique();

            modelBuilder.Entity<NivelEducativo>()
                .HasIndex(n => new { n.NombreNivel, n.Seccion, n.AñoLectivo })
                .IsUnique();
        }
    }
}
