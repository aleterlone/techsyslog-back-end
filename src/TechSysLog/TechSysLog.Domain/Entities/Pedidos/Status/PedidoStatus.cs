namespace TechSysLog.Domain.Entities.Pedidos.Status
{
    public class PedidoStatus
    {
        public int Id { get; set; }
        public string Nome { get; set; }

        public PedidoStatus()
        {
            Nome = string.Empty;
        }
    }
}
