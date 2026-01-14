namespace TechSysLog.Application.DTOs.Responses.Pedidos.Status
{
    public class PedidoStatusResponse
    {
        public string Id { get; set; }
        public string Nome { get; set; }

        public PedidoStatusResponse()
        {
            Id = string.Empty;
            Nome = string.Empty;
        }
    }
}
