using AutoMapper;
using TechSysLog.Application.DTOs.Responses.Pedidos.Status;
using TechSysLog.Application.Interfaces.Pedidos.Status;
using TechSysLog.Domain.Entities.Pedidos.Status;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Status;

namespace TechSysLog.Application.Services.Pedidos.Status
{
    public class PedidoStatusService : IPedidoStatusService
    {
        private readonly IMapper _mapper;

        private readonly IPedidoStatusRepository _pedidoStatusRepository;

        public PedidoStatusService
        (
            IMapper mapper,

            IPedidoStatusRepository pedidoStatusRepository
        )
        {
            _mapper = mapper;

            _pedidoStatusRepository = pedidoStatusRepository;
        }

        public async Task<List<PedidoStatusResponse>> Obter()
        {
            List<PedidoStatus> response = await _pedidoStatusRepository.Obter();

            return _mapper.Map<List<PedidoStatusResponse>>(response);
        }
    }
}
