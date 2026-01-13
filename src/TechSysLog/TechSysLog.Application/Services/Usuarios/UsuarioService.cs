using AutoMapper;
using TechSysLog.Application.DTOs.Requests.Usuarios;
using TechSysLog.Application.DTOs.Responses.Usuarios;
using TechSysLog.Application.Interfaces.Usuarios;
using TechSysLog.Domain.Entities.Usuarios;
using TechSysLog.Domain.Interfaces.Repository.Usuarios;

namespace TechSysLog.Application.Services.Usuarios
{
    public class UsuarioService : IUsuarioService
    {
        private readonly IMapper _mapper;

        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService
        (
            IMapper mapper,

            IUsuarioRepository usuarioRepository
        )
        {
            _mapper = mapper;

            _usuarioRepository = usuarioRepository;
        }

        public async Task<UsuarioResponse?> Incluir(UsuarioRequest usuario)
        {
            Usuario usuarioRequest = _mapper.Map<Usuario>(usuario);

            Usuario? response = await _usuarioRepository.Incluir(usuarioRequest);

            return _mapper.Map<UsuarioResponse>(response);
        }

        public async Task<List<UsuarioResponse>> Obter()
        {
            List<Usuario> response = await _usuarioRepository.Obter();

            return _mapper.Map<List<UsuarioResponse>>(response);
        }

        public async Task<UsuarioResponse?> ObterPorLogin(string email, string senha)
        {
            Usuario? response = await _usuarioRepository.ObterPorLogin(email, senha);

            return _mapper.Map<UsuarioResponse>(response);
        }
    }
}
