# 🎓 GestorAlumnosApi

API REST construida con ASP.NET Core y Entity Framework Core para gestionar alumnos, cursos y profesores.  
Incluye autenticación JWT, roles, autorización por permisos, hash seguro de contraseñas y buenas prácticas de arquitectura (DTOs, AutoMapper, validaciones, paginación, manejo global de errores).

Este proyecto está pensado como practica y aprendizaje de apis.

---

## 🚀 Tecnologías principales

- **.NET / ASP.NET Core Web API**
- **Entity Framework Core + SQL Server**
- **JWT (JSON Web Token) Auth**
- **BCrypt** para hash de contraseñas
- **AutoMapper** para mapear entidades ↔ DTOs
- **Swagger / OpenAPI** para testear la API
- **Middleware custom** para manejo de errores

---

## ✨ Features implementadas

### 👤 Autenticación y Autorización
- Registro de usuario (`/api/auth/register`)
- Login (`/api/auth/login`)
- Generación de JWT firmado con clave secreta
- El token incluye `ClaimTypes.Role`
- Autorización por rol con `[Authorize(Roles = "Admin")]`
- Passwords hasheadas con BCrypt (no se guarda la contraseña en texto plano)

### 👩‍🏫 Dominio académico
- `Alumnos`
- `Cursos`
- `Profesores`
- Relaciones:
  - **1:N** → Un Curso tiene muchos Alumnos
  - **N:N** → Un Curso puede tener muchos Profesores y un Profesor muchos Cursos (tabla intermedia `CursoProfesor`)

### 📚 Endpoints principales
- `GET /api/alumnos`
- `GET /api/alumnos/detalle`
- `POST /api/alumnos` (solo Admin)
- `GET /api/cursos/con-profesores`
- `GET /api/profesores/con-cursos`

### 🔍 Consultas avanzadas
- Paginación: `?page=1&pageSize=10`
- Orden dinámico: `?sortBy=nota&order=desc`
- Filtros: `?minNota=8&cursoId=2`
- Proyección optimizada con AutoMapper (`ProjectTo<T>()`)

### ✅ Validaciones
- DTOs con `[Required]`, `[EmailAddress]`, `[Range]`, etc.
- ASP.NET Core devuelve automáticamente `400 BadRequest` con mensajes claros si faltan campos o están mal.

### 🛡 Manejo de errores
- Middleware global que captura excepciones inesperadas y devuelve JSON consistente:
  ```json
  {
    "status": 500,
    "error": "Error inesperado del servidor"
  }


🧱  Arquitectura básica del proyecto

  GestorAlumnosApi/
 ├─ Controllers/
 │   ├─ AlumnosController.cs
 │   ├─ CursosController.cs
 │   ├─ ProfesoresController.cs
 │   └─ AuthController.cs   <-- registro / login / token
 │
 ├─ Models/
 │   ├─ Alumno.cs
 │   ├─ Curso.cs
 │   ├─ Profesor.cs
 │   ├─ CursoProfesor.cs    <-- tabla intermedia N:N
 │   └─ Usuario.cs          <-- usuarios del sistema (Email, Rol, Password hash)
 │
 ├─ DTOs/
 │   ├─ AlumnoCreateDto.cs
 │   ├─ AlumnoResponseDto.cs
 │   ├─ UsuarioRegisterDto.cs
 │   ├─ UsuarioLoginDto.cs
 │   └─ UsuarioResponseDto.cs
 │
 ├─ Mapping/
 │   └─ MappingProfile.cs   <-- AutoMapper Profile
 │
 ├─ Middleware/
 │   └─ ErrorHandlingMiddleware.cs  <-- manejo global de errores
 │
 ├─ appsettings.json        <-- connection string + JWT config
 ├─ Program.cs              <-- DI, EF Core, JWT, Swagger, pipeline
 └─ GestorAlumnosApi.csproj


 🔐 Seguridad
1. Registro

Cuando se registra un usuario nuevo:

[HttpPost("register")]
public IActionResult Register([FromBody] UsuarioRegisterDto newUserDto)
{
    var userEntity = _mapper.Map<Usuario>(newUserDto);

    // Hash seguro
    userEntity.Password = BCrypt.Net.BCrypt.HashPassword(userEntity.Password);

    _context.Usuarios.Add(userEntity);
    _context.SaveChanges();

    var userResponse = _mapper.Map<UsuarioResponseDto>(userEntity);
    return Ok(userResponse); // nunca devolvemos el password
}

2. Login + generación de JWT

[HttpPost("login")]
public IActionResult Login([FromBody] UsuarioLoginDto loginDto)
{
    var user = _context.Usuarios.FirstOrDefault(u => u.Email == loginDto.Email);

    if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
        return Unauthorized("Credenciales incorrectas");

    var token = GenerateToken(user);
    return Ok(new { token });
}

private string GenerateToken(Usuario user)
{
    var key = new SymmetricSecurityKey(
        Encoding.UTF8.GetBytes(_config["Jwt:Key"])
    );

    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Email),
        new Claim(ClaimTypes.Role, user.Rol),
        new Claim("nombre", user.Nombre ?? "")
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

3. Proteger endpoints con rol

[Authorize(Roles = "Admin")]
[HttpPost]
public async Task<ActionResult<AlumnoResponseDto>> PostAlumno(AlumnoCreateDto alumnoDto)
{
    ...
}


Si el token no tiene rol "Admin", el server responde 403 Forbidden.


📄 Configuración importante
appsettings.json

{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=GestorAlumnosDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "ClaveSuperSecreta_para_firmar_el_token",
    "Issuer": "GestorAlumnosApi",
    "Audience": "GestorAlumnosApiUser"
  }
}

Program.cs 

// DbContext
builder.Services.AddDbContext<AlumnosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<MappingProfile>();
});

// Auth JWT
var key = builder.Configuration["Jwt:Key"];
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });

builder.Services.AddAuthorization();

// Swagger con soporte Bearer
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "GestorAlumnosApi", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese 'Bearer' + espacio + el token JWT"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();


🧪 Cómo probar la API paso a paso (Swagger)

dotnet ef database update (si estás creando la BD por primera vez)

dotnet run

Abrir Swagger con la URL que te muestra la consola (ej: https://localhost:7xxx/swagger)

Registrar usuario:

POST /api/auth/register

Login:

POST /api/auth/login

Copiar el token que devuelve

Click en el botón Authorize arriba a la derecha en Swagger

Pegar:
Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...

Ahora podés llamar endpoints protegidos con [Authorize] o [Authorize(Roles="Admin")].

🛣 Roadmap / Próximos pasos (cosas que podría tener versión 2)

Refresh tokens y expiración de sesión

Soft delete (baja lógica de alumnos)

Subida de archivos (fotos de perfil de alumno o profesor)

Tests automatizados (xUnit) para controllers / services

Deploy en Azure / Render / Railway

💼 ¿Por qué este proyecto es importante para mí?

Este repo demuestra que puedo:

Diseñar y exponer una API REST en .NET Core

Modelar entidades con relaciones 1:N y N:N en EF Core

Hacer CRUD con DTOs limpios y AutoMapper

Proteger endpoints con autenticación JWT y autorización por rol

Manejar hashing seguro de contraseñas (BCrypt)

Aplicar validaciones, paginación, ordenamiento y manejo de errores global


