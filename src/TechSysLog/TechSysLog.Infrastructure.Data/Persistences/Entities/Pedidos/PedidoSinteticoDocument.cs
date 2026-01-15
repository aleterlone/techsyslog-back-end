using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using TechSysLog.Domain.Entities.Pedidos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Enderecos;
using TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos.Status;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Pedidos
{
    public class PedidoSinteticoDocument
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public long NroPedido { get; set; }
        
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime DataCadastro { get; set; }
        
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime? DataEntrega { get; set; }

        public string Nome { get; set; }
        public string Descricao { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal ValorTotal { get; set; }

        public EnderecoDocument EnderecoEntrega { get; set; }
        public PedidoStatusDocument Status { get; set; }

        public PedidoSinteticoDocument()
        {
            Nome = string.Empty;
            Descricao = string.Empty;

            EnderecoEntrega = new EnderecoDocument();
            Status = new PedidoStatusDocument();
        }

        public PedidoSintetico Mapear()
        {
            return new PedidoSintetico
            {
                Id = Id!,
                NroPedido = NroPedido,
                DataCadastro = DataCadastro,
                DataEntrega = DataEntrega,
                Nome = Nome,
                Descricao = Descricao,
                ValorTotal = ValorTotal,
                EnderecoEntrega = EnderecoEntrega.Mapear(),
                Status = Status.Mapear()
            };
        }
    }
}
