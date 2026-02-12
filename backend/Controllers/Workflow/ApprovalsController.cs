using Jbfarmhubbend.Database;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Jbfarmhubbend.DTOs.Requests.Workflow;
using Jbfarmhubbend.DTOs.Responses.Workflow;
using Jbfarmhubbend.Services.Workflow;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jbfarmhubbend.Controllers.Workflow
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ApprovalsController : ControllerBase
    {
        private readonly IApprovalService _approvalService;
        private readonly AppDbContext _context;

        public ApprovalsController(IApprovalService approvalService, AppDbContext context)
        {
            _approvalService = approvalService;
            _context = context;
        }

        // GET: api/Approvals/pending
        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<ApprovalRequestResponse>>> GetPending()
        {
            var userId = GetUserId();
            var pending = await _approvalService.GetPendingApprovalsAsync(userId);
            
            var response = pending.Select(p => new ApprovalRequestResponse
            {
                Id = p.Id,
                DocumentType = p.DocumentType,
                DocumentId = p.DocumentId,
                Status = p.Status,
                CurrentStepOrder = p.CurrentStepOrder,
                RequesterName = p.Requester?.FirstName ?? "Unknown",
                RequestedDate = p.CreatedDate
            });

            return Ok(response);
        }

        // POST: api/Approvals/5/action
        [HttpPost("{id}/action")]
        public async Task<IActionResult> TakeAction(int id, ApprovalActionRequest request)
        {
            var userId = GetUserId();
            var success = await _approvalService.ProcessActionAsync(id, userId, request.Action, request.Comment);
            
            if (!success) return BadRequest("Could not process approval action.");
            
            return Ok();
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return 0;
        }
    }
}
