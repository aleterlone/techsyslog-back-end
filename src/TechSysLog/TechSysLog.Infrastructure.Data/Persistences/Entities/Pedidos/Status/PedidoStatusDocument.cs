using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TechSysLog.Domain.Entities.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status
{
    public class PedidoStatusDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Nome { get; set; }

        public PedidoStatusDocument()
        {
            Nome = string.Empty;
        }

        public PedidoStatus Mapear()
        {
            return new PedidoStatus
            {
                Id = Id!,
                Nome = Nome
            };
        }
    }
}
