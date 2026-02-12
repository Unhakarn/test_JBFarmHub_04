using System.Text.Json.Serialization;
using Jbfarmhubbend.Models.Common;

namespace Jbfarmhubbend.Models.Auth
{
    public class User : BaseEntity
    {
        public string Username { get; set; } = string.Empty;

        [NotAudited]
        public string PasswordHash { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;

        // Relationships
        public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
        public ICollection<UserScope> UserScopes { get; set; } = new List<UserScope>();
    }
}
