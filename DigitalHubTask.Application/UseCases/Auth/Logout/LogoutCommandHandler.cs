using DigitalHubTask.Application.Abstractions.Infrastructure;
using DigitalHubTask.Application.Abstractions.Messaging;
using DigitalHubTask.Application.Abstractions.Presistence;
using DigitalHubTask.SharedKernel;

namespace DigitalHubTask.Application.UseCases.Auth.Logout
{
    public class LogoutCommandHandler : ICommandHandler<LogoutCommand>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICurrentUserService _currentUserService;

        public LogoutCommandHandler(IUnitOfWork unitOfWork, ICurrentUserService currentUserService)
        {
            _unitOfWork = unitOfWork;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(LogoutCommand command, CancellationToken cancellationToken)
        {
            try
            {
                var userId = _currentUserService.UserId;
                if (userId is null)
                    return Result.Failure(Error.Unauthorized("User is not authenticated."));

                var activeTokens = await _unitOfWork.RefreshTokens.GetActiveByUserIdAsync(userId, cancellationToken);
                foreach (var token in activeTokens)
                    token.IsRevoked = true;

                _unitOfWork.RefreshTokens.UpdateRange(activeTokens);
                await _unitOfWork.SaveAsync(cancellationToken);

                return Result.Success();
            }
            catch (Exception ex)
            {
                return Result.Failure(Error.Failure(ex.Message));
            }
        }
    }
}
