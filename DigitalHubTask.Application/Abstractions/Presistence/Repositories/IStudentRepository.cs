using DigitalHubTask.Domian.Models.RefreshTokens;

namespace DigitalHubTask.Application.Abstractions.Presistence.Repositories
{
    public interface IRefreshTokenRepository : IRepository<RefreshToken, Guid>
    {
        Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken cancellationToken);
        Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default);
    }
}
