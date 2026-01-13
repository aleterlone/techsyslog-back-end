using TechSysLog.Application.DTOs.Responses.Enderecos;
using TechSysLog.Application.DTOs.Responses.Pedidos.Status;

namespace TechSysLog.Application.DTOs.Responses.Pedidos
{
    public class PedidoSinteticoResponse
    {
        public int Id { get; set; }
        public int NroPedido { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public EnderecoResponse? EnderecoEntrega { get; set; }
        public PedidoStatusResponse? Status { get; set; }

        public PedidoSinteticoResponse()
        {
            Descricao = string.Empty;
        }
    }
}
