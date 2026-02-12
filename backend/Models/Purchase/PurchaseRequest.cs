using Jbfarmhubbend.Models.Auth;
using Jbfarmhubbend.Models.Facility;

namespace Jbfarmhubbend.Models.Purchase
{
    public class PurchaseRequest : BaseEntity
    {
        public string DocumentNumber { get; set; } = string.Empty;
        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public int RequestorId { get; set; }
        public User Requestor { get; set; } = null!;

        public int FacilityId { get; set; }
        public FacilityNode Facility { get; set; } = null!;

        public string Status { get; set; } = "Draft"; // Draft, Pending, Approved, Rejected, Canceled, Completed
        public string Urgency { get; set; } = "Normal"; // Normal, High, Urgent
        
        public string Remarks { get; set; } = string.Empty;

        public ICollection<PurchaseRequestLine> Lines { get; set; } = new List<PurchaseRequestLine>();
    }
}
