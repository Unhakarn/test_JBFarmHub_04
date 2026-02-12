using System.Security.Claims;
using Jbfarmhubbend.DTOs.Requests.Warehouse;
using Jbfarmhubbend.DTOs.Responses.Warehouse;
using Jbfarmhubbend.Services.Warehouse;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jbfarmhubbend.Controllers.Warehouse
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InventoriesController : ControllerBase
    {
        private readonly IWarehouseService _warehouseService;

        public InventoriesController(IWarehouseService warehouseService)
        {
            _warehouseService = warehouseService;
        }

        // POST: api/Inventories/receive
        [HttpPost("receive")]
        public async Task<IActionResult> ReceiveStock(ReceiveStockRequest request)
        {
            var userId = GetUserId();
            var success = await _warehouseService.ReceiveStockAsync(request, userId);
            if (!success) return BadRequest("Could not process stock receipt.");
            return Ok();
        }

        // GET: api/Inventories/balance
        [HttpGet("balance")]
        public async Task<ActionResult<IEnumerable<StockBalanceResponse>>> GetBalance(int? warehouseId, int? itemId)
        {
            var balances = await _warehouseService.GetStockBalancesAsync(warehouseId, itemId);
            return Ok(balances);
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
