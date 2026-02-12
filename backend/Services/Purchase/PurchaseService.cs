using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Requests.Purchase;
using Jbfarmhubbend.DTOs.Responses.Purchase;
using Jbfarmhubbend.Models.Purchase;
using Jbfarmhubbend.Services.Workflow;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Services.Purchase
{
    public class PurchaseService : IPurchaseService
    {
        private readonly AppDbContext _context;
        private readonly IServiceProvider _serviceProvider;

        public PurchaseService(AppDbContext context, IServiceProvider serviceProvider)
        {
            _context = context;
            _serviceProvider = serviceProvider;
        }

        public async Task<PurchaseRequestResponse> CreatePRAsync(CreatePurchaseRequest request, int userId)
        {
            var pr = new PurchaseRequest
            {
                DocumentNumber = $"PR-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString()[..4].ToUpper()}",
                RequestDate = DateTime.UtcNow,
                RequestorId = userId,
                FacilityId = request.FacilityId,
                Urgency = request.Urgency,
                Remarks = request.Remarks,
                Status = "Draft",
                CreatedDate = DateTime.UtcNow
            };

            foreach (var line in request.Lines)
            {
                pr.Lines.Add(new PurchaseRequestLine
                {
                    ItemId = line.ItemId,
                    Quantity = line.Quantity,
                    UomId = line.UomId,
                    EstimatedPrice = line.EstimatedPrice,
                    Remarks = line.Remarks,
                    CreatedDate = DateTime.UtcNow
                });
            }

            _context.PurchaseRequests.Add(pr);
            await _context.SaveChangesAsync();

            // Re-fetch with includes to get names for the response
            var result = await _context.PurchaseRequests
                .Include(r => r.Requestor)
                .Include(r => r.Facility)
                .Include(r => r.Lines)
                    .ThenInclude(l => l.Item)
                .Include(r => r.Lines)
                    .ThenInclude(l => l.UOM)
                .FirstOrDefaultAsync(r => r.Id == pr.Id);

            return MapToResponse(result ?? pr);
        }

        public async Task<PurchaseRequestResponse?> GetPRByIdAsync(int id)
        {
            var pr = await _context.PurchaseRequests
                .Include(r => r.Requestor)
                .Include(r => r.Facility)
                .Include(r => r.Lines)
                .ThenInclude(l => l.Item)
                .Include(r => r.Lines)
                .ThenInclude(l => l.UOM)
                .FirstOrDefaultAsync(r => r.Id == id);

            return pr == null ? null : MapToResponse(pr);
        }

        public async Task<List<PurchaseRequestResponse>> GetMyPRsAsync(int userId)
        {
            var prs = await _context.PurchaseRequests
                .Include(r => r.Facility)
                .Where(r => r.RequestorId == userId)
                .ToListAsync();

            return prs.Select(MapToResponse).ToList();
        }

        public async Task<bool> SubmitPRAsync(int prId, int userId)
        {
            var pr = await _context.PurchaseRequests.FindAsync(prId);
            if (pr == null || (pr.Status != "Draft" && pr.Status != "Returned")) return false;

            var approvalService = _serviceProvider.GetService(typeof(IApprovalService)) as IApprovalService;
            if (approvalService == null) return false;

            if (pr.Status == "Returned")
            {
                await approvalService.ResubmitWorkflowAsync("PurchaseRequest", prId);
            }
            else
            {
                await approvalService.StartWorkflowAsync("PurchaseRequest", prId, userId);
            }

            pr.Status = "Pending";
            pr.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int prId, string status)
        {
            var pr = await _context.PurchaseRequests.FindAsync(prId);
            if (pr == null) return false;

            pr.Status = status;
            pr.UpdatedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        private PurchaseRequestResponse MapToResponse(PurchaseRequest pr)
        {
            return new PurchaseRequestResponse
            {
                Id = pr.Id,
                DocumentNumber = pr.DocumentNumber,
                RequestDate = pr.RequestDate,
                Status = pr.Status,
                Urgency = pr.Urgency,
                RequestorId = pr.RequestorId,
                RequestorName = pr.Requestor?.FirstName ?? "Unknown",
                FacilityId = pr.FacilityId,
                FacilityName = pr.Facility?.Name ?? "Unknown",
                Remarks = pr.Remarks,
                Lines = pr.Lines.Select(l => new PurchaseRequestLineResponse
                {
                    Id = l.Id,
                    ItemId = l.ItemId,
                    ItemName = l.Item?.Name ?? "Unknown",
                    ItemCode = l.Item?.Code ?? "Unknown",
                    Quantity = l.Quantity,
                    UomId = l.UomId,
                    UomName = l.UOM?.Name ?? "Unknown",
                    EstimatedPrice = l.EstimatedPrice,
                    Remarks = l.Remarks
                }).ToList()
            };
        }
    }
}
