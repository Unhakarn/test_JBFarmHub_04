using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Requests.Facility;
using Jbfarmhubbend.DTOs.Responses.Facility;
using Jbfarmhubbend.Models.Facility;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Controllers.Facility
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FacilitiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public FacilitiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/Facilities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<FacilityNodeResponse>>> GetFacilities([FromQuery] string? type)
        {
            var query = _context.FacilityNodes
                .Include(f => f.Parent)
                .AsQueryable();

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(f => f.Type == type);
            }

            var facilities = await query
                .Select(f => new FacilityNodeResponse
                {
                    Id = f.Id,
                    ParentId = f.ParentId,
                    ParentName = f.Parent != null ? f.Parent.Name : null,
                    Code = f.Code,
                    Name = f.Name,
                    Description = f.Description,
                    Type = f.Type,
                    IsActive = f.IsActive,
                    ChildrenCount = f.Children.Count
                })
                .ToListAsync();

            return Ok(facilities);
        }

        // GET: api/Facilities/tree
        [HttpGet("tree")]
        public async Task<ActionResult<IEnumerable<FacilityTreeResponse>>> GetFacilityTree()
        {
            // Load all active nodes into memory (usually facility hierarchy is small enough)
            var allNodes = await _context.FacilityNodes
                .Where(f => f.IsActive)
                .ToListAsync();

            // Build tree in memory
            var rootNodes = allNodes
                .Where(n => n.ParentId == null)
                .Select(n => MapToTreeResponse(n, allNodes))
                .ToList();

            return Ok(rootNodes);
        }

        // GET: api/Facilities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<FacilityNodeResponse>> GetFacility(int id)
        {
            var facility = await _context.FacilityNodes
                .Include(f => f.Parent)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facility == null)
            {
                return NotFound();
            }

            return new FacilityNodeResponse
            {
                Id = facility.Id,
                ParentId = facility.ParentId,
                ParentName = facility.Parent != null ? facility.Parent.Name : null,
                Code = facility.Code,
                Name = facility.Name,
                Description = facility.Description,
                Type = facility.Type,
                IsActive = facility.IsActive,
                ChildrenCount = _context.FacilityNodes.Count(f => f.ParentId == id)
            };
        }

        // POST: api/Facilities
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<FacilityNodeResponse>> CreateFacility(FacilityNodeRequest request)
        {
            if (request.ParentId.HasValue && !await _context.FacilityNodes.AnyAsync(f => f.Id == request.ParentId))
            {
                return BadRequest($"Parent Facility with ID {request.ParentId} does not exist.");
            }

            var facility = new FacilityNode
            {
                ParentId = request.ParentId,
                Code = request.Code,
                Name = request.Name,
                Description = request.Description ?? string.Empty,
                Type = request.Type,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.FacilityNodes.Add(facility);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetFacility), new { id = facility.Id }, facility);
        }

        // PUT: api/Facilities/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateFacility(int id, FacilityNodeRequest request)
        {
            var facility = await _context.FacilityNodes.FindAsync(id);
            if (facility == null)
            {
                return NotFound();
            }

            if (request.ParentId.HasValue)
            {
                if (request.ParentId == id)
                {
                    return BadRequest("A facility cannot be its own parent.");
                }
                if (!await _context.FacilityNodes.AnyAsync(f => f.Id == request.ParentId))
                {
                    return BadRequest($"Parent Facility with ID {request.ParentId} does not exist.");
                }
            }

            facility.ParentId = request.ParentId;
            facility.Code = request.Code;
            facility.Name = request.Name;
            facility.Description = request.Description ?? string.Empty;
            facility.Type = request.Type;
            facility.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Facilities/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteFacility(int id)
        {
            var facility = await _context.FacilityNodes
                .Include(f => f.Children)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (facility == null)
            {
                return NotFound();
            }

            if (facility.Children.Any(c => c.IsActive))
            {
                return BadRequest("Cannot delete a facility that has active child nodes.");
            }

            facility.IsActive = false;
            facility.UpdatedDate = DateTime.UtcNow;
            
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private FacilityTreeResponse MapToTreeResponse(FacilityNode node, List<FacilityNode> allNodes)
        {
            var response = new FacilityTreeResponse
            {
                Id = node.Id,
                ParentId = node.ParentId,
                Code = node.Code,
                Name = node.Name,
                Description = node.Description,
                Type = node.Type,
                IsActive = node.IsActive,
                ChildrenCount = allNodes.Count(n => n.ParentId == node.Id)
            };

            response.Children = allNodes
                .Where(n => n.ParentId == node.Id)
                .Select(n => MapToTreeResponse(n, allNodes))
                .ToList();

            return response;
        }
    }
}
