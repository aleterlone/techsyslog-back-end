using TechSysLog.Application.DTOs.Requests.Enderecos;

namespace TechSysLog.Application.DTOs.Requests.Pedidos
{
    public class PedidoSinteticoRequest
    {
        public int? Id { get; set; }
        public int NroPedido { get; set; }
        public DateTime DataCadastro { get; set; }
        public DateTime? DataEntrega { get; set; }
        public string Descricao { get; set; }
        public decimal ValorTotal { get; set; }
        public EnderecoRequest EnderecoEntrega { get; set; }

        public PedidoSinteticoRequest()
        {
            Descricao = string.Empty;

            EnderecoEntrega = new EnderecoRequest();
        }
    }
}
