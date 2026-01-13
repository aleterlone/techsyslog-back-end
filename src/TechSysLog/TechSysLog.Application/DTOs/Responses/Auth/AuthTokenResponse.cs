namespace TechSysLog.Application.DTOs.Responses.Auth
{
    public class AuthTokenResponse
    {
        public string? Token { get; set; }
        public string UsuarioNome { get; set; }
        public int UsuarioId { get; set; }

        public AuthTokenResponse()
        {
            Token = string.Empty;
            UsuarioNome = string.Empty;
        }
    }
}
