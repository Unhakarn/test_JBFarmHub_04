namespace Jbfarmhubbend.Models.Auth
{
    public class Session : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public string RefreshToken { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string? CreatedIP { get; set; }
        public bool IsRevoked { get; set; }
    }
}
