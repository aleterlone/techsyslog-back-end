using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Enderecos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos
{
    public class PedidoSinteticoDocument
    {
        [BsonId]
        public int Id { get; set; }
        
        public int NroPedido { get; set; }
        
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime DataCadastro { get; set; }
        
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? DataEntrega { get; set; }
        
        public string Descricao { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ValorTotal { get; set; }

        public EnderecoDocument? EnderecoEntrega { get; set; }
        public PedidoStatusDocument? Status { get; set; }

        public PedidoSinteticoDocument()
        {
            Descricao = string.Empty;
        }
    }
}
