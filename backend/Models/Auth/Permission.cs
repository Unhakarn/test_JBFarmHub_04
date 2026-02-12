namespace Jbfarmhubbend.Models.Auth
{
    public class Permission : BaseEntity
    {
        public string Resource { get; set; } = string.Empty; // e.g., "PurchaseRequest"
        public string Action { get; set; } = string.Empty;   // e.g., "Create", "Approve"
        public string Description { get; set; } = string.Empty;

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
