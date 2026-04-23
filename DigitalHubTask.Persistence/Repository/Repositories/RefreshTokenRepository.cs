using DigitalHubTask.Application.Abstractions.Presistence.Repositories;
using DigitalHubTask.Domian.Models.RefreshTokens;
using DigitalHubTask.Presistence.Data;
using Microsoft.EntityFrameworkCore;

namespace DigitalHubTask.Presistence.Repository.Repositories
{
    public class RefreshTokenRepository : BaseRepository<RefreshToken, Guid>, IRefreshTokenRepository
    {
        private readonly ApplicationDbContext _context;
        public RefreshTokenRepository(ApplicationDbContext context) : base(context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        public async Task<RefreshToken?> GetByTokenAsync(string refreshToken, CancellationToken cancellationToken)
        {
            return await _context.RefreshTokens
                .Include(rt => rt.User)
                .FirstOrDefaultAsync(rt => rt.Token == refreshToken, cancellationToken);
        }

        public async Task<IEnumerable<RefreshToken>> GetActiveByUserIdAsync(string userId, CancellationToken cancellationToken = default)
        {
            return await _context.RefreshTokens
                .Where(rt => rt.UserId == userId && !rt.IsRevoked && rt.Expires > DateTime.UtcNow)
                .ToListAsync(cancellationToken);
        }
    }
}
