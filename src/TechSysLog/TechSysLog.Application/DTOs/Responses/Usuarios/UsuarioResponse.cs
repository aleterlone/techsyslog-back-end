namespace TechSysLog.Application.DTOs.Responses.Usuarios
{
    public class UsuarioResponse
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }

        public UsuarioResponse()
        {
            Nome = string.Empty;
            Email = string.Empty;
        }
    }
}
