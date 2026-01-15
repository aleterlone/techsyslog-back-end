using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Enderecos;
using TechSysLog.Application.DTOs.Responses.Enderecos;
using TechSysLog.Domain.Entities.Enderecos;

namespace TechSysLog.Application.Mappings.Enderecos
{
    public class EnderecoProfile : Profile
    {
        public EnderecoProfile()
        {
            CreateMap<EnderecoRequest, Endereco>();

            CreateMap<Endereco, EnderecoResponse>();
        }
    }
}
