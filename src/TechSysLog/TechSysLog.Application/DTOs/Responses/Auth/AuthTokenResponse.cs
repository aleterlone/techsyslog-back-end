namespace TechSysLog.Application.DTOs.Responses.Auth
{
    public class AuthTokenResponse
    {
        public string? Token { get; set; }

        public AuthTokenResponse()
        {
            Token = string.Empty;
        }
    }
}
