namespace TechSysLog.Application.DTOs.Requests.Auth
{
    public class AuthLoginRequest
    {
        public string Email { get; set; }
        public string Senha { get; set; }

        public AuthLoginRequest()
        {
            Email = string.Empty;
            Senha = string.Empty;
        }
    }
}
