using System.ComponentModel.DataAnnotations;

namespace GestorAlumnosApi.DTO
{
    public class UsuarioLoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

    }
}
