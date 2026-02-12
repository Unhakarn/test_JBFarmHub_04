using Jbfarmhubbend.Database;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Controllers.Warehouse
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class WarehousesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WarehousesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Models.Warehouse.Warehouse>>> GetWarehouses()
        {
            return await _context.Warehouses.Include(w => w.FacilityNode).ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Models.Warehouse.Warehouse>> CreateWarehouse(Models.Warehouse.Warehouse warehouse)
        {
            _context.Warehouses.Add(warehouse);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetWarehouses), new { id = warehouse.Id }, warehouse);
        }
    }
}
