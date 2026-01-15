using MongoDB.Driver;
using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Domain.Entities.Pedidos.Status;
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

        public async Task<bool> AlterarPedidoStatusPorId(string id, PedidoStatus pedido_status, DateTime? dt_entrega)
        {
            PedidoSinteticoDocument? pedidoSintetico = await _context.PedidoSintetico
                                                                .Find(p => p.Id == id)
                                                                .FirstOrDefaultAsync();
            if (pedidoSintetico != null)
            {
                UpdateDefinition<PedidoSinteticoDocument> atualizar = Builders<PedidoSinteticoDocument>.Update
                                                                                .Set(p => p.Status, new PedidoStatusDocument()
                                                                                {
                                                                                    Id = pedido_status.Id,
                                                                                    Nome = pedido_status.Nome
                                                                                });

                if (dt_entrega != null)
                {
                    atualizar = atualizar.Set(p => p.DataEntrega, dt_entrega);
                }

                UpdateResult update = await _context.PedidoSintetico
                                                .UpdateOneAsync(
                                                    p => p.Id == id,
                                                    atualizar
                                                );

                return update.MatchedCount > 0 && update.ModifiedCount > 0;
            }

            return false;
        }

        public async Task<PedidoSintetico?> Incluir(PedidoSintetico pedido_sintetico)
        {
            PedidoSinteticoDocument? ultimoPedido = await _context.PedidoSintetico
                                                            .Find(Builders<PedidoSinteticoDocument>.Filter.Empty)
                                                            .SortByDescending(p => p.NroPedido)
                                                            .Limit(1)
                                                            .FirstOrDefaultAsync();

            long proximoNroPedido = ultimoPedido != null ? ultimoPedido.NroPedido + 1 : 1;

            PedidoSinteticoDocument documentPedidoSintetico = new PedidoSinteticoDocument()
            {
                NroPedido = proximoNroPedido,
                DataCadastro = DateTime.UtcNow,
                Nome = pedido_sintetico.Nome.Trim(),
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
                    .OrderByDescending(d => d.DataCadastro)
                    .ToList();
        }
    }
}
