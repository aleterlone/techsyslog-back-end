namespace TechSysLog.Application.DTOs.Responses.Pedidos.Status
{
    public class PedidoStatusResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public PedidoStatusResponse()
        {
            Nome = string.Empty;
        }
    }
}
