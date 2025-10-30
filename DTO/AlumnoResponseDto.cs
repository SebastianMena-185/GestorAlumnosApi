namespace GestorAlumnosApi.DTO
{
    public class AlumnoResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Nota { get; set; }

        public string CursoNombre { get; set; }
        public List<string> Profesores { get; set; }

    }
}
