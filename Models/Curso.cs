namespace GestorAlumnosApi.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }

        // Relación 1:N con Alumno
        public List<Alumno> Alumnos { get; set; } = new();

        // Relación N:N con Profesor
        public List<CursoProfesor> CursoProfesores { get; set; } = new();
    }
}
