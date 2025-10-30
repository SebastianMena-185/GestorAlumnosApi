namespace GestorAlumnosApi.Models
{
    public class CursoProfesor
    {
        public int CursoId { get; set; }
        public Curso Curso { get; set; }

        public int ProfesorId { get; set; }
        public Profesor Profesor { get; set; }
    }
}
