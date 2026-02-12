using Jbfarmhubbend.Models.Facility;

namespace Jbfarmhubbend.Models.Auth
{
    public class UserScope : BaseEntity
    {
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int? FacilityNodeId { get; set; }
        public FacilityNode? FacilityNode { get; set; } 
        
        // e.g. "Read", "Write", "Full" access to this node
        public string AccessLevel { get; set; } = "Read"; 
    }
}
