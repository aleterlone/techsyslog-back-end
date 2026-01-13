using TechSysLog.Domain.Entities.Enderecos;
using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Domain.Entities.Pedidos
{
    public class PedidoSintetico
    {
        public int Id { get; set; }
        public int NroPedido { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public Endereco? EnderecoEntrega { get; set; }
        public PedidoStatus? Status { get; set; }

        public PedidoSintetico()
        {
            Descricao = string.Empty;
        }
    }
}
