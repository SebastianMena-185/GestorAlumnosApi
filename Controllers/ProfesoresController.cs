using GestorAlumnosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorAlumnosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProfesoresController : ControllerBase
    {

        private readonly AlumnosDbContext _context;
        public ProfesoresController(AlumnosDbContext context)
        {
            _context = context;
        }

 


        [HttpGet("con-cursos")]
        public async Task<ActionResult<IEnumerable<object>>> GetProfesoresConCusos()
        {
            var profes = await _context.Profesores
                .Include(c => c.CursoProfesores)
                    .ThenInclude(cp => cp.Curso)
                .Select(c => new
                {
                    Profesores = c.Nombre,
                    curso = c.CursoProfesores.Select(cp => cp.Curso.Nombre).ToList()
                })
                .ToListAsync();
            return Ok(profes);
        }
    }
}
