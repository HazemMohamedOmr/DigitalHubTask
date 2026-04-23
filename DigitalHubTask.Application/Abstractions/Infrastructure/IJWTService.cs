using DigitalHubTask.Domian.Models.ApplicationUsers;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace DigitalHubTask.Application.Abstractions.Infrastructure
{
    public interface IJWTService
    {
        JwtSecurityToken GenerateToken(ApplicationUser user, IList<string> roles, IList<Claim> userClaims);
    }
}
