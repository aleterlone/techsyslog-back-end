using AutoMapper;
using TechSysLog.Application.DTOs.Responses.Enderecos;
using TechSysLog.Application.Interfaces.Enderecos;
using TechSysLog.Domain.Entities.Enderecos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Enderecos;
using TechSysLog.Domain.Interfaces.Repository.ViaCEP;

namespace TechSysLog.Application.Services.Enderecos
{
    public class EnderecoService : IEnderecoService
    {
        private readonly IMapper _mapper;

        private readonly IEnderecoRepository _enderecoRepository;
        private readonly IViaCEPEnderecoRepository _viaCEPEnderecoRepository;

        public EnderecoService
        (
            IMapper mapper,

            IEnderecoRepository enderecoRepository,
            IViaCEPEnderecoRepository viaCEPEnderecoRepository
        )
        {
            _mapper = mapper;

            _enderecoRepository = enderecoRepository;
            _viaCEPEnderecoRepository = viaCEPEnderecoRepository;
        }

        public async Task<EnderecoResponse> ObterPorCep(string cep)
        {
            // Verifica na base de pedidos (Economiza uma chave externa)...

            Endereco? endereco = await _enderecoRepository.ObterPorCep(cep);

            if (endereco == null)
            {
                // Chama API Externa

                endereco = await _viaCEPEnderecoRepository.ObterPorCep(cep);
            }

            return _mapper.Map<EnderecoResponse>(endereco);
        }
    }
}
