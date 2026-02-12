using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Requests.MasterData;
using Jbfarmhubbend.DTOs.Responses.MasterData;
using Jbfarmhubbend.Models.MasterData;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Controllers.MasterData
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BusinessPartnersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public BusinessPartnersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/BusinessPartners
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BusinessPartnerResponse>>> GetBusinessPartners([FromQuery] string? type)
        {
            var query = _context.BusinessPartners.AsQueryable();

            if (!string.IsNullOrEmpty(type))
            {
                query = query.Where(bp => bp.Type == type);
            }

            var partners = await query
                .Select(bp => new BusinessPartnerResponse
                {
                    Id = bp.Id,
                    Code = bp.Code,
                    Name = bp.Name,
                    Type = bp.Type,
                    TaxId = bp.TaxId,
                    Address = bp.Address,
                    Phone = bp.Phone,
                    Email = bp.Email,
                    IsActive = bp.IsActive
                })
                .ToListAsync();

            return Ok(partners);
        }

        // GET: api/BusinessPartners/5
        [HttpGet("{id}")]
        public async Task<ActionResult<BusinessPartnerResponse>> GetBusinessPartner(int id)
        {
            var bp = await _context.BusinessPartners.FindAsync(id);

            if (bp == null)
            {
                return NotFound();
            }

            return new BusinessPartnerResponse
            {
                Id = bp.Id,
                Code = bp.Code,
                Name = bp.Name,
                Type = bp.Type,
                TaxId = bp.TaxId,
                Address = bp.Address,
                Phone = bp.Phone,
                Email = bp.Email,
                IsActive = bp.IsActive
            };
        }

        // POST: api/BusinessPartners
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<BusinessPartnerResponse>> CreateBusinessPartner(BusinessPartnerRequest request)
        {
            if (await _context.BusinessPartners.AnyAsync(bp => bp.Code == request.Code))
            {
                return BadRequest("Business Partner Code already exists.");
            }

            var bp = new BusinessPartner
            {
                Code = request.Code,
                Name = request.Name,
                Type = request.Type,
                TaxId = request.TaxId,
                Address = request.Address,
                Phone = request.Phone,
                Email = request.Email,
                IsActive = true,
                CreatedDate = DateTime.UtcNow
            };

            _context.BusinessPartners.Add(bp);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetBusinessPartner), new { id = bp.Id }, bp);
        }

        // PUT: api/BusinessPartners/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBusinessPartner(int id, BusinessPartnerRequest request)
        {
            var bp = await _context.BusinessPartners.FindAsync(id);

            if (bp == null)
            {
                return NotFound();
            }

            bp.Code = request.Code;
            bp.Name = request.Name;
            bp.Type = request.Type;
            bp.TaxId = request.TaxId;
            bp.Address = request.Address;
            bp.Phone = request.Phone;
            bp.Email = request.Email;
            bp.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/BusinessPartners/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBusinessPartner(int id)
        {
            var bp = await _context.BusinessPartners.FindAsync(id);

            if (bp == null)
            {
                return NotFound();
            }

            bp.IsActive = false;
            bp.UpdatedDate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
