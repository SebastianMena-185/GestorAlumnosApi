using GestorAlumnosApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestorAlumnosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController: ControllerBase
    {

        private readonly AlumnosDbContext _context;
        public CursosController(AlumnosDbContext context)
        {
            _context = context;
        }

        [HttpGet("cursos")]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos() =>
        await _context.Cursos.Include(c => c.Alumnos).ToListAsync();

        [HttpPost("cursos")]
        public async Task<ActionResult<Curso>> PostCurso(Curso curso)
        {
            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCursos), new { id = curso.Id }, curso);
        }

        // GET: api/cursos/con-profesores
        [HttpGet("con-profesores")]
        public async Task<ActionResult<IEnumerable<object>>> GetCursosConProfesores()
        {
            var cursos = await _context.Cursos
                .Include(c => c.CursoProfesores)
                    .ThenInclude(cp => cp.Profesor)
                .Select(c => new
                {
                    Curso = c.Nombre,
                    Profesores = c.CursoProfesores.Select(cp => cp.Profesor.Nombre).ToList()
                })
                .ToListAsync();

            return Ok(cursos);
        }
    }
}
