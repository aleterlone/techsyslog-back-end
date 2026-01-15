using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Pedidos;
using TechSysLog.Application.Interfaces.Pedidos;
using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Entities.Pedidos.Status;
using TechSysLog.Domain.Interfaces.Repository.Pedidos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Status;

namespace TechSysLog.Application.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly IMapper _mapper;

        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPedidoStatusRepository _pedidoStatusRepository;

        public PedidoService
        (
            IMapper mapper,

            IPedidoRepository pedidoRepository,
            IPedidoStatusRepository pedidoStatusRepository
        )
        {
            _mapper = mapper;

            _pedidoRepository = pedidoRepository;
            _pedidoStatusRepository = pedidoStatusRepository;
        }

        public async Task<bool> AlterarPedidoStatusPorId(PedidoSinteticoAlterarStatusRequest pedido_sintetico_alterar_status)
        {
            PedidoStatus? pedidoStatus = await _pedidoStatusRepository.ObterPorId(pedido_sintetico_alterar_status.IdPedidoStatus);

            if (pedidoStatus != null)
            {
                return await _pedidoRepository.AlterarPedidoStatusPorId(pedido_sintetico_alterar_status.Id, pedidoStatus, pedido_sintetico_alterar_status.DataEntrega);
            }

            return false;
        }

        public async Task<PedidoSinteticoResponse?> Incluir(PedidoSinteticoRequest pedido_sintetico)
        {
            PedidoSintetico pedidoSinteticoRequest = _mapper.Map<PedidoSintetico>(pedido_sintetico);

            PedidoSintetico? response = await _pedidoRepository.Incluir(pedidoSinteticoRequest);

            return _mapper.Map<PedidoSinteticoResponse>(response);
        }

        public async Task<List<PedidoSinteticoResponse>> Obter()
        {
            List<PedidoSintetico> response = await _pedidoRepository.Obter();

            return _mapper.Map<List<PedidoSinteticoResponse>>(response);
        }
    }
}
