using System.Security.Claims;

namespace Jbfarmhubbend.Services.Common
{
    public interface IIdentityService
    {
        string? GetUserId();
        string GetUserDisplayName();
    }

    public class IdentityService : IIdentityService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IdentityService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetUserId()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier) 
                   ?? _httpContextAccessor.HttpContext?.User?.FindFirstValue("id");
        }

        public string GetUserDisplayName()
        {
            var displayName = _httpContextAccessor.HttpContext?.User?.FindFirst("name")?.Value 
                  ?? _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Name)?.Value;
            
            return displayName ?? "System";
        }
    }
}
