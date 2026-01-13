using MongoDB.Bson.Serialization.Attributes;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status
{
    public class PedidoStatusDocument
    {
        [BsonId]
        public int Id { get; set; }
        public string Nome { get; set; }

        public PedidoStatusDocument()
        {
            Nome = string.Empty;
        }
    }
}
