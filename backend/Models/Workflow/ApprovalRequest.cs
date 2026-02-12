using Jbfarmhubbend.Models.Auth;

namespace Jbfarmhubbend.Models.Workflow
{
    public class ApprovalRequest : BaseEntity
    {
        public int WorkflowId { get; set; }
        public ApprovalWorkflow Workflow { get; set; } = null!;

        public string DocumentType { get; set; } = string.Empty; // "PurchaseRequest", "WorkRequest"
        public int DocumentId { get; set; }

        public int CurrentStepOrder { get; set; }
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Returned

        public int RequesterId { get; set; }
        public User Requester { get; set; } = null!;

        public ICollection<ApprovalAction> Actions { get; set; } = new List<ApprovalAction>();
    }
}
