using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.Users
{
    public class UpdateUserRequest
    {
        [EmailAddress]
        public string? Email { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public bool? IsActive { get; set; }
        
        public List<int>? RoleIds { get; set; }
    }
}
