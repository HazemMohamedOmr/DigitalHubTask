using DigitalHubTask.Application.Abstractions.Infrastructure;
using Microsoft.AspNetCore.Http;
using System.IdentityModel.Tokens.Jwt;

namespace DigitalHubTask.Infrastructure.Auth
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor ?? throw new ArgumentNullException(nameof(httpContextAccessor));
        }
        public string? UserId => _httpContextAccessor.HttpContext?.User?.FindFirst("uuid")?.Value;
        public string? Email => _httpContextAccessor.HttpContext?.User?.FindFirst(JwtRegisteredClaimNames.Email)?.Value;
        public IEnumerable<string> Roles => _httpContextAccessor.HttpContext?.User?.FindAll("roles")?.Select(c => c.Value) ?? Enumerable.Empty<string>();
        public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated ?? false;
        //public string? UserType => _httpContextAccessor.HttpContext?.User?.FindFirst("userType")?.Value;
    }
}
