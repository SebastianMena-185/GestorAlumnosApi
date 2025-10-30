using AutoMapper;
using GestorAlumnosApi.Models;
using GestorAlumnosApi.DTO;
using System.Linq;
using GestorAlumnosApi.DTOs;

namespace GestorAlumnosApi.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Usuario -> UsuarioResponseDto
            CreateMap<Usuario, UsuarioResponseDto>();

            // UsuarioRegisterDto -> Usuario (para guardar en BD)
            CreateMap<UsuarioRegisterDto, Usuario>();

            // AlumnoCreateDto -> Alumno (para crear en BD)
            CreateMap<AlumnoCreateDto, Alumno>();
            // Alumno -> AlumnoResponseDto (para devolver al front)
            CreateMap<Alumno, AlumnoResponseDto>()
                .ForMember(dest => dest.CursoNombre,
                           opt => opt.MapFrom(src => src.CursoObj != null ? src.CursoObj.Nombre : null))
                .ForMember(dest => dest.Profesores,
                           opt => opt.MapFrom(src =>
                               src.CursoObj != null
                                   ? src.CursoObj.CursoProfesores
                                       .Select(cp => cp.Profesor.Nombre)
                                       .ToList()
                                   : new List<string>()));
        }
    }
}

