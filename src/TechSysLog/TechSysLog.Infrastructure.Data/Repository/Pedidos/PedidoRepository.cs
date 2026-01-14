using MongoDB.Driver;
using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos;
using TechSysLog.Infrastructure.Data.Contexts.MongoDB;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Enderecos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Repository.Pedidos
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly MongoDbContext _context;

        public PedidoRepository
        (
            MongoDbContext context
        )
        {
            _context = context;
        }

        public async Task<PedidoSintetico?> Incluir(PedidoSintetico pedido_sintetico)
        {
            PedidoSinteticoDocument? ultimoPedido = await _context.PedidoSintetico
                                                            .Find(Builders<PedidoSinteticoDocument>.Filter.Empty)
                                                            .SortByDescending(p => p.NroPedido)
                                                            .Limit(1)
                                                            .FirstOrDefaultAsync();

            long proximoNroPedido = ultimoPedido != null ? ultimoPedido.NroPedido++ : 1;

            PedidoSinteticoDocument documentPedidoSintetico = new PedidoSinteticoDocument()
            {
                NroPedido = proximoNroPedido,
                DataCadastro = DateTime.UtcNow,
                Descricao = pedido_sintetico.Descricao.Trim(),
                ValorTotal = pedido_sintetico.ValorTotal,

                EnderecoEntrega = new EnderecoDocument()
                {
                    Cep = pedido_sintetico.EnderecoEntrega.Cep.Trim(),
                    Logradouro = pedido_sintetico.EnderecoEntrega.Logradouro.Trim(),
                    Numero = pedido_sintetico.EnderecoEntrega.Numero.Trim(),
                    Complemento = pedido_sintetico.EnderecoEntrega.Complemento?.Trim(),
                    Bairro = pedido_sintetico.EnderecoEntrega.Bairro.Trim(),
                    Cidade = pedido_sintetico.EnderecoEntrega.Cidade.Trim(),
                    Estado = pedido_sintetico.EnderecoEntrega.Estado.Trim().ToUpper()
                },

                Status = new PedidoStatusDocument()
                {
                    Id = "696769b675b9a602f22f4622", // Inicia = Em Processamento
                    Nome = "Em processamento"
                }
            };

            await _context.PedidoSintetico.InsertOneAsync(documentPedidoSintetico);

            return documentPedidoSintetico.Mapear();
        }

        public async Task<List<PedidoSintetico>> Obter()
        {
            List<PedidoSinteticoDocument> documents = await _context.PedidoSintetico
                                                                .Find(Builders<PedidoSinteticoDocument>.Filter.Empty)
                                                                .ToListAsync();

            return documents
                    .Select(d => d.Mapear())
                    .ToList();
        }
    }
}
