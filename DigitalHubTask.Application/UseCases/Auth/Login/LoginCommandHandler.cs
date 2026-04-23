using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.Abstractions.Services;
using DigitalHubTask.SharedKernel;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Domian.Models.RefreshTokens;

namespace DigitalHubTask.Application.UseCases.Auth.Login
{
    public class LoginCommandHandler : ICommandHandler<LoginCommand, LoginCommandResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IJWTTokenService _jwtTokenService;
        private readonly IUnitOfWork _unitOfWork;
        public LoginCommandHandler(UserManager<ApplicationUser> userManager, IJWTTokenService jwtTokenService, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _jwtTokenService = jwtTokenService;
            _unitOfWork = unitOfWork;
        }
        public async Task<Result<LoginCommandResponse>> Handle(LoginCommand command, CancellationToken cancellationToken)
        {
            try
            {
                command.Email = command.Email?.Trim();
                command.Password = command.Password?.Trim();
                var user = await _userManager.FindByEmailAsync(command.Email!);

                if (user == null || !await _userManager.CheckPasswordAsync(user, command.Password!))
                    return Result.Failure<LoginCommandResponse>(Error.Problem($"Email or Password is incorrect!"));

                var isUserLocked = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
                if (isUserLocked)
                    return Result.Failure<LoginCommandResponse>(Error.Forbidden("Your account has been locked!"));

                var jwtSecurityToken = await _jwtTokenService.CreateJWTToken(user);
                var roles = await _userManager.GetRolesAsync(user);

                var activeTokens = await _unitOfWork.RefreshTokens.GetActiveByUserIdAsync(user.Id, cancellationToken);
                foreach (var token in activeTokens)
                    token.IsRevoked = true;
                _unitOfWork.RefreshTokens.UpdateRange(activeTokens);

                var refreshToken = new RefreshToken
                {
                    UserId = user.Id,
                    Token = Guid.NewGuid().ToString().Replace("-", "") + Guid.NewGuid().ToString().Replace("-", ""),
                    Expires = DateTime.UtcNow.AddDays(7)
                };
                await _unitOfWork.RefreshTokens.AddAsync(refreshToken, cancellationToken);
                await _unitOfWork.SaveAsync(cancellationToken);

                return new LoginCommandResponse
                {
                    IsAuthenticated = true,
                    IsLocked = isUserLocked,
                    Name = user.Name,
                    Email = user.Email!,
                    Roles = [.. roles],
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    TokenExpiresOn = jwtSecurityToken.ValidTo,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiresOn = refreshToken.Expires
                };

            }
            catch (Exception ex)
            {
                return Result.Failure<LoginCommandResponse>(Error.Failure(ex.Message));
            }
        }
    }
}
