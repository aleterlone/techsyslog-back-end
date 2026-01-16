using TechSysLog.Application.Interfaces.Enderecos;
using TechSysLog.Application.Interfaces.Pedidos;
using TechSysLog.Application.Interfaces.Pedidos.Status;
using TechSysLog.Application.Interfaces.Usuarios;
using TechSysLog.Application.Services.Enderecos;
using TechSysLog.Application.Services.Pedidos;
using TechSysLog.Application.Services.Pedidos.Status;
using TechSysLog.Application.Services.Usuarios;
using TechSysLog.Domain.Interfaces.Repository.Pedidos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Enderecos;
using TechSysLog.Domain.Interfaces.Repository.Pedidos.Status;
using TechSysLog.Domain.Interfaces.Repository.Usuarios;
using TechSysLog.Domain.Interfaces.Repository.ViaCEP;
using TechSysLog.Infrastructure.Data.Repository.Enderecos;
using TechSysLog.Infrastructure.Data.Repository.Pedidos;
using TechSysLog.Infrastructure.Data.Repository.Pedidos.Status;
using TechSysLog.Infrastructure.Data.Repository.Usuarios;
using TechSysLog.Infrastructure.External.Repository.ViaCEP;

namespace TechSysLog.API.Configurations
{
    public class DependencesConfig
    {
        public static void AddDependenceConfiguration(IServiceCollection services)
        {
            // Services
            
            services.AddScoped<IEnderecoService, EnderecoService>();
            services.AddScoped<IPedidoService, PedidoService>();
            services.AddScoped<IPedidoStatusService, PedidoStatusService>();
            services.AddScoped<IUsuarioService, UsuarioService>();

            // Repository
            
            services.AddScoped<IEnderecoRepository, EnderecoRepository>();
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IPedidoStatusRepository, PedidoStatusRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();

            // External

            services.AddScoped<IViaCEPEnderecoRepository, ViaCEPEnderecoRepository>();
        }
    }
}
