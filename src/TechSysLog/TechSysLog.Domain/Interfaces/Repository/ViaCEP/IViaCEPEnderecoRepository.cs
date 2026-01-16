using TechSysLog.Domain.Entities.Enderecos;

namespace TechSysLog.Domain.Interfaces.Repository.ViaCEP
{
    public interface IViaCEPEnderecoRepository
    {
        Task<Endereco?> ObterPorCep(string cep);
    }
}
