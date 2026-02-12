using Jbfarmhubbend.Database;
using Jbfarmhubbend.DTOs.Responses.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Jbfarmhubbend.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AuditLogsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuditLogsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogResponse>>> GetLogs([FromQuery] string? tableName)
        {
            var query = _context.AuditLogs.AsQueryable();

            if (!string.IsNullOrEmpty(tableName))
            {
                query = query.Where(l => l.TableName == tableName);
            }

            var logs = await query
                .OrderByDescending(l => l.DateTime)
                .Take(100)
                .Select(l => new AuditLogResponse
                {
                    Id = l.Id,
                    UserId = l.UserId,
                    UserDisplayName = l.UserDisplayName,
                    Type = l.Type,
                    TableName = l.TableName,
                    DateTime = l.DateTime,
                    OldValues = l.OldValues,
                    NewValues = l.NewValues,
                    AffectedColumns = l.AffectedColumns,
                    PrimaryKey = l.PrimaryKey
                })
                .ToListAsync();

            return Ok(logs);
        }
    }
}
