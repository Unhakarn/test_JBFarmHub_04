using Jbfarmhubbend.Models.Auth;

namespace Jbfarmhubbend.Models.Workflow
{
    public class ApprovalAction : BaseEntity
    {
        public int ApprovalRequestId { get; set; }
        public ApprovalRequest ApprovalRequest { get; set; } = null!;

        public int StepOrder { get; set; }
        public int ApproverId { get; set; }
        public User Approver { get; set; } = null!;

        public string Action { get; set; } = string.Empty; // Approve, Reject, Return
        public string Comment { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; } = DateTime.UtcNow;
    }
}
