namespace Jbfarmhubbend.DTOs.Responses.Workflow
{
    public class ApprovalRequestResponse
    {
        public int Id { get; set; }
        public string DocumentType { get; set; } = string.Empty;
        public int DocumentId { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;
        public int CurrentStepOrder { get; set; }
        public string CurrentStepName { get; set; } = string.Empty;

        public int RequesterId { get; set; }
        public string RequesterName { get; set; } = string.Empty;
        public DateTime RequestedDate { get; set; }

        public List<ApprovalActionResponse> Actions { get; set; } = new List<ApprovalActionResponse>();
    }

    public class ApprovalActionResponse
    {
        public string ApproverName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public DateTime ActionDate { get; set; }
    }
}
