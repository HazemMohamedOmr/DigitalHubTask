using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.Abstractions.Services;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;

namespace DigitalHubTask.Application.Common.Services
{
    public class JWTTokenService : IJWTTokenService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJWTService _jwtService;

        public JWTTokenService(UserManager<ApplicationUser> userManager, IJWTService jwtService)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _jwtService = jwtService ?? throw new ArgumentNullException(nameof(jwtService));
        }

        public async Task<JwtSecurityToken> CreateJWTToken(ApplicationUser user)
        {
            var userClaims = await _userManager.GetClaimsAsync(user);
            var roles = await _userManager.GetRolesAsync(user);

            return _jwtService.GenerateToken(user, roles, userClaims);
        }
    }
}
