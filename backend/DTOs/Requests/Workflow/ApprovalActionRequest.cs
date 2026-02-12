using System.ComponentModel.DataAnnotations;

namespace Jbfarmhubbend.DTOs.Requests.Workflow
{
    public class ApprovalActionRequest
    {
        [Required]
        public string Action { get; set; } = string.Empty; // "Approve", "Reject", "Return"

        public string Comment { get; set; } = string.Empty;
    }
}
