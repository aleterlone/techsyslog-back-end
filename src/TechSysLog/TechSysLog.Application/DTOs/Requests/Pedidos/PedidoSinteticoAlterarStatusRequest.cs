namespace TechSysLog.Application.DTOs.Requests.Pedidos
{
    public class PedidoSinteticoAlterarStatusRequest
    {
        public string Id { get; set; }
        public string IdPedidoStatus { get; set; }
        public DateTime? DataEntrega { get; set; }

        public PedidoSinteticoAlterarStatusRequest()
        {
            Id = string.Empty;
            IdPedidoStatus = string.Empty;
        }
    }
}
