using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.Abstractions.Services;
using DigitalHubTask.SharedKernel;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Domian.Models.RefreshTokens;

namespace DigitalHubTask.Application.UseCases.Auth.RefreshTokens
{
    public class RefreshTokenCommandHandler : ICommandHandler<RefreshTokenCommand, RefreshTokenCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJWTTokenService _jwtTokenService;
        private readonly UserManager<ApplicationUser> _userManager;

        public RefreshTokenCommandHandler(IUnitOfWork unitOfWork, IJWTTokenService jwtTokenService, UserManager<ApplicationUser> userManager)
        {
            _unitOfWork = unitOfWork;
            _jwtTokenService = jwtTokenService;
            _userManager = userManager;
        }

        public async Task<Result<RefreshTokenCommandResponse>> Handle(RefreshTokenCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var existingRefreshToken = await _unitOfWork.RefreshTokens.GetByTokenAsync(command.RefreshToken, cancellationToken);
                if (existingRefreshToken == null)
                    return Result.Failure<RefreshTokenCommandResponse>(Error.NotFound("Invalid refresh token."));

                if (existingRefreshToken.IsExpired || existingRefreshToken.IsRevoked)
                    return Result.Failure<RefreshTokenCommandResponse>(Error.Unauthorized("Refresh token is expired or revoked."));

                var user = existingRefreshToken.User;
                if (user == null)
                    return Result.Failure<RefreshTokenCommandResponse>(Error.NotFound("Not found user!"));

                var isUserLocked = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;
                if (isUserLocked)
                    return Result.Failure<RefreshTokenCommandResponse>(Error.Forbidden("Your account has been locked!"));

                var newJWTToken = await _jwtTokenService.CreateJWTToken(user);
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

                return new RefreshTokenCommandResponse
                {
                    IsAuthenticated = true,
                    IsLocked = isUserLocked,
                    Name = user.Name,
                    Email = user.Email!,
                    Roles = [.. roles],
                    Token = new JwtSecurityTokenHandler().WriteToken(newJWTToken),
                    TokenExpiresOn = newJWTToken.ValidTo,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiresOn = refreshToken.Expires
                };

            }
            catch (Exception ex)
            {
                return Result.Failure<RefreshTokenCommandResponse>(Error.Failure(ex.Message));
            }
        }
    }
}
