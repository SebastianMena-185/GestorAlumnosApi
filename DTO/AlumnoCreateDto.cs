using System.ComponentModel.DataAnnotations;

namespace GestorAlumnosApi.DTOs
{
    public class AlumnoCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(50, ErrorMessage = "El nombre no puede tener más de 50 caracteres.")]
        public string Nombre { get; set; }

        [Range(1, 10, ErrorMessage = "La nota debe estar entre 1 y 10.")]
        public decimal Nota { get; set; }

        // Puede venir null si todavía no lo asignan a curso
        public int? CursoId { get; set; }
    }
}