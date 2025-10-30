namespace GestorAlumnosApi.Models
{
    public class Profesor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Especialidad { get; set; }

        // Relación N:N con Curso
        public List<CursoProfesor> CursoProfesores { get; set; } = new();
    }
}
