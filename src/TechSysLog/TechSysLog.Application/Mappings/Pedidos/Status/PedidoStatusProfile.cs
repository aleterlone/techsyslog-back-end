using AutoMapper;
using TechSysLog.Application.DTOs.Responses.Pedidos.Status;
using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Application.Mappings.Pedidos.Status
{
    public class PedidoStatusProfile : Profile
    {
        public PedidoStatusProfile()
        {
            CreateMap<PedidoStatus, PedidoStatusResponse>();
        }
    }
}
