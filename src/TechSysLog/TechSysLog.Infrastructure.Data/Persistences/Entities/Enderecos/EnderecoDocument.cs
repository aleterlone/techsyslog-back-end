using MongoDB.Bson.Serialization.Attributes;

namespace TechSysLog.Infrastructure.Data.Persistences.Entities.Enderecos
{
    public class EnderecoDocument
    {
        [BsonId]
        public int Id { get; set; }
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string Numero { get; set; }
        public string? Complemento { get; set; }
        public string Bairro { get; set; }
        public string Cidade { get; set; }
        public string Estado { get; set; }

        public EnderecoDocument()
        {
            Cep = string.Empty;
            Logradouro = string.Empty;
            Numero = string.Empty;
            Bairro = string.Empty;
            Cidade = string.Empty;
            Estado = string.Empty;
        }
    }
}
