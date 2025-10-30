namespace GestorAlumnosApi.Models
{
    public class Alumno
    {
       
            public int Id { get; set; }            // identificador único
            public required string Nombre { get; set; }
            public required string Curso { get; set; }
            public decimal Nota { get; set; }      // ej 8.5
                                                   // Relación 1:N (cada alumno pertenece a un curso)
            public int? CursoId { get; set; }
            public Curso? CursoObj { get; set; }
    }
}
