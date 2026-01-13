using TechSysLog.Application.Mappings.Enderecos;
using TechSysLog.Application.Mappings.Pedidos;
using TechSysLog.Application.Mappings.Pedidos.Status;
using TechSysLog.Application.Mappings.Usuarios;

namespace TechSysLog.API.Configurations
{
    public class AutoMapperConfig
    {
        public static void AddAutoMapperConfiguration(IServiceCollection services)
        {
            services.AddAutoMapper(autoMapper =>
            {
                autoMapper.AddProfile<EnderecoProfile>();
                autoMapper.AddProfile<PedidoStatusProfile>();
                autoMapper.AddProfile<PedidoSinteticoProfile>();
                autoMapper.AddProfile<UsuarioProfile>();
            });
        }
    }
}
