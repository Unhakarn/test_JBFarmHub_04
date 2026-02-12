using Jbfarmhubbend.Models.Auth;

namespace Jbfarmhubbend.Models.Workflow
{
    public class ApprovalWorkflowStep : BaseEntity
    {
        public int ApprovalWorkflowId { get; set; }
        public ApprovalWorkflow ApprovalWorkflow { get; set; } = null!;

        public int StepOrder { get; set; }
        public string Name { get; set; } = string.Empty;
        
        // Who can approve this step?
        public int RoleId { get; set; }
        public Role Role { get; set; } = null!;

        public bool IsFinalStep { get; set; }
    }
}
