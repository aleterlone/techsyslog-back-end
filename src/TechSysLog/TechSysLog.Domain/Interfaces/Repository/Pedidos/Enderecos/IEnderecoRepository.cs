using TechSysLog.Domain.Entities.Enderecos;

namespace TechSysLog.Domain.Interfaces.Repository.Pedidos.Enderecos
{
    public interface IEnderecoRepository
    {
        Task<Endereco?> ObterPorCep(string cep);
    }
}
