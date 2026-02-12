using Jbfarmhubbend.Models.Workflow;

namespace Jbfarmhubbend.Services.Workflow
{
    public interface IApprovalService
    {
        Task<ApprovalRequest?> StartWorkflowAsync(string documentType, int documentId, int requesterId);
        Task<bool> ProcessActionAsync(int requestId, int approverId, string action, string comment);
        Task<bool> ResubmitWorkflowAsync(string documentType, int documentId);
        Task<List<ApprovalRequest>> GetPendingApprovalsAsync(int userId);
    }
}
