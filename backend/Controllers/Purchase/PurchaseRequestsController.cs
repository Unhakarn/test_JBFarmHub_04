using System.Security.Claims;
using Jbfarmhubbend.DTOs.Requests.Purchase;
using Jbfarmhubbend.DTOs.Responses.Purchase;
using Jbfarmhubbend.Services.Purchase;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jbfarmhubbend.Controllers.Purchase
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PurchaseRequestsController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchaseRequestsController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        // POST: api/PurchaseRequests
        [HttpPost]
        public async Task<ActionResult<PurchaseRequestResponse>> CreatePR(CreatePurchaseRequest request)
        {
            var userId = GetUserId();
            var response = await _purchaseService.CreatePRAsync(request, userId);
            return Ok(response);
        }

        // GET: api/PurchaseRequests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseRequestResponse>> GetPR(int id)
        {
            var response = await _purchaseService.GetPRByIdAsync(id);
            if (response == null) return NotFound();
            return Ok(response);
        }

        // POST: api/PurchaseRequests/5/submit
        [HttpPost("{id}/submit")]
        public async Task<IActionResult> SubmitPR(int id)
        {
            var userId = GetUserId();
            var success = await _purchaseService.SubmitPRAsync(id, userId);
            if (!success) return BadRequest("Could not submit purchase request. Ensure it is in Draft or Returned status.");
            return Ok();
        }

        // GET: api/PurchaseRequests/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<PurchaseRequestResponse>>> GetMyPRs()
        {
            var userId = GetUserId();
            var response = await _purchaseService.GetMyPRsAsync(userId);
            return Ok(response);
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim != null && int.TryParse(userIdClaim.Value, out int userId))
            {
                return userId;
            }
            return 0; // Or throw unauthorized
        }
    }
}
