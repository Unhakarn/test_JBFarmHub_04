using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.MasterData;
using Jbfarmhubbend.Models.MasterData;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Controllers.MasterData
{
    [Route("api/[controller]")]
    [ApiController]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Items
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ItemDTO>>> GetItems()
        {
            var items = await _context.Items
                .Include(i => i.ItemCategory)
                .Include(i => i.BaseUom)
                .Where(i => i.IsActive) // Generally only show active items
                .Select(i => new ItemDTO
                {
                    Id = i.Id,
                    Code = i.Code,
                    Name = i.Name,
                    ItemCategoryId = i.ItemCategoryId,
                    ItemCategoryName = i.ItemCategory.Name,
                    BaseUomId = i.BaseUomId,
                    BaseUomName = i.BaseUom.Name,
                    Cost = i.Cost,
                    Price = i.Price,
                    IsActive = i.IsActive
                })
                .ToListAsync();

            return Ok(items);
        }

        // GET: api/Items/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ItemDTO>> GetItem(int id)
        {
            var item = await _context.Items
                .Include(i => i.ItemCategory)
                .Include(i => i.BaseUom)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (item == null)
            {
                return NotFound();
            }

            var dto = new ItemDTO
            {
                Id = item.Id,
                Code = item.Code,
                Name = item.Name,
                ItemCategoryId = item.ItemCategoryId,
                ItemCategoryName = item.ItemCategory.Name,
                BaseUomId = item.BaseUomId,
                BaseUomName = item.BaseUom.Name,
                Cost = item.Cost,
                Price = item.Price,
                IsActive = item.IsActive
            };

            return Ok(dto);
        }

        // POST: api/Items
        [HttpPost]
        public async Task<ActionResult<ItemDTO>> CreateItem(ItemCreateDTO createDto)
        {
            // Simple validation: Check if Code exists
            if (await _context.Items.AnyAsync(i => i.Code == createDto.Code))
            {
                return BadRequest("Item Code already exists.");
            }

            if (!await _context.ItemCategories.AnyAsync(c => c.Id == createDto.ItemCategoryId))
            {
                return BadRequest($"Item Category with ID {createDto.ItemCategoryId} does not exist.");
            }

            if (!await _context.UOMs.AnyAsync(u => u.Id == createDto.BaseUomId))
            {
                return BadRequest($"UOM with ID {createDto.BaseUomId} does not exist.");
            }

            var item = new Item
            {
                Code = createDto.Code,
                Name = createDto.Name,
                ItemCategoryId = createDto.ItemCategoryId,
                BaseUomId = createDto.BaseUomId,
                Cost = createDto.Cost,
                Price = createDto.Price,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetItem), new { id = item.Id }, item);
        }

        // PUT: api/Items/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItem(int id, ItemCreateDTO updateDto)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            item.Code = updateDto.Code;
            item.Name = updateDto.Name;
            item.ItemCategoryId = updateDto.ItemCategoryId;
            item.BaseUomId = updateDto.BaseUomId;
            item.Cost = updateDto.Cost;
            item.Price = updateDto.Price;
            item.UpdatedDate = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ItemExists(id)) return NotFound();
                else throw;
            }

            return NoContent();
        }

        // DELETE: api/Items/5
        // Soft Delete is preferred in ERP systems
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var item = await _context.Items.FindAsync(id);
            if (item == null)
            {
                return NotFound();
            }

            // Soft delete
            item.IsActive = false;
            item.UpdatedDate = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ItemExists(int id)
        {
            return _context.Items.Any(e => e.Id == id);
        }
    }
}
