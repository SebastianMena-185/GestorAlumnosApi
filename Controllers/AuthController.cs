using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GestorAlumnosApi.Models;
using AutoMapper;
using GestorAlumnosApi.DTO;

namespace GestorAlumnosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AlumnosDbContext _context;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;

        public AuthController(AlumnosDbContext context, IConfiguration config, IMapper mapper)
        {
            _context = context;
            _config = config;
            _mapper = mapper;
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] UsuarioRegisterDto newUserDto)
        {
            // map DTO -> entidad
            var userEntity = _mapper.Map<Usuario>(newUserDto);

            // hashear password
            userEntity.Password = BCrypt.Net.BCrypt.HashPassword(userEntity.Password);

            _context.Usuarios.Add(userEntity);
            _context.SaveChanges();

            // map entidad guardada -> DTO respuesta sin password
            var userResponse = _mapper.Map<UsuarioResponseDto>(userEntity);

            return Ok(userResponse);
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] Usuario userLogin)
        {
            var user = _context.Usuarios.FirstOrDefault(u => u.Email == userLogin.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(userLogin.Password, user.Password))
                return Unauthorized("Credenciales incorrectas");


            var token = GenerateToken(user);
            return Ok(new { token });
        }

        private string GenerateToken(Usuario user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Email),
                new Claim(ClaimTypes.Role, user.Rol),  // 👈 acá usamos ClaimTypes.Role
                new Claim("nombre", user.Nombre)
            };


            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
