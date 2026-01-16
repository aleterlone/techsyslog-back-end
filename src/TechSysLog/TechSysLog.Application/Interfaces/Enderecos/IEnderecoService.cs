using TechSysLog.Application.DTOs.Responses.Enderecos;

namespace TechSysLog.Application.Interfaces.Enderecos
{
    public interface IEnderecoService
    {
        Task<EnderecoResponse> ObterPorCep(string cep);
    }
}
