using TechSysLog.Domain.Entities.Enderecos;
using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Domain.Entities.Pedidos
{
    public class PedidoSintetico
    {
        public string Id { get; set; }
        public long NroPedido { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public Endereco EnderecoEntrega { get; set; }
        public PedidoStatus Status { get; set; }

        public PedidoSintetico()
        {
            Id = string.Empty;
            Nome = string.Empty;
            Descricao = string.Empty;

            EnderecoEntrega = new Endereco();
            Status = new PedidoStatus();
        }
    }
}
