using DigitalHubTask.Domian.Models.ApplicationUsers;
using System.IdentityModel.Tokens.Jwt;

namespace DigitalHubTask.Application.Abstractions.Services
{
    public interface IJWTTokenService
    {
        Task<JwtSecurityToken> CreateJWTToken(ApplicationUser user);
    }
}
