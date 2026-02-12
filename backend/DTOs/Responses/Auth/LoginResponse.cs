namespace Jbfarmhubbend.DTOs.Responses.Auth
{
    public class LoginResponse
    {
        public string Token { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
        public int ExpiresIn { get; set; }
        public UserInfoResponse User { get; set; } = null!;
    }
}
