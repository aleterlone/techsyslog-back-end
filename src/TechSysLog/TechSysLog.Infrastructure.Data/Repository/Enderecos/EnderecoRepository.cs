using MongoDB.Driver;
using TechSysLog.Domain.Entities.Enderecos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Enderecos;
using TechSysLog.Infrastructure.Data.Contexts.MongoDB;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos;

namespace TechSysLog.Infrastructure.Data.Repository.Enderecos
{
    public class EnderecoRepository : IEnderecoRepository
    {
        private readonly MongoDbContext _context;

        public EnderecoRepository
        (
            MongoDbContext context
        )
        {
            _context = context;
        }

        public async Task<Endereco?> ObterPorCep(string cep)
        {
            PedidoSinteticoDocument? document = await _context.PedidoSintetico
                                                        .Find(p => p.EnderecoEntrega.Cep == cep)
                                                        .FirstOrDefaultAsync();
            if (document != null)
            {
                return document.EnderecoEntrega.Mapear();
            }

            return null;
        }
    }
}
