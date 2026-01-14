namespace TechSysLog.Domain.Entities.Pedidos.Status
{
    public class PedidoStatus
    {
        public string Id { get; set; }
        public string Nome { get; set; }

        public PedidoStatus()
        {
            Id = string.Empty;
            Nome = string.Empty;
        }
    }
}
