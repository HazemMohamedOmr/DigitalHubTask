using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.Application.Abstractions.Services;
using DigitalHubTask.SharedKernel;
using DigitalHubTask.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using DigitalHubTask.Domian.Models.ApplicationUsers;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Domian.Models.Students;
using DigitalHubTask.Domian.Models.RefreshTokens;

namespace DigitalHubTask.Application.UseCases.Auth.Register
{
    public class RegisterCommandHandler : ICommandHandler<RegisterCommand, RegisterCommandResponse>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJWTTokenService _jwtTokenService;
        public RegisterCommandHandler(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork, IJWTTokenService jwtTokenService)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
            _jwtTokenService = jwtTokenService;
        }
        public async Task<Result<RegisterCommandResponse>> Handle(RegisterCommand command, CancellationToken cancellationToken)
        {
            try
            {
                if (await _userManager.FindByEmailAsync(command.Email) is not null)
                    return Result.Failure<RegisterCommandResponse>(Error.Problem("Email is already in use!"));

                var user = new Student
                {
                    Name = command.Name!.Trim(),
                    Email = command.Email,
                    UserName = command.Email,
                };

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var result = await _userManager.CreateAsync(user, command.Password!);
                if (!result.Succeeded)
                    return Result.Failure<RegisterCommandResponse>(Error.Problem("User creation failed!", result.Errors));

                await _userManager.AddToRoleAsync(user, RoleConstants.Student);

                var refreshToken = new RefreshToken
                {
                    Token = Guid.NewGuid().ToString().Replace("-", "") + Guid.NewGuid().ToString().Replace("-", ""),
                    Expires = DateTime.UtcNow.AddDays(7),
                    UserId = user.Id
                };

                await _unitOfWork.RefreshTokens.AddAsync(refreshToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var isUserLocked = user.LockoutEnabled && user.LockoutEnd.HasValue && user.LockoutEnd.Value > DateTimeOffset.UtcNow;

                var jwtSecurityToken = await _jwtTokenService.CreateJWTToken(user);

                var roles = await _userManager.GetRolesAsync(user);

                return new RegisterCommandResponse
                {
                    IsAuthenticated = true,
                    IsLocked = isUserLocked,
                    Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
                    TokenExpiresOn = jwtSecurityToken.ValidTo,
                    RefreshToken = refreshToken.Token,
                    RefreshTokenExpiresOn = refreshToken.Expires,
                    Email = user.Email!,
                    Name = user.Name,
                    Roles = [.. roles]
                };
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return Result.Failure<RegisterCommandResponse>(Error.Failure(ex.ToString()));
            }
        }
    }
}
