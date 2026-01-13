using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Pedidos;
using TechSysLog.Application.DTOs.Responses.Pedidos;
using TechSysLog.Application.Interfaces.Pedidos;
using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos;

namespace TechSysLog.Application.Services.Pedidos
{
    public class PedidoService : IPedidoService
    {
        private readonly IMapper _mapper;

        private readonly IPedidoRepository _pedidoRepository;

        public PedidoService
        (
            IMapper mapper,

            IPedidoRepository pedidoRepository
        )
        {
            _mapper = mapper;

            _pedidoRepository = pedidoRepository;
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
