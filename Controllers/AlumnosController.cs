using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestorAlumnosApi.Models;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using GestorAlumnosApi.DTO;
using GestorAlumnosApi.DTOs;


namespace GestorAlumnosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AlumnosController : ControllerBase
    {
        private readonly AlumnosDbContext _context;
        private readonly IMapper _mapper;
        // El contexto llega inyectado gracias a AddDbContext
        public AlumnosController(AlumnosDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // GET: api/alumnos
        //[Authorize]
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<AlumnoResponseDto>>> GetAlumnos()
        //{
        //    var alumnos = await _context.Alumnos
        //        .Include(a => a.CursoObj)
        //            .ThenInclude(c => c.CursoProfesores)
        //                .ThenInclude(cp => cp.Profesor)
        //        .ProjectTo<AlumnoResponseDto>(_mapper.ConfigurationProvider) // magia
        //        .ToListAsync();

        //    return Ok(alumnos);
        //}
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlumnoResponseDto>>> GetAlumnos(
        int page = 1,
        int pageSize = 10,
        string? sortBy = null,
        string? order = "asc",
        decimal? minNota = null,
        int? cursoId = null
)
        {
            var query = _context.Alumnos
                .Include(a => a.CursoObj)
                    .ThenInclude(c => c.CursoProfesores)
                        .ThenInclude(cp => cp.Profesor)
                .AsQueryable();

            // 🔹 Filtros
            if (minNota.HasValue)
                query = query.Where(a => a.Nota >= minNota.Value);

            if (cursoId.HasValue)
                query = query.Where(a => a.CursoId == cursoId.Value);

            // 🔹 Orden dinámico
            if (!string.IsNullOrEmpty(sortBy))
            {
                bool asc = order?.ToLower() != "desc";
                query = sortBy.ToLower() switch
                {
                    "nombre" => asc ? query.OrderBy(a => a.Nombre) : query.OrderByDescending(a => a.Nombre),
                    "nota" => asc ? query.OrderBy(a => a.Nota) : query.OrderByDescending(a => a.Nota),
                    _ => query
                };
            }

            // 🔹 Total para metadata
            var totalItems = await query.CountAsync();




            // 🔹 Paginación
            var alumnos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ProjectTo<AlumnoResponseDto>(_mapper.ConfigurationProvider)
                .ToListAsync();

            // 🔹 Envolvemos la respuesta
            var result = new
            {
                totalItems,
                page,
                pageSize,
                totalPages = (int)Math.Ceiling(totalItems / (double)pageSize),
                data = alumnos
            };

            return Ok(result);
        }

















        // GET: api/alumnos/5

        [HttpGet("{id}")]
        public async Task<ActionResult<AlumnoResponseDto>> GetAlumno(int id)
        {
            var alumno = await _context.Alumnos
                .Include(a => a.CursoObj)
                    .ThenInclude(c => c.CursoProfesores)
                        .ThenInclude(cp => cp.Profesor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (alumno == null)
                return NotFound(new { status = 404, error = $"No existe alumno con id {id}" });

            var dto = _mapper.Map<AlumnoResponseDto>(alumno);
            return Ok(dto);
        }

        // POST: api/alumnos
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<AlumnoResponseDto>> PostAlumno([FromBody] AlumnoCreateDto alumnoDto)
        {
            // map dto -> entidad
            var alumnoEntity = _mapper.Map<Alumno>(alumnoDto);

            _context.Alumnos.Add(alumnoEntity);
            await _context.SaveChangesAsync();

            // recargar el alumno con Include para armar bien el response DTO (curso, profes, etc.)
            var alumnoCompleto = await _context.Alumnos
                .Include(a => a.CursoObj)
                    .ThenInclude(c => c.CursoProfesores)
                        .ThenInclude(cp => cp.Profesor)
                .FirstOrDefaultAsync(a => a.Id == alumnoEntity.Id);

            var alumnoResponse = _mapper.Map<AlumnoResponseDto>(alumnoCompleto);

            return CreatedAtAction(nameof(GetAlumnos), new { id = alumnoResponse.Id }, alumnoResponse);
        }

        // PUT: api/alumnos/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlumno(int id, Alumno alumno)
        {
            if (id != alumno.Id) return BadRequest();

            _context.Entry(alumno).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/alumnos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null) return NotFound();

            _context.Alumnos.Remove(alumno);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("detalle")]
        public async Task<ActionResult<IEnumerable<object>>> GetAlumnosConCursoYProfesores()
        {
            var alum = await _context.Alumnos
                      .Include(a => a.CursoObj)
                          .ThenInclude(c => c.CursoProfesores)
                              .ThenInclude(cp => cp.Profesor)
                      .Select(a => new
                      {
                          Alumno = a.Nombre,
                          Curso = a.CursoObj != null ? a.CursoObj.Nombre : "(sin curso)",
                          Profesores = a.CursoObj != null
                              ? a.CursoObj.CursoProfesores.Select(cp => cp.Profesor.Nombre).ToList()
                              : new List<string>(),
                          Nota = a.Nota
                      })
                      .ToListAsync();

            return Ok(alum);

        }


        //Qué está pasando internamente
        //AddDbContext registró el AlumnosDbContext en DI.
        //ASP.NET Core inyecta una instancia del contexto cuando crea el AlumnosController.
        //EF Core traduce tus operaciones (Add, FindAsync, SaveChangesAsync) en consultas SQL reales.
        //SaveChangesAsync() ejecuta los INSERT, UPDATE, DELETE en la tabla Alumnos.
    }
}
