namespace Jbfarmhubbend.Models.Workflow
{
    public class ApprovalWorkflow : BaseEntity
    {
        public string Name { get; set; } = string.Empty; // e.g., "PR Approval"
        public string DocumentType { get; set; } = string.Empty; // e.g., "PurchaseRequest"
        public string Description { get; set; } = string.Empty;

        public ICollection<ApprovalWorkflowStep> Steps { get; set; } = new List<ApprovalWorkflowStep>();
    }
}
