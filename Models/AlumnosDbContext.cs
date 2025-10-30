
using GestorAlumnosApi.Models;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;

namespace GestorAlumnosApi.Models
{
    public class AlumnosDbContext : DbContext
    {
        public AlumnosDbContext(DbContextOptions<AlumnosDbContext> options)
        : base(options)
        {
        }

        // Cada DbSet representa una tabla
        public DbSet<Alumno> Alumnos { get; set; }
        public DbSet<Curso> Cursos { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<CursoProfesor> CursoProfesores { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Clave compuesta para la relación N:N
            modelBuilder.Entity<CursoProfesor>()
                .HasKey(cp => new { cp.CursoId, cp.ProfesorId });

            modelBuilder.Entity<CursoProfesor>()
                .HasOne(cp => cp.Curso)
                .WithMany(c => c.CursoProfesores)
                .HasForeignKey(cp => cp.CursoId);

            modelBuilder.Entity<CursoProfesor>()
                .HasOne(cp => cp.Profesor)
                .WithMany(p => p.CursoProfesores)
                .HasForeignKey(cp => cp.ProfesorId); 
            
            modelBuilder.Entity<Curso>().HasData(
            new Curso { Id = 1, Nombre = "Programación I" },
            new Curso { Id = 2, Nombre = "Matemática Aplicada" }
        );            
   
            //inicalizar valores falsos para pruebas,

            //dotnet ef migrations add SeedData
            //dotnet ef database update
        }




    }
}
