using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Pedidos;
using TechSysLog.Domain.Entities.Pedidos;

namespace TechSysLog.Application.Mappings.Pedidos
{
    public class PedidoSinteticoProfile : Profile
    {
        public PedidoSinteticoProfile()
        {
            CreateMap<PedidoSinteticoRequest, PedidoSintetico>();

            CreateMap<PedidoSintetico, PedidoSinteticoResponse>();
        }
    }
}
