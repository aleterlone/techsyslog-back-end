using Newtonsoft.Json;
using TechSysLog.Domain.Entities.Enderecos;
using TechSysLog.Domain.Interfaces.Repository.ViaCEP;
using TechSysLog.Infrastructure.External.Entities.ViaCEP;

namespace TechSysLog.Infrastructure.External.Repository.ViaCEP
{
    public class ViaCEPEnderecoRepository : IViaCEPEnderecoRepository
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ViaCEPEnderecoRepository
        (
            IHttpClientFactory httpClientFactory
        )
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<Endereco?> ObterPorCep(string cep)
        {
            HttpClient client = _httpClientFactory.CreateClient();

            string response = await client.GetStringAsync("https://viacep.com.br/ws/" + cep + "/json/");

            ViaCEPEndereco? viaCEPEndereco = JsonConvert.DeserializeObject<ViaCEPEndereco>(response);

            if (viaCEPEndereco != null && !viaCEPEndereco.Erro)
            {
                return new Endereco()
                {
                    Cep = viaCEPEndereco.Cep,
                    Logradouro = viaCEPEndereco.Logradouro,
                    Complemento = viaCEPEndereco.Complemento,
                    Bairro = viaCEPEndereco.Bairro,
                    Cidade = viaCEPEndereco.Localidade,
                    Estado = viaCEPEndereco.UF
                };
            }

            return null;
        }
    }
}
