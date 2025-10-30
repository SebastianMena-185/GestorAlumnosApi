namespace GestorAlumnosApi.Models
{
    public class Usuario
    {
       
            public int Id { get; set; }
            public string Nombre { get; set; }
            public string Email { get; set; }
            public string Password { get; set; } // En la práctica se guarda encriptado (bcrypt)
            public string Rol { get; set; } = "User";
        
    }
}
