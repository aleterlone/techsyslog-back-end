namespace TechSysLog.Infrastructure.External.Entities.ViaCEP
{
    public class ViaCEPEndereco
    {
        public string Cep { get; set; }
        public string Logradouro { get; set; }
        public string? Complemento { get; set; }
        public string Unidade { get; set; }
        public string Bairro { get; set; }
        public string Localidade { get; set; }
        public string UF { get; set; }
        public string Estado { get; set; }
        public string Regiao { get; set; }
        public string IBGE { get; set; }
        public string GIA { get; set; }
        public string DDD { get; set; }
        public string SIAFI { get; set; }
        public bool Erro { get; set; }

        public ViaCEPEndereco()
        {
            Cep = string.Empty;
            Logradouro = string.Empty;
            Complemento = string.Empty;
            Unidade = string.Empty;
            Bairro = string.Empty;
            Localidade = string.Empty;
            UF = string.Empty;
            Estado = string.Empty;
            Regiao = string.Empty;
            IBGE = string.Empty;
            GIA = string.Empty;
            DDD = string.Empty;
            SIAFI = string.Empty;
        }
    }
}
