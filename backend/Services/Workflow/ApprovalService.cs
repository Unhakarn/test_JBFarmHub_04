using Jbfarmhubbend.Database;
using Jbfarmhubbend.Models.Workflow;
using Jbfarmhubbend.Services.Purchase;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Services.Workflow
{
    public class ApprovalService : IApprovalService
    {
        private readonly AppDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public ApprovalService(AppDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<ApprovalRequest?> StartWorkflowAsync(string documentType, int documentId, int requesterId)
        {
            var workflow = await _context.ApprovalWorkflows
                .Include(w => w.Steps)
                .FirstOrDefaultAsync(w => w.DocumentType == documentType);

            if (workflow == null || !workflow.Steps.Any()) return null;

            var request = new ApprovalRequest
            {
                WorkflowId = workflow.Id,
                DocumentType = documentType,
                DocumentId = documentId,
                CurrentStepOrder = workflow.Steps.OrderBy(s => s.StepOrder).First().StepOrder,
                Status = "Pending",
                RequesterId = requesterId,
                CreatedDate = DateTime.UtcNow
            };

            _context.ApprovalRequests.Add(request);
            await _context.SaveChangesAsync();

            return request;
        }

        public async Task<bool> ProcessActionAsync(int requestId, int approverId, string action, string comment)
        {
            var request = await _context.ApprovalRequests
                .Include(r => r.Workflow)
                .ThenInclude(w => w.Steps)
                .Include(r => r.Actions)
                .FirstOrDefaultAsync(r => r.Id == requestId);

            if (request == null) return false;

            var currentStep = request.Workflow.Steps
                .FirstOrDefault(s => s.StepOrder == request.CurrentStepOrder);

            if (currentStep == null) return false;

            // 1. Record Action
            var approvalAction = new ApprovalAction
            {
                ApprovalRequestId = requestId,
                StepOrder = request.CurrentStepOrder,
                ApproverId = approverId,
                Action = action,
                Comment = comment,
                ActionDate = DateTime.UtcNow
            };
            _context.ApprovalActions.Add(approvalAction);

            // 2. Handle Logic based on Action
            if (action == "Approve")
            {
                if (currentStep.IsFinalStep)
                {
                    request.Status = "Approved";
                    await UpdateDocumentStatusAsync(request.DocumentType, request.DocumentId, "Approved");
                }
                else
                {
                    var nextStep = request.Workflow.Steps
                        .Where(s => s.StepOrder > request.CurrentStepOrder)
                        .OrderBy(s => s.StepOrder)
                        .FirstOrDefault();
                    
                    if (nextStep != null)
                    {
                        request.CurrentStepOrder = nextStep.StepOrder;
                    }
                }
            }
            else if (action == "Reject")
            {
                request.Status = "Rejected";
                await UpdateDocumentStatusAsync(request.DocumentType, request.DocumentId, "Rejected");
            }
            else if (action == "Return")
            {
                request.Status = "Returned";
                await UpdateDocumentStatusAsync(request.DocumentType, request.DocumentId, "Returned");
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ResubmitWorkflowAsync(string documentType, int documentId)
        {
            var request = await _context.ApprovalRequests
                .Include(r => r.Workflow)
                .ThenInclude(w => w.Steps)
                .FirstOrDefaultAsync(r => r.DocumentType == documentType && r.DocumentId == documentId);

            if (request == null || request.Status != "Returned") return false;

            var firstStep = request.Workflow.Steps.OrderBy(s => s.StepOrder).FirstOrDefault();
            if (firstStep == null) return false;

            request.Status = "Pending";
            request.CurrentStepOrder = firstStep.StepOrder;
            request.UpdatedDate = DateTime.UtcNow;

            await UpdateDocumentStatusAsync(documentType, documentId, "Pending");
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ApprovalRequest>> GetPendingApprovalsAsync(int userId)
        {
            // Get User Roles
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Select(ur => ur.RoleId)
                .ToListAsync();

            // Find requests where current step matches user's role
            return await _context.ApprovalRequests
                .Include(r => r.Requester)
                .Include(r => r.Workflow)
                .ThenInclude(w => w.Steps)
                .Where(r => r.Status == "Pending")
                .Where(r => r.Workflow.Steps.Any(s => s.StepOrder == r.CurrentStepOrder && userRoles.Contains(s.RoleId)))
                .ToListAsync();
        }

        private async Task UpdateDocumentStatusAsync(string documentType, int documentId, string status)
        {
            // Use Reflection or a Strategy pattern for larger systems. 
            // For now, simple switch if document types are limited.
            if (documentType == "PurchaseRequest")
            {
                var prService = _serviceProvider.GetService(typeof(IPurchaseService)) as IPurchaseService;
                if (prService != null)
                {
                    await prService.UpdateStatusAsync(documentId, status);
                }
            }
        }
    }
}
