using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Usuarios;
using TechSysLog.Application.DTOs.Responses.Usuarios;
using TechSysLog.Domain.Entities.Usuarios;

namespace TechSysLog.Application.Mappings.Usuarios
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<UsuarioRequest, Usuario>();

            CreateMap<Usuario, UsuarioResponse>();
        }
    }
}
